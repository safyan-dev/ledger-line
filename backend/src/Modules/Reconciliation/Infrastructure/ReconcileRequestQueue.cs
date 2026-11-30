using System.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using PaymentReconciliation.Modules.Reconciliation.Application;
using PaymentReconciliation.Modules.Reconciliation.Domain;
using PaymentReconciliation.Persistence.Abstractions;

namespace PaymentReconciliation.Modules.Reconciliation.Infrastructure;

public sealed class ReconcileRequestQueue(IAppDbContext dbContext) : IReconcileRequestQueue
{
    public async Task<IReadOnlyList<ReconcileRequestItem>> ClaimDueAsync(
        int batchSize,
        DateTimeOffset now,
        CancellationToken cancellationToken = default)
    {
        // Same claim shape as the webhook outbox: SKIP LOCKED lets several
        // worker replicas drain one queue without double-processing.
        var connection = (NpgsqlConnection)dbContext.Database.GetDbConnection();
        if (connection.State != ConnectionState.Open)
        {
            await connection.OpenAsync(cancellationToken);
        }

        await using var command = connection.CreateCommand();
        command.CommandText =
            """
            UPDATE reconciliation.reconcile_requests AS requests
            SET status = 'Processing'
            WHERE requests.id IN (
                SELECT id
                FROM reconciliation.reconcile_requests
                WHERE status = 'Pending'
                  AND next_attempt_at <= @now
                ORDER BY next_attempt_at
                LIMIT @batch
                FOR UPDATE SKIP LOCKED
            )
            RETURNING requests.id, requests.tenant_id, requests.payment_id, requests.attempt_count;
            """;
        command.Parameters.AddWithValue("batch", batchSize);
        command.Parameters.AddWithValue("now", now);

        var items = new List<ReconcileRequestItem>(batchSize);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(new ReconcileRequestItem(
                reader.GetGuid(0),
                reader.GetGuid(1),
                reader.GetGuid(2),
                reader.GetInt32(3)));
        }

        return items;
    }

    public Task CompleteAsync(Guid requestId, CancellationToken cancellationToken = default)
        => dbContext.Set<ReconcileRequest>()
            .Where(request => request.Id == requestId)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(request => request.Status, ReconcileRequestStatus.Completed)
                    .SetProperty(request => request.LastError, (string?)null),
                cancellationToken);

    public Task ScheduleRetryAsync(
        Guid requestId,
        string reason,
        DateTimeOffset nextAttemptAt,
        CancellationToken cancellationToken = default)
        => dbContext.Set<ReconcileRequest>()
            .Where(request => request.Id == requestId)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(request => request.Status, ReconcileRequestStatus.Pending)
                    .SetProperty(request => request.AttemptCount, request => request.AttemptCount + 1)
                    .SetProperty(request => request.NextAttemptAt, nextAttemptAt)
                    .SetProperty(request => request.LastError, reason),
                cancellationToken);

    public Task FailAsync(Guid requestId, string reason, CancellationToken cancellationToken = default)
        => dbContext.Set<ReconcileRequest>()
            .Where(request => request.Id == requestId)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(request => request.Status, ReconcileRequestStatus.Failed)
                    .SetProperty(request => request.AttemptCount, request => request.AttemptCount + 1)
                    .SetProperty(request => request.LastError, reason),
                cancellationToken);
}
