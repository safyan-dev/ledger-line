namespace PaymentReconciliation.Modules.Reconciliation.Contracts;

public sealed record ReconciliationReportingRow(
    string Outcome,
    string Strategy,
    decimal ActualAmount,
    DateTimeOffset CreatedAt);

public sealed record ReconciliationReportingSnapshot(
    IReadOnlyList<ReconciliationReportingRow> Recent,
    int ManualMatches);

public sealed record OpsDailyPoint(
    DateOnly Date,
    decimal StpRate,
    int AutoMatched,
    int ManualMatches,
    int Breaks);

public sealed record BreakAgingBucket(
    string Label,
    int Count);

public sealed record ReconciliationOpsMetrics(
    decimal StpRate7d,
    IReadOnlyList<OpsDailyPoint> Daily,
    IReadOnlyList<BreakAgingBucket> Aging,
    int OpenBreaks,
    double? OldestOpenBreakHours);

public interface IReconciliationReporting
{
    Task<ReconciliationReportingSnapshot> GetSnapshotAsync(
        DateTimeOffset since,
        CancellationToken cancellationToken = default);

    Task<ReconciliationOpsMetrics> GetOpsMetricsAsync(
        DateTimeOffset now,
        CancellationToken cancellationToken = default);
}
