using System.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using PaymentReconciliation.Modules.Tenancy.Contracts;
using PaymentReconciliation.Persistence.Abstractions;

namespace PaymentReconciliation.Modules.Tenancy.Infrastructure;

public sealed class UsageCounterStore(IAppDbContext dbContext) : IUsageCounterStore
{
    public async Task<UsageCounterReservation> TryReserveAsync(
        Guid tenantId,
        UsageMetric metric,
        DateTimeOffset periodStart,
        string periodKey,
        int limit,
        CancellationToken cancellationToken = default)
    {
        // Insert-if-absent first, so the conditional UPDATE below always has a row
        // to touch. ON CONFLICT DO NOTHING makes two concurrent first-writes safe.
        await dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"""
             INSERT INTO tenancy.usage_counters (id, tenant_id, metric, period_key, period_start, used, updated_at)
             VALUES ({Guid.NewGuid()}, {tenantId}, {metric.ToString()}, {periodKey}, {periodStart}, 0, {DateTimeOffset.UtcNow})
             ON CONFLICT (tenant_id, metric, period_key) DO NOTHING
             """,
            cancellationToken);

        // One statement, no mutex, no monthly scan. The WHERE clause makes the
        // limit check and the increment atomic: a row comes back only if there was
        // room, and no row means the period is full.
        var connection = (NpgsqlConnection)dbContext.Database.GetDbConnection();
        if (connection.State != ConnectionState.Open)
        {
            await connection.OpenAsync(cancellationToken);
        }

        await using var command = connection.CreateCommand();
        command.CommandText =
            """
            UPDATE tenancy.usage_counters
            SET used = used + 1,
                updated_at = @now
            WHERE tenant_id = @tenantId
              AND metric = @metric
              AND period_key = @periodKey
              AND used < @limit
            RETURNING used;
            """;
        command.Parameters.AddWithValue("tenantId", tenantId);
        command.Parameters.AddWithValue("metric", metric.ToString());
        command.Parameters.AddWithValue("periodKey", periodKey);
        command.Parameters.AddWithValue("limit", limit);
        command.Parameters.AddWithValue("now", DateTimeOffset.UtcNow);

        var scalar = await command.ExecuteScalarAsync(cancellationToken);
        if (scalar is int used)
        {
            return new UsageCounterReservation(true, used, limit);
        }

        var current = await ReadUsedAsync(tenantId, metric, periodKey, cancellationToken);
        return new UsageCounterReservation(false, current, limit);
    }

    public async Task<int> SynchronizeAsync(
        Guid tenantId,
        UsageMetric metric,
        DateTimeOffset periodStart,
        DateTimeOffset periodEnd,
        string periodKey,
        int actualCount,
        CancellationToken cancellationToken = default)
    {
        await dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"""
             INSERT INTO tenancy.usage_counters (id, tenant_id, metric, period_key, period_start, used, updated_at)
             VALUES ({Guid.NewGuid()}, {tenantId}, {metric.ToString()}, {periodKey}, {periodStart}, {actualCount}, {DateTimeOffset.UtcNow})
             ON CONFLICT (tenant_id, metric, period_key)
             DO UPDATE SET used = EXCLUDED.used, updated_at = EXCLUDED.updated_at
             """,
            cancellationToken);

        return actualCount;
    }

    private Task<int> ReadUsedAsync(
        Guid tenantId,
        UsageMetric metric,
        string periodKey,
        CancellationToken cancellationToken)
        => dbContext.Database
            .SqlQuery<int>(
                $"""
                 SELECT used AS "Value"
                 FROM tenancy.usage_counters
                 WHERE tenant_id = {tenantId}
                   AND metric = {metric.ToString()}
                   AND period_key = {periodKey}
                 """)
            .FirstOrDefaultAsync(cancellationToken);
}
