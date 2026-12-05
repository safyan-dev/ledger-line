using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using PaymentReconciliation.Modules.Auditing.Domain;
using PaymentReconciliation.Modules.Reconciliation.Application;
using PaymentReconciliation.Modules.Reconciliation.Contracts;
using PaymentReconciliation.Modules.Reconciliation.Domain;
using PaymentReconciliation.Modules.Reconciliation.Infrastructure;
using PaymentReconciliation.Modules.Payments.Domain;
using PaymentReconciliation.Persistence;
using PaymentReconciliation.Persistence.Abstractions;
using PaymentReconciliation.SharedKernel.Abstractions;
using PaymentReconciliation.SharedKernel.Domain;
using PaymentReconciliation.Tests.Integration.Infrastructure;
using Xunit;

namespace PaymentReconciliation.Tests.Integration;

[Collection(LedgerlineCollection.Name)]
public sealed class ReconciliationOpsMetricsTests(LedgerlineAppFactory factory)
{
    [Fact]
    public async Task Stp_rate_excludes_manual_matches()
    {
        var session = await client_RegisterTenantAsync("stp");

        await SeedRecordsAsync(session.TenantId,
            (ReconciliationOutcome.Matched, MatchStrategy.ExactReference, HoursAgo(24)),
            (ReconciliationOutcome.Matched, MatchStrategy.ExactReference, HoursAgo(48)),
            (ReconciliationOutcome.ManuallyMatched, MatchStrategy.Manual, HoursAgo(72)));

        using var scope = factory.Services.CreateScope();
        await SetTenantAsync(scope, session.TenantId);
        var reporting = scope.ServiceProvider.GetRequiredService<IReconciliationReporting>();
        var metrics = await reporting.GetOpsMetricsAsync(DateTimeOffset.UtcNow);

        Assert.Equal(66.7m, metrics.StpRate7d);
    }

    [Fact]
    public async Task Break_aging_buckets_cover_latest_outcome_per_payment()
    {
        var session = await client_RegisterTenantAsync("aging");

        await SeedRecordsAsync(session.TenantId,
            (ReconciliationOutcome.Unmatched, MatchStrategy.None, HoursAgo(12)),
            (ReconciliationOutcome.AmountMismatch, MatchStrategy.OrderId, HoursAgo(48)),
            (ReconciliationOutcome.Overpaid, MatchStrategy.ExactReference, HoursAgo(96)),
            (ReconciliationOutcome.Ambiguous, MatchStrategy.CustomerAndAmount, HoursAgo(200)),
            (ReconciliationOutcome.Unmatched, MatchStrategy.None, HoursAgo(900)),
            // A matched record for a second payment of the first payment's
            // order... keep it simple: a matched record that must not count as open.
            (ReconciliationOutcome.Matched, MatchStrategy.ExactReference, HoursAgo(30)));

        using var scope = factory.Services.CreateScope();
        await SetTenantAsync(scope, session.TenantId);
        var reporting = scope.ServiceProvider.GetRequiredService<IReconciliationReporting>();
        var metrics = await reporting.GetOpsMetricsAsync(DateTimeOffset.UtcNow);

        var aging = metrics.Aging.ToDictionary(bucket => bucket.Label, bucket => bucket.Count);
        Assert.Equal(1, aging["<24h"]);
        Assert.Equal(1, aging["1-3d"]);
        Assert.Equal(1, aging["3-7d"]);
        Assert.Equal(1, aging["7-30d"]);
        Assert.Equal(1, aging["30d+"]);
        Assert.Equal(5, metrics.OpenBreaks);
        Assert.NotNull(metrics.OldestOpenBreakHours);
        Assert.True(metrics.OldestOpenBreakHours! > 890);
    }

    [Fact]
    public async Task Sla_escalation_runs_once_per_day_and_writes_audit()
    {
        var session = await client_RegisterTenantAsync("sla");

        var paymentId = await SeedRecordsAsync(session.TenantId,
            (ReconciliationOutcome.Unmatched, MatchStrategy.None, HoursAgo(72)));

        using (var scope = factory.Services.CreateScope())
        {
            var processor = new ReviewSlaProcessor(
                scope.ServiceProvider.GetRequiredService<IServiceScopeFactory>(),
                Options.Create(new ReconciliationSlaOptions { Enabled = true, DefaultHours = 48 }),
                NullLogger<ReviewSlaProcessor>.Instance);
            // The sweep is cross-tenant: other tests' breaks may escalate too,
            // so only this tenant's outcome is asserted.
            await processor.RunAsync();
        }

        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var escalations = await dbContext.Set<ReconciliationSlaEscalation>()
                .IgnoreQueryFilters()
                .Where(escalation => escalation.TenantId == session.TenantId)
                .ToListAsync();
            Assert.Single(escalations);
        }

        using (var scope = factory.Services.CreateScope())
        {
            var processor = new ReviewSlaProcessor(
                scope.ServiceProvider.GetRequiredService<IServiceScopeFactory>(),
                Options.Create(new ReconciliationSlaOptions { Enabled = true, DefaultHours = 48 }),
                NullLogger<ReviewSlaProcessor>.Instance);
            await processor.RunAsync();
        }

        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var escalations = await dbContext.Set<ReconciliationSlaEscalation>()
                .IgnoreQueryFilters()
                .Where(escalation => escalation.TenantId == session.TenantId)
                .ToListAsync();
            var audit = await dbContext.Set<AuditLog>()
                .IgnoreQueryFilters()
                .Where(log => log.EntityId == paymentId && log.Action == "review.sla_breached")
                .ToListAsync();

            Assert.Single(escalations);
            Assert.Single(audit);
        }
    }

    private async Task<Guid> SeedRecordsAsync(
        Guid tenantId,
        params (ReconciliationOutcome Outcome, MatchStrategy Strategy, DateTimeOffset CreatedAt)[] records)
    {
        using var scope = factory.Services.CreateScope();
        await SetTenantAsync(scope, tenantId);
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        Guid? lastPaymentId = null;
        var paymentIds = new List<Guid>();
        foreach (var (outcome, strategy, createdAt) in records)
        {
            var payment = Payment.Create(
                "mock",
                $"pay_{Guid.NewGuid():N}",
                new Money(100m, "USD"),
                null,
                null,
                null,
                createdAt,
                AuditActor.System,
                tenantId: tenantId);
            dbContext.Set<Payment>().Add(payment);
            paymentIds.Add(payment.Id);
            lastPaymentId = payment.Id;
        }

        await unitOfWork.SaveChangesAsync();

        for (var index = 0; index < records.Length; index++)
        {
            var (outcome, strategy, createdAt) = records[index];
            dbContext.Set<ReconciliationRecord>().Add(ReconciliationRecord.Create(
                paymentIds[index],
                null,
                outcome,
                strategy,
                100m,
                100m,
                "USD",
                null,
                null,
                AuditActor.System,
                createdAt,
                tenantId));
        }

        await unitOfWork.SaveChangesAsync();
        return lastPaymentId!.Value;
    }

    private static DateTimeOffset HoursAgo(double hours)
        => DateTimeOffset.UtcNow.AddHours(-hours);

    private async Task<TestSession> client_RegisterTenantAsync(string prefix)
    {
        var client = factory.CreateClient();
        return await client.RegisterTenantAsync($"{prefix}-{Guid.NewGuid().ToString("N")[..10]}");
    }

    private static async Task SetTenantAsync(IServiceScope scope, Guid tenantId)
        => scope.ServiceProvider.GetRequiredService<ITenantContext>()
            .Set(new TenantContextSnapshot(tenantId, string.Empty, null, null, false));
}
