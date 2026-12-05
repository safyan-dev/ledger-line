using PaymentReconciliation.Modules.Reconciliation.Domain;

namespace PaymentReconciliation.Modules.Reconciliation.Application;

public sealed record ReconcileRequestItem(Guid Id, Guid TenantId, Guid PaymentId, int AttemptCount);

public interface IReconcileRequestQueue
{
    Task<IReadOnlyList<ReconcileRequestItem>> ClaimDueAsync(
        int batchSize,
        DateTimeOffset now,
        CancellationToken cancellationToken = default);

    Task<int> RequeueExpiredAsync(
        int maxAttempts,
        DateTimeOffset now,
        CancellationToken cancellationToken = default);

    Task CompleteAsync(Guid requestId, CancellationToken cancellationToken = default);

    Task ScheduleRetryAsync(
        Guid requestId,
        string reason,
        DateTimeOffset nextAttemptAt,
        CancellationToken cancellationToken = default);

    Task FailAsync(Guid requestId, string reason, CancellationToken cancellationToken = default);
}
