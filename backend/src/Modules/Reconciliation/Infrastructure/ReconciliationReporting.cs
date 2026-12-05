namespace PaymentReconciliation.Modules.Reconciliation.Infrastructure;

using System.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using PaymentReconciliation.Modules.Reconciliation.Contracts;
using PaymentReconciliation.Modules.Reconciliation.Domain;
using PaymentReconciliation.Persistence.Abstractions;
using PaymentReconciliation.SharedKernel.Abstractions;

public sealed class ReconciliationReporting(IAppDbContext dbContext, ITenantContext tenantContext) : IReconciliationReporting
{
    private static readonly HashSet<ReconciliationOutcome> AutoMatchedOutcomes =
    [
        ReconciliationOutcome.Matched,
        ReconciliationOutcome.PartiallyMatched
    ];

    private static readonly HashSet<ReconciliationOutcome> BreakOutcomes =
    [
        ReconciliationOutcome.Unmatched,
        ReconciliationOutcome.AmountMismatch,
        ReconciliationOutcome.Overpaid,
        ReconciliationOutcome.Ambiguous
    ];

    public async Task<ReconciliationReportingSnapshot> GetSnapshotAsync(
        DateTimeOffset since,
        CancellationToken cancellationToken = default)
    {
        var recent = await dbContext.Set<ReconciliationRecord>()
            .AsNoTracking()
            .Where(record => record.CreatedAt >= since)
            .Select(record => new ReconciliationReportingRow(
                record.Outcome.ToString(),
                record.Strategy.ToString(),
                record.ActualAmount,
                record.CreatedAt))
            .ToListAsync(cancellationToken);

        var manualMatches = await dbContext.Set<ReconciliationRecord>()
            .AsNoTracking()
            .CountAsync(record => record.Strategy == MatchStrategy.Manual, cancellationToken);

        return new ReconciliationReportingSnapshot(recent, manualMatches);
    }

    public async Task<ReconciliationOpsMetrics> GetOpsMetricsAsync(
        DateTimeOffset now,
        CancellationToken cancellationToken = default)
    {
        var since = now.AddDays(-14);
        var sevenDaysAgo = now.AddDays(-7);

        var records = await dbContext.Set<ReconciliationRecord>()
            .AsNoTracking()
            .Where(record => record.CreatedAt >= since)
            .Select(record => new
            {
                record.Outcome,
                record.Strategy,
                record.CreatedAt
            })
            .ToListAsync(cancellationToken);

        var resolved7d = records
            .Where(record => record.CreatedAt >= sevenDaysAgo)
            .Where(record => record.Outcome != ReconciliationOutcome.PendingCutoff)
            .ToList();
        var autoMatched7d = resolved7d.Count(record =>
            AutoMatchedOutcomes.Contains(record.Outcome)
            && record.Strategy != MatchStrategy.Manual);
        var stpRate7d = resolved7d.Count == 0
            ? 0m
            : decimal.Round(autoMatched7d * 100m / resolved7d.Count, 1, MidpointRounding.AwayFromZero);

        var daily = Enumerable.Range(0, 14)
            .Select(offset => DateOnly.FromDateTime(now.UtcDateTime.Date.AddDays(-13 + offset)))
            .Select(date =>
            {
                var dayRecords = records
                    .Where(record => DateOnly.FromDateTime(record.CreatedAt.UtcDateTime.Date) == date)
                    .Where(record => record.Outcome != ReconciliationOutcome.PendingCutoff)
                    .ToList();
                var dayAuto = dayRecords.Count(record =>
                    AutoMatchedOutcomes.Contains(record.Outcome)
                    && record.Strategy != MatchStrategy.Manual);
                var dayRate = dayRecords.Count == 0
                    ? 0m
                    : decimal.Round(dayAuto * 100m / dayRecords.Count, 1, MidpointRounding.AwayFromZero);
                return new OpsDailyPoint(
                    date,
                    dayRate,
                    dayAuto,
                    dayRecords.Count(record => record.Strategy == MatchStrategy.Manual),
                    dayRecords.Count(record => BreakOutcomes.Contains(record.Outcome)));
            })
            .ToList();

        var openBreaks = await LoadOpenBreaksAsync(cancellationToken);

        var buckets = new List<BreakAgingBucket>
        {
            new("<24h", openBreaks.Count(breakItem => breakItem.AgeHours < 24)),
            new("1-3d", openBreaks.Count(breakItem => breakItem.AgeHours is >= 24 and < 72)),
            new("3-7d", openBreaks.Count(breakItem => breakItem.AgeHours is >= 72 and < 168)),
            new("7-30d", openBreaks.Count(breakItem => breakItem.AgeHours is >= 168 and < 720)),
            new("30d+", openBreaks.Count(breakItem => breakItem.AgeHours >= 720))
        };

        return new ReconciliationOpsMetrics(
            stpRate7d,
            daily,
            buckets,
            openBreaks.Count,
            openBreaks.Count == 0 ? null : openBreaks.Max(breakItem => breakItem.AgeHours));
    }

    private async Task<List<OpenBreak>> LoadOpenBreaksAsync(CancellationToken cancellationToken)
    {
        var connection = (NpgsqlConnection)dbContext.Database.GetDbConnection();
        if (connection.State != ConnectionState.Open)
        {
            await connection.OpenAsync(cancellationToken);
        }

        var tenantId = tenantContext.TenantId
            ?? throw new InvalidOperationException("Ops metrics require a resolved tenant.");

        await using var command = connection.CreateCommand();
        command.CommandText =
            """
            SELECT DISTINCT ON (records.payment_id)
                records.payment_id, records.outcome, records.created_at
            FROM reconciliation.reconciliation_records AS records
            WHERE records.tenant_id = @tenantId
            ORDER BY records.payment_id, records.created_at DESC
            """;
        command.Parameters.AddWithValue("tenantId", tenantId);

        var openBreaks = new List<OpenBreak>();
        var now = DateTimeOffset.UtcNow;
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var outcome = reader.GetString(1);
            if (!Enum.TryParse<ReconciliationOutcome>(outcome, out var parsed)
                || !BreakOutcomes.Contains(parsed))
            {
                continue;
            }

            openBreaks.Add(new OpenBreak(
                reader.GetGuid(0),
                parsed.ToString(),
                (now - reader.GetFieldValue<DateTimeOffset>(2)).TotalHours));
        }

        return openBreaks;
    }

    private sealed record OpenBreak(Guid PaymentId, string Outcome, double AgeHours);
}
