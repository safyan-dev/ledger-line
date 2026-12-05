using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Npgsql;
using PaymentReconciliation.Modules.Reconciliation.Contracts;
using PaymentReconciliation.Modules.Reconciliation.Domain;
using PaymentReconciliation.Persistence.Abstractions;
using PaymentReconciliation.SharedKernel.Abstractions;

namespace PaymentReconciliation.Modules.Reconciliation.Application;

public interface IReviewSlaProcessor
{
    Task<int> RunAsync(CancellationToken cancellationToken = default);
}

// A break with no deadline is a break nobody owes a decision on. This sweep
// finds open breaks past their SLA, records one escalation per payment per day
// (the unique index dedupes), and raises an audit event per escalation.
public sealed class ReviewSlaProcessor(
    IServiceScopeFactory scopeFactory,
    IOptions<ReconciliationSlaOptions> options,
    ILogger<ReviewSlaProcessor> logger) : IReviewSlaProcessor
{
    private static readonly HashSet<string> BreakOutcomes =
    [
        nameof(ReconciliationOutcome.Unmatched),
        nameof(ReconciliationOutcome.AmountMismatch),
        nameof(ReconciliationOutcome.Overpaid),
        nameof(ReconciliationOutcome.Ambiguous)
    ];

    public async Task<int> RunAsync(CancellationToken cancellationToken = default)
    {
        if (!options.Value.Enabled)
        {
            return 0;
        }

        var now = DateTimeOffset.UtcNow;
        var breached = await FindBreachedBreaksAsync(now, cancellationToken);
        if (breached.Count == 0)
        {
            return 0;
        }

        var today = DateOnly.FromDateTime(now.UtcDateTime);
        var escalated = 0;

        foreach (var breakItem in breached)
        {
            cancellationToken.ThrowIfCancellationRequested();

            using var scope = scopeFactory.CreateScope();
            scope.ServiceProvider.GetRequiredService<ITenantContext>()
                .Set(new TenantContextSnapshot(breakItem.TenantId, string.Empty, null, null, false));

            var dbContext = scope.ServiceProvider.GetRequiredService<IAppDbContext>();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            var alreadyEscalated = await dbContext.Set<ReconciliationSlaEscalation>()
                .AnyAsync(escalation => escalation.PaymentId == breakItem.PaymentId
                                        && escalation.EscalationDate == today,
                    cancellationToken);
            if (alreadyEscalated)
            {
                continue;
            }

            dbContext.Set<ReconciliationSlaEscalation>().Add(ReconciliationSlaEscalation.Create(
                breakItem.TenantId,
                breakItem.PaymentId,
                breakItem.Outcome,
                breakItem.AgeHours,
                breakItem.SlaHours,
                now));
            await unitOfWork.DispatchDomainEventsAsync(cancellationToken);
            try
            {
                await unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                // A concurrent sweep escalated this break first; the unique
                // index is the real dedupe.
                continue;
            }

            escalated += 1;
        }

        if (escalated > 0)
        {
            logger.LogWarning(
                "Escalated {Count} reconciliation break(s) past their SLA.",
                escalated);
        }

        return escalated;
    }

    private async Task<List<BreachedBreak>> FindBreachedBreaksAsync(
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        List<(Guid TenantId, Guid PaymentId, string Outcome, DateTimeOffset CreatedAt)> latest;

        using (var lookupScope = scopeFactory.CreateScope())
        {
            var dbContext = lookupScope.ServiceProvider.GetRequiredService<IAppDbContext>();
            var connection = (NpgsqlConnection)dbContext.Database.GetDbConnection();
            if (connection.State != ConnectionState.Open)
            {
                await connection.OpenAsync(cancellationToken);
            }

            await using var command = connection.CreateCommand();
            command.CommandText =
                """
                SELECT DISTINCT ON (records.tenant_id, records.payment_id)
                    records.tenant_id, records.payment_id, records.outcome, records.created_at
                FROM reconciliation.reconciliation_records AS records
                ORDER BY records.tenant_id, records.payment_id, records.created_at DESC
                """;

            latest = [];
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                latest.Add((
                    reader.GetGuid(0),
                    reader.GetGuid(1),
                    reader.GetString(2),
                    reader.GetFieldValue<DateTimeOffset>(3)));
            }
        }

        return latest
            .Where(item => BreakOutcomes.Contains(item.Outcome))
            .Select(item =>
            {
                var ageHours = (now - item.CreatedAt).TotalHours;
                var slaHours = (double?)options.Value.HoursFor(item.Outcome)
                    ?? options.Value.DefaultHours;
                return new BreachedBreak(
                    item.TenantId,
                    item.PaymentId,
                    item.Outcome,
                    ageHours,
                    Math.Max(0, slaHours));
            })
            .Where(item => item.AgeHours > item.SlaHours)
            .OrderByDescending(item => item.AgeHours)
            .Take(200)
            .ToList();
    }

    private sealed record BreachedBreak(
        Guid TenantId,
        Guid PaymentId,
        string Outcome,
        double AgeHours,
        double SlaHours);
}
