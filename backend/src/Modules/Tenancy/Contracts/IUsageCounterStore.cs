namespace PaymentReconciliation.Modules.Tenancy.Contracts;

public sealed record UsageCounterReservation(
    bool Allowed,
    int Used,
    int Limit);

public interface IUsageCounterStore
{
    // Atomically reserves one unit. Returns Allowed = false without incrementing
    // when the period is already at its limit, so the caller can reject the write.
    Task<UsageCounterReservation> TryReserveAsync(
        Guid tenantId,
        UsageMetric metric,
        DateTimeOffset periodStart,
        string periodKey,
        int limit,
        CancellationToken cancellationToken = default);

    // Recomputes the counter from the authoritative count and reports the delta.
    Task<int> SynchronizeAsync(
        Guid tenantId,
        UsageMetric metric,
        DateTimeOffset periodStart,
        DateTimeOffset periodEnd,
        string periodKey,
        int actualCount,
        CancellationToken cancellationToken = default);
}
