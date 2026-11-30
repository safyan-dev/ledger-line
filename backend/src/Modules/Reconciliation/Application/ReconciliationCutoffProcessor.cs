using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PaymentReconciliation.Modules.Orders.Contracts;
using PaymentReconciliation.Modules.Payments.Contracts;
using PaymentReconciliation.Modules.Reconciliation.Domain;
using PaymentReconciliation.Persistence.Abstractions;
using PaymentReconciliation.SharedKernel.Abstractions;

namespace PaymentReconciliation.Modules.Reconciliation.Application;

public interface IReconciliationCutoffProcessor
{
    Task<int> ProcessDueAsync(CancellationToken cancellationToken = default);
}

public sealed class ReconciliationCutoffProcessor(
    IServiceScopeFactory scopeFactory,
    IOptions<ReconciliationCutoffOptions> options,
    ILogger<ReconciliationCutoffProcessor> logger) : IReconciliationCutoffProcessor
{
    public async Task<int> ProcessDueAsync(CancellationToken cancellationToken = default)
    {
        List<(Guid Id, Guid TenantId)> due;

        using (var lookupScope = scopeFactory.CreateScope())
        {
            var repository = lookupScope.ServiceProvider
                .GetRequiredService<IReconciliationRepository>();

            var records = await repository.GetDueForRecheckAsync(
                DateTimeOffset.UtcNow,
                Math.Max(1, options.Value.BatchSize),
                cancellationToken);

            due = records.Select(record => (record.Id, record.TenantId)).ToList();
        }

        foreach (var (id, tenantId) in due)
        {
            await RecheckOneAsync(id, tenantId, cancellationToken);
        }

        if (due.Count > 0)
        {
            logger.LogInformation("Rechecked {Count} payment(s) awaiting cut-off.", due.Count);
        }

        return due.Count;
    }

    private async Task RecheckOneAsync(Guid recordId, Guid tenantId, CancellationToken cancellationToken)
    {
        try
        {
            using var scope = scopeFactory.CreateScope();
            scope.ServiceProvider.GetRequiredService<ITenantContext>()
                .Set(new TenantContextSnapshot(tenantId, string.Empty, null, null, false));

            var dbContext = scope.ServiceProvider.GetRequiredService<IAppDbContext>();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            var matcher = scope.ServiceProvider.GetRequiredService<IPaymentMatcher>();
            var paymentsFacade = scope.ServiceProvider.GetRequiredService<IPaymentsFacade>();
            var ordersFacade = scope.ServiceProvider.GetRequiredService<IOrdersFacade>();

            var record = await dbContext.Set<ReconciliationRecord>()
                .FirstOrDefaultAsync(candidate => candidate.Id == recordId, cancellationToken);

            if (record is null || !record.IsAwaitingCutoff)
            {
                return;
            }

            var payment = await paymentsFacade.GetPaymentAsync(record.PaymentId, cancellationToken);
            if (payment.IsFailure)
            {
                return;
            }

            var input = new PaymentMatchInput(
                payment.Value.Id,
                payment.Value.ProviderOrderId,
                payment.Value.Amount,
                payment.Value.Currency,
                payment.Value.Reference,
                payment.Value.CustomerReference,
                payment.Value.ReceivedAt);

            var decision = await matcher.MatchAsync(input, cancellationToken);
            var actor = AuditActor.System;

            if (decision.IsFailure)
            {
                record.DeferAgain(NextRecheckAt(), decision.Error!.Message);
                await unitOfWork.SaveChangesAsync(cancellationToken);
                return;
            }

            var result = decision.Value;

            if (result.Outcome == ReconciliationOutcome.Unmatched)
            {
                if (record.CutoffAttempts + 1 >= Math.Max(1, options.Value.MaxAttempts))
                {
                    record.ExpireCutoff(
                        "No matching order was found before the cut-off window closed.",
                        actor);

                    await paymentsFacade.MarkUnmatchedAsync(
                        record.PaymentId,
                        "No matching order was found before the cut-off window closed.",
                        actor,
                        cancellationToken);
                }
                else
                {
                    record.DeferAgain(
                        NextRecheckAt(),
                        result.Reason ?? "No matching order was found yet.");
                }

                await unitOfWork.SaveChangesAsync(cancellationToken);
                return;
            }

            // A deferred payment that now matches needs the same treatment as an
            // immediate match: allocate to the order and mark the payment, or the
            // order balance and payment status drift apart.
            if (result.OrderId is { } orderId
                && result.Outcome is ReconciliationOutcome.Matched or ReconciliationOutcome.PartiallyMatched)
            {
                var allocation = await ordersFacade.AllocatePaymentAsync(
                    orderId,
                    payment.Value.Amount,
                    payment.Value.Currency,
                    record.PaymentId,
                    actor,
                    cancellationToken);

                if (allocation.IsFailure)
                {
                    return;
                }

                var markMatched = await paymentsFacade.MarkMatchedAsync(
                    record.PaymentId,
                    orderId,
                    actor,
                    cancellationToken);

                if (markMatched.IsFailure)
                {
                    return;
                }
            }

            record.ResolveAfterCutoff(
                result.Outcome,
                result.Strategy,
                result.OrderId,
                result.ExpectedAmount,
                result.Reason,
                actor);

            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Planned shutdown.
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Cut-off recheck failed for record {RecordId}.", recordId);
        }
    }

    private DateTimeOffset NextRecheckAt()
        => DateTimeOffset.UtcNow.AddMinutes(Math.Max(1, options.Value.WindowMinutes));
}
