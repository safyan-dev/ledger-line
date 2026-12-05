using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PaymentReconciliation.Modules.Payments.Application;
using PaymentReconciliation.Modules.Payments.Contracts;
using PaymentReconciliation.Modules.Payments.Domain;
using PaymentReconciliation.Modules.Tenancy.Contracts;
using PaymentReconciliation.Persistence.Abstractions;
using PaymentReconciliation.SharedKernel.Abstractions;
using PaymentReconciliation.SharedKernel.Cqrs;
using PaymentReconciliation.SharedKernel.Domain;
using PaymentReconciliation.SharedKernel.Results;

namespace PaymentReconciliation.Modules.Payments.Application;

public sealed record RecordPaymentCommand(
    string? Provider,
    string? ProviderPaymentId,
    decimal Amount,
    string Currency,
    string? CustomerName,
    string? CustomerReference,
    string? Reference,
    DateTimeOffset? ReceivedAt,
    string? IdempotencyKey = null) : ICommand<PaymentDto>;

public sealed class RecordPaymentValidator : AbstractValidator<RecordPaymentCommand>
{
    public RecordPaymentValidator()
    {
        RuleFor(command => command.Amount).GreaterThan(0);
        RuleFor(command => command.Currency).NotEmpty().Length(3).Matches("^[A-Za-z]{3}$");
        RuleFor(command => command.Provider).MaximumLength(32);
        RuleFor(command => command.ProviderPaymentId).MaximumLength(64);
        RuleFor(command => command.CustomerName).MaximumLength(160);
        RuleFor(command => command.CustomerReference).MaximumLength(64);
        RuleFor(command => command.Reference).MaximumLength(64);
    }
}

public sealed class RecordPaymentHandler(
    IPaymentRepository repository,
    ICurrentUser currentUser,
    ITenantContext tenantContext,
    IUsageLimitEnforcer usage,
    IAppDbContext dbContext,
    ILogger<RecordPaymentHandler> logger)
    : ICommandHandler<RecordPaymentCommand, PaymentDto>
{
    private const string Endpoint = "payments.record";

    public async Task<Result<PaymentDto>> Handle(RecordPaymentCommand command, CancellationToken cancellationToken)
    {
        var provider = string.IsNullOrWhiteSpace(command.Provider) ? "manual" : command.Provider.Trim().ToLowerInvariant();
        var providerPaymentId = string.IsNullOrWhiteSpace(command.ProviderPaymentId)
            ? $"manual_{Guid.NewGuid():N}"
            : command.ProviderPaymentId.Trim();

        using var scope = logger.BeginScope(new Dictionary<string, object?>
        {
            ["CorrelationId"] = PaymentReconciliation.SharedKernel.Diagnostics.CorrelationContext.Current,
            ["Provider"] = provider,
            ["ProviderPaymentId"] = providerPaymentId
        });

        logger.LogInformation(
            "Recording payment {ProviderPaymentId} from {Provider}.",
            providerPaymentId,
            provider);

        var idempotencyKey = command.IdempotencyKey?.Trim();
        var tenantId = tenantContext.TenantId;
        string? requestHash = null;
        if (idempotencyKey is { Length: > 0 } && tenantId is { } idempotentTenantId)
        {
            // Hash the fields as the client sent them: the normalized provider
            // payment id is generated per attempt and would never replay.
            requestHash = IdempotencyResult.HashRequest(
                command.Provider, command.ProviderPaymentId, command.Amount, command.Currency,
                command.CustomerName, command.CustomerReference, command.Reference, command.ReceivedAt);

            var stored = await dbContext.Set<IdempotencyResult>()
                .AsNoTracking()
                .FirstOrDefaultAsync(result =>
                        result.TenantId == idempotentTenantId
                        && result.Endpoint == Endpoint
                        && result.Key == idempotencyKey,
                    cancellationToken);
            if (stored is not null)
            {
                if (stored.RequestHash != requestHash)
                {
                    return Result.Failure<PaymentDto>(Error.Conflict(
                        "idempotency.key_reuse",
                        "This idempotency key was already used with a different request."));
                }

                var replay = await repository.GetByIdAsync(stored.ResultId, cancellationToken);
                if (replay is null)
                {
                    return Result.Failure<PaymentDto>(Error.Conflict(
                        "idempotency.result_unavailable",
                        "The original request result is no longer available; use a new idempotency key."));
                }

                logger.LogInformation(
                    "Replaying idempotent payment record for key {IdempotencyKey}.",
                    idempotencyKey);
                return Result.Success(replay.ToDto());
            }
        }

        var existing = await repository.GetByProviderPaymentIdAsync(provider, providerPaymentId, cancellationToken);
        if (existing is not null)
        {
            logger.LogInformation(
                "Payment {ProviderPaymentId} already exists as {PaymentId}; returning it.",
                providerPaymentId,
                existing.Id);
            return Result.Success(existing.ToDto());
        }

        var limit = await usage.EnsureWithinLimitAsync(UsageMetric.PaymentsPerMonth, cancellationToken);
        if (limit.IsFailure)
        {
            return Result.Failure<PaymentDto>(limit.Error!);
        }

        var payment = Payment.Create(
            provider,
            providerPaymentId,
            new Money(command.Amount, command.Currency),
            command.CustomerName,
            command.CustomerReference,
            command.Reference,
            command.ReceivedAt ?? DateTimeOffset.UtcNow,
            currentUser.Actor,
            tenantId: tenantContext.TenantId);

        repository.Add(payment);

        if (idempotencyKey is { Length: > 0 } && tenantId is { } recordedTenantId)
        {
            dbContext.Set<IdempotencyResult>().Add(IdempotencyResult.Create(
                recordedTenantId,
                idempotencyKey,
                Endpoint,
                requestHash!,
                "payment",
                payment.Id));
        }

        logger.LogInformation(
            "Payment {ProviderPaymentId} recorded as {PaymentId}.",
            providerPaymentId,
            payment.Id);

        return Result.Success(payment.ToDto());
    }
}

internal static class PaymentMapping
{
    public static PaymentDto ToDto(this Payment payment) => new(
        payment.Id,
        payment.Provider,
        payment.ProviderPaymentId,
        payment.OrderId,
        payment.ProviderOrderId,
        null,
        payment.Amount,
        payment.RefundedAmount,
        payment.Currency,
        payment.Status.ToString(),
        payment.CustomerName,
        payment.CustomerReference,
        payment.Reference,
        payment.FailureReason,
        payment.ReceivedAt,
        payment.CreatedAt,
        payment.UpdatedAt);

    public static PaymentDto ToDto(this Payment payment, string? orderNumber) => new(
        payment.Id,
        payment.Provider,
        payment.ProviderPaymentId,
        payment.OrderId,
        payment.ProviderOrderId,
        orderNumber,
        payment.Amount,
        payment.RefundedAmount,
        payment.Currency,
        payment.Status.ToString(),
        payment.CustomerName,
        payment.CustomerReference,
        payment.Reference,
        payment.FailureReason,
        payment.ReceivedAt,
        payment.CreatedAt,
        payment.UpdatedAt);

    public static RefundDto ToDto(this Refund refund) => new(
        refund.Id,
        refund.PaymentId,
        refund.OrderId,
        refund.Amount,
        refund.Currency,
        refund.Reason,
        refund.Status.ToString(),
        refund.Provider,
        refund.ProviderRefundId,
        refund.CreatedBy,
        refund.CreatedAt);
}
