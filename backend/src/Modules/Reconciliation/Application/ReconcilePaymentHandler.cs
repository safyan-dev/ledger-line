using Microsoft.Extensions.Logging;
using PaymentReconciliation.Modules.Orders.Contracts;
using PaymentReconciliation.Modules.Payments.Contracts;
using PaymentReconciliation.Modules.Reconciliation.Contracts.Events;
using PaymentReconciliation.Modules.Reconciliation.Domain;
using PaymentReconciliation.SharedKernel.Abstractions;
using PaymentReconciliation.SharedKernel.Cqrs;
using PaymentReconciliation.SharedKernel.Diagnostics;
using PaymentReconciliation.SharedKernel.Results;
using System.Diagnostics;

namespace PaymentReconciliation.Modules.Reconciliation.Application;

public sealed record ReconcilePaymentCommand(Guid PaymentId, Guid? RequestId = null) : ICommand<Unit>;

// Driven by the reconciliation worker, not by the payment transaction. Loading
// the payment here keeps the command self-contained: the worker only needs an id.
public sealed class ReconcilePaymentHandler(
    IPaymentMatcher matcher,
    IOrdersFacade ordersFacade,
    IPaymentsFacade paymentsFacade,
    IReconciliationRepository repository,
    ITenantContext tenantContext,
    ICutoffPolicy cutoffPolicy,
    ILogger<ReconcilePaymentHandler> logger)
    : ICommandHandler<ReconcilePaymentCommand, Unit>
{
    public async Task<Result<Unit>> Handle(
        ReconcilePaymentCommand command,
        CancellationToken cancellationToken)
    {
        var paymentResult = await paymentsFacade.GetPaymentAsync(command.PaymentId, cancellationToken);
        if (paymentResult.IsFailure)
        {
            return Result.Failure<Unit>(paymentResult.Error!);
        }

        var payment = paymentResult.Value;
        var startedAt = Stopwatch.GetTimestamp();
        var outcomeLabel = "Error";

        using var activity = LedgerlineMetrics.ActivitySource.StartActivity(
            "reconciliation.process",
            ActivityKind.Internal);
        activity?.SetTag("payment.id", payment.Id);
        activity?.SetTag("payment.provider", payment.Provider);
        if (payment.OrderId is { } eventOrderId)
        {
            activity?.SetTag("order.id", eventOrderId);
        }

        using var scope = logger.BeginScope(new Dictionary<string, object?>
        {
            ["CorrelationId"] = CorrelationContext.Current ?? activity?.TraceId.ToString(),
            ["PaymentId"] = payment.Id,
            ["OrderId"] = payment.OrderId
        });

        logger.LogInformation(
            "Reconciliation started for payment {PaymentId} from {Provider}.",
            payment.Id,
            payment.Provider);

        try
        {
            var input = new PaymentMatchInput(
                payment.Id,
                // The provider-supplied order id is what the matcher's first
                // strategy uses. OrderId is our own link, still null before a
                // match, so using it would silently skip that strategy.
                payment.ProviderOrderId,
                payment.Amount,
                payment.Currency,
                payment.Reference,
                payment.CustomerReference,
                payment.ReceivedAt);

            var decisionResult = await matcher.MatchAsync(input, cancellationToken);
            if (decisionResult.IsFailure)
            {
                logger.LogError(
                    "Reconciliation failed for payment {PaymentId}: {ErrorCode} {ErrorMessage}",
                    payment.Id,
                    decisionResult.Error!.Code,
                    decisionResult.Error.Message);
                return Result.Failure<Unit>(decisionResult.Error!);
            }

            var decision = decisionResult.Value;
            outcomeLabel = decision.Outcome.ToString();
            activity?.SetTag("reconciliation.outcome", outcomeLabel);
            activity?.SetTag("reconciliation.strategy", decision.Strategy.ToString());
            if (decision.OrderId is { } matchedOrderId)
            {
                activity?.SetTag("order.id", matchedOrderId);
            }

            var actor = AuditActor.System;
            var autoMatch = decision.OrderId is not null
                            && decision.Outcome is ReconciliationOutcome.Matched or ReconciliationOutcome.PartiallyMatched;

            if (autoMatch && decision.OrderId is { } orderId)
            {
                var allocation = await ordersFacade.AllocatePaymentAsync(
                    orderId,
                    payment.Amount,
                    payment.Currency,
                    payment.Id,
                    actor,
                    cancellationToken);

                if (allocation.IsFailure)
                {
                    outcomeLabel = "Error";
                    logger.LogError(
                        "Reconciliation allocation failed for payment {PaymentId} and order {OrderId}: {ErrorCode} {ErrorMessage}",
                        payment.Id,
                        orderId,
                        allocation.Error!.Code,
                        allocation.Error.Message);
                    return Result.Failure<Unit>(allocation.Error!);
                }

                var markMatched = await paymentsFacade.MarkMatchedAsync(
                    payment.Id,
                    orderId,
                    actor,
                    cancellationToken);

                if (markMatched.IsFailure)
                {
                    outcomeLabel = "Error";
                    logger.LogError(
                        "Could not mark payment {PaymentId} as matched to order {OrderId}: {ErrorCode} {ErrorMessage}",
                        payment.Id,
                        orderId,
                        markMatched.Error!.Code,
                        markMatched.Error.Message);
                    return Result.Failure<Unit>(markMatched.Error!);
                }
            }
            else
            {
                // Deferral applies only to a payment with no candidate order at
                // all — the case where waiting can produce a match. A definitive
                // break (amount mismatch, overpayment, currency mismatch,
                // ambiguity) will not resolve with time and must stay final so
                // it reaches manual review. A disabled auto match is also
                // definitive: rechecking cannot help while matching is off, and
                // the payment must be visible in the review queue now.
                var isDeferrableMiss = !decision.AutoMatchDisabled
                                       && decision.Outcome == ReconciliationOutcome.Unmatched
                                       && decision.OrderId is null
                                       && decision.Strategy == MatchStrategy.None;

                if (isDeferrableMiss
                    && await cutoffPolicy.ShouldDeferAsync(payment.ReceivedAt, DateTimeOffset.UtcNow, cancellationToken))
                {
                    var deferred = ReconciliationRecord.CreatePendingCutoff(
                        payment.Id,
                        payment.Amount,
                        payment.Currency,
                        decision.Reason ?? "No matching order was found yet; awaiting the cut-off window.",
                        cutoffPolicy.NextRecheckAt(DateTimeOffset.UtcNow),
                        actor,
                        tenantId: tenantContext.TenantId);

                    if (command.RequestId is { } deferredRequestId)
                    {
                        deferred.AttachRequest(deferredRequestId);
                    }

                    repository.Add(deferred);

                    outcomeLabel = ReconciliationOutcome.PendingCutoff.ToString();
                    activity?.SetTag("reconciliation.outcome", outcomeLabel);

                    logger.LogInformation(
                        "Reconciliation deferred for payment {PaymentId}; awaiting cut-off recheck.",
                        payment.Id);

                    return Result.Success(Unit.Value);
                }

                var markUnmatched = await paymentsFacade.MarkUnmatchedAsync(
                    payment.Id,
                    decision.Reason ?? "No matching order was found.",
                    actor,
                    cancellationToken);

                if (markUnmatched.IsFailure)
                {
                    outcomeLabel = "Error";
                    logger.LogError(
                        "Could not mark payment {PaymentId} as unmatched: {ErrorCode} {ErrorMessage}",
                        payment.Id,
                        markUnmatched.Error!.Code,
                        markUnmatched.Error.Message);
                    return Result.Failure<Unit>(markUnmatched.Error!);
                }
            }

            var record = ReconciliationRecord.Create(
                payment.Id,
                decision.OrderId,
                decision.Outcome,
                decision.Strategy,
                decision.ExpectedAmount,
                payment.Amount,
                payment.Currency,
                decision.Reason,
                notes: null,
                actor,
                tenantId: tenantContext.TenantId);

            if (command.RequestId is { } requestId)
            {
                record.AttachRequest(requestId);
            }

            repository.Add(record);

            logger.LogInformation(
                "Reconciliation completed for payment {PaymentId} with outcome {Outcome} via {Strategy}.",
                payment.Id,
                decision.Outcome,
                decision.Strategy);

            return Result.Success(Unit.Value);
        }
        finally
        {
            var elapsedSeconds = Stopwatch.GetElapsedTime(startedAt).TotalSeconds;
            LedgerlineMetrics.ReconciliationProcessingDuration.Record(
                elapsedSeconds,
                LedgerlineMetrics.OutcomeTag(outcomeLabel));

            if (outcomeLabel == "Error")
            {
                activity?.SetStatus(ActivityStatusCode.Error, "Reconciliation failed.");
            }
        }
    }
}
