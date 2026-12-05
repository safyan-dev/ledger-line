using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Npgsql;
using PaymentReconciliation.Modules.Reconciliation.Application;
using PaymentReconciliation.Modules.Reconciliation.Domain;
using PaymentReconciliation.Persistence.Abstractions;

namespace PaymentReconciliation.Modules.Reconciliation.Infrastructure;

public sealed class ReconcileRequestQueue(
    IAppDbContext dbContext,
    IOptions<ReconciliationCutoffOptions> leaseOptions) : IReconcileRequestQueue
{
    private static readonly string WorkerId = Guid.NewGuid().ToString("N");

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
            SET status = 'Processing',
                claimed_at = @now,
                claimed_by = @workerId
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
        command.Parameters.AddWithValue("workerId", WorkerId);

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

    public async Task<int> RequeueExpiredAsync(
        int maxAttempts,
        DateTimeOffset now,
        CancellationToken cancellationToken = default)
    {
        var leaseCutoff = now.AddMinutes(-Math.Max(1, leaseOptions.Value.LeaseMinutes));
        var failed = await dbContext.Set<ReconcileRequest>()
            .Where(request => request.Status == ReconcileRequestStatus.Processing
                              && (request.ClaimedAt == null || request.ClaimedAt <= leaseCutoff)
                              && request.AttemptCount + 1 >= maxAttempts)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(request => request.Status, ReconcileRequestStatus.Failed)
                    .SetProperty(request => request.AttemptCount, request => request.AttemptCount + 1)
                    .SetProperty(request => request.LastError, "processing_interrupted")
                    .SetProperty(request => request.ClaimedAt, (DateTimeOffset?)null)
                    .SetProperty(request => request.ClaimedBy, (string?)null),
                cancellationToken);

        var requeued = await dbContext.Set<ReconcileRequest>()
            .Where(request => request.Status == ReconcileRequestStatus.Processing
                              && (request.ClaimedAt == null || request.ClaimedAt <= leaseCutoff))
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(request => request.Status, ReconcileRequestStatus.Pending)
                    .SetProperty(request => request.AttemptCount, request => request.AttemptCount + 1)
                    .SetProperty(request => request.NextAttemptAt, now)
                    .SetProperty(request => request.LastError, "processing_interrupted")
                    .SetProperty(request => request.ClaimedAt, (DateTimeOffset?)null)
                    .SetProperty(request => request.ClaimedBy, (string?)null),
                cancellationToken);

        return failed + requeued;
    }

    public Task CompleteAsync(Guid requestId, CancellationToken cancellationToken = default)
        => dbContext.Set<ReconcileRequest>()
            .Where(request => request.Id == requestId)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(request => request.Status, ReconcileRequestStatus.Completed)
                    .SetProperty(request => request.LastError, (string?)null)
                    .SetProperty(request => request.ClaimedAt, (DateTimeOffset?)null)
                    .SetProperty(request => request.ClaimedBy, (string?)null),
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
                    .SetProperty(request => request.LastError, reason)
                    .SetProperty(request => request.ClaimedAt, (DateTimeOffset?)null)
                    .SetProperty(request => request.ClaimedBy, (string?)null),
                cancellationToken);

    public Task FailAsync(Guid requestId, string reason, CancellationToken cancellationToken = default)
        => dbContext.Set<ReconcileRequest>()
            .Where(request => request.Id == requestId)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(request => request.Status, ReconcileRequestStatus.Failed)
                    .SetProperty(request => request.AttemptCount, request => request.AttemptCount + 1)
                    .SetProperty(request => request.LastError, reason)
                    .SetProperty(request => request.ClaimedAt, (DateTimeOffset?)null)
                    .SetProperty(request => request.ClaimedBy, (string?)null),
                cancellationToken);
}
