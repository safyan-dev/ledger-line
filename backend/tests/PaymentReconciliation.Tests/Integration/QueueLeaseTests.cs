using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using PaymentReconciliation.Modules.Reconciliation.Application;
using PaymentReconciliation.Modules.Reconciliation.Domain;
using PaymentReconciliation.Modules.Reconciliation.Infrastructure;
using PaymentReconciliation.Modules.Webhooks.Application;
using PaymentReconciliation.Modules.Webhooks.Domain;
using PaymentReconciliation.Modules.Webhooks.Infrastructure;
using PaymentReconciliation.Persistence;
using PaymentReconciliation.SharedKernel.Abstractions;
using PaymentReconciliation.Tests.Integration.Infrastructure;
using Xunit;

namespace PaymentReconciliation.Tests.Integration;

[Collection(LedgerlineCollection.Name)]
public sealed class QueueLeaseTests(LedgerlineAppFactory factory)
{
    [Fact]
    public async Task Claim_stamps_lease_columns_and_retry_clears_them()
    {
        var client = factory.CreateClient();
        var session = await client.RegisterTenantAsync(NewSlug("lease"));
        var receivedAt = DateTimeOffset.UtcNow.AddMinutes(5);
        var eventId = Guid.NewGuid();

        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            scope.ServiceProvider.GetRequiredService<ITenantContext>().Set(
                new TenantContextSnapshot(session.TenantId, session.TenantSlug, session.UserId, "Owner", false));
            dbContext.Set<WebhookEvent>().Add(WebhookEvent.Create(
                "mock",
                $"evt_lease_{eventId:N}",
                "payment.succeeded",
                "{\"id\":\"evt_lease\",\"type\":\"payment.succeeded\",\"data\":{}}",
                null,
                receivedAt,
                tenantId: session.TenantId));
            await dbContext.SaveChangesAsync();
        }

        Guid claimedId;
        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var rowId = await dbContext.Set<WebhookEvent>()
                .IgnoreQueryFilters()
                .Where(webhookEvent => webhookEvent.ProviderEventId == $"evt_lease_{eventId:N}")
                .Select(webhookEvent => webhookEvent.Id)
                .SingleAsync();
            var outbox = scope.ServiceProvider.GetRequiredService<IWebhookOutbox>();
            var claimed = await outbox.ClaimDueAsync(50, receivedAt.AddMinutes(1));
            claimedId = claimed.Single(item => item.WebhookEventId == rowId).WebhookEventId;
        }

        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var stored = await dbContext.Set<WebhookEvent>()
                .IgnoreQueryFilters()
                .SingleAsync(webhookEvent => webhookEvent.Id == claimedId);
            Assert.Equal(WebhookStatus.Processing, stored.Status);
            Assert.NotNull(stored.ClaimedAt);
            Assert.False(string.IsNullOrWhiteSpace(stored.ClaimedBy));
        }

        using (var scope = factory.Services.CreateScope())
        {
            var outbox = scope.ServiceProvider.GetRequiredService<IWebhookOutbox>();
            await outbox.ScheduleRetryAsync(claimedId, "transient_failure", DateTimeOffset.UtcNow);
        }

        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var stored = await dbContext.Set<WebhookEvent>()
                .IgnoreQueryFilters()
                .SingleAsync(webhookEvent => webhookEvent.Id == claimedId);
            Assert.Equal(WebhookStatus.Received, stored.Status);
            Assert.Null(stored.ClaimedAt);
            Assert.Null(stored.ClaimedBy);
        }
    }

    [Fact]
    public async Task Expired_processing_webhook_event_is_recovered_by_lease()
    {
        var client = factory.CreateClient();
        var session = await client.RegisterTenantAsync(NewSlug("lease-rec"));
        var receivedAt = DateTimeOffset.UtcNow.AddMinutes(5);
        var eventId = Guid.NewGuid();

        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            scope.ServiceProvider.GetRequiredService<ITenantContext>().Set(
                new TenantContextSnapshot(session.TenantId, session.TenantSlug, session.UserId, "Owner", false));
            dbContext.Set<WebhookEvent>().Add(WebhookEvent.Create(
                "mock",
                $"evt_leaserec_{eventId:N}",
                "payment.succeeded",
                "{\"id\":\"evt_leaserec\",\"type\":\"payment.succeeded\",\"data\":{}}",
                null,
                receivedAt,
                tenantId: session.TenantId));
            await dbContext.SaveChangesAsync();
        }

        Guid stuckId;
        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var rowId = await dbContext.Set<WebhookEvent>()
                .IgnoreQueryFilters()
                .Where(webhookEvent => webhookEvent.ProviderEventId == $"evt_leaserec_{eventId:N}")
                .Select(webhookEvent => webhookEvent.Id)
                .SingleAsync();
            var outbox = scope.ServiceProvider.GetRequiredService<IWebhookOutbox>();
            var claimed = await outbox.ClaimDueAsync(50, receivedAt.AddMinutes(1));
            stuckId = claimed.Single(item => item.WebhookEventId == rowId).WebhookEventId;
        }

        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await dbContext.Set<WebhookEvent>()
                .IgnoreQueryFilters()
                .Where(webhookEvent => webhookEvent.Id == stuckId)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(webhookEvent => webhookEvent.ClaimedAt, DateTimeOffset.UtcNow.AddHours(-1)));
        }

        using (var scope = factory.Services.CreateScope())
        {
            var options = Options.Create(new WebhookIngestionOptions
            {
                StuckMinutes = 60,
                LeaseMinutes = 1,
                OutboxConcurrency = 1,
                MaxAttempts = 5
            });
            var processor = new WebhookRecoveryProcessor(
                scope.ServiceProvider.GetRequiredService<IServiceScopeFactory>(),
                options,
                NullLogger<WebhookRecoveryProcessor>.Instance);
            await processor.RecoverStuckEventsAsync(CancellationToken.None);
        }

        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var stored = await dbContext.Set<WebhookEvent>()
                .IgnoreQueryFilters()
                .SingleAsync(webhookEvent => webhookEvent.Id == stuckId);
            Assert.Equal(WebhookStatus.Received, stored.Status);
            Assert.Equal("processing_interrupted", stored.FailureReason);
            Assert.Null(stored.ClaimedAt);
        }
    }

    [Fact]
    public async Task Expired_processing_reconcile_request_is_requeued_then_failed()
    {
        var client = factory.CreateClient();
        var session = await client.RegisterTenantAsync(NewSlug("req-lease"));
        var requestId = Guid.NewGuid();

        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            scope.ServiceProvider.GetRequiredService<ITenantContext>().Set(
                new TenantContextSnapshot(session.TenantId, session.TenantSlug, session.UserId, "Owner", false));
            dbContext.Set<ReconcileRequest>().Add(ReconcileRequest.Create(
                session.TenantId,
                Guid.NewGuid(),
                DateTimeOffset.UtcNow.AddHours(-2)));
            await dbContext.SaveChangesAsync();
            requestId = dbContext.Set<ReconcileRequest>()
                .AsNoTracking()
                .OrderByDescending(request => request.RequestedAt)
                .First(request => request.TenantId == session.TenantId).Id;
        }

        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await dbContext.Set<ReconcileRequest>()
                .Where(request => request.Id == requestId)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(request => request.Status, ReconcileRequestStatus.Processing)
                    .SetProperty(request => request.ClaimedAt, DateTimeOffset.UtcNow.AddHours(-1)));
        }

        using (var scope = factory.Services.CreateScope())
        {
            var queue = scope.ServiceProvider.GetRequiredService<IReconcileRequestQueue>();
            var recovered = await queue.RequeueExpiredAsync(6, DateTimeOffset.UtcNow);
            Assert.Equal(1, recovered);
        }

        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var stored = await dbContext.Set<ReconcileRequest>().SingleAsync(request => request.Id == requestId);
            Assert.Equal(ReconcileRequestStatus.Pending, stored.Status);
            Assert.Equal(1, stored.AttemptCount);
            Assert.Equal("processing_interrupted", stored.LastError);
            Assert.Null(stored.ClaimedAt);
        }

        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await dbContext.Set<ReconcileRequest>()
                .Where(request => request.Id == requestId)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(request => request.Status, ReconcileRequestStatus.Processing)
                    .SetProperty(request => request.ClaimedAt, DateTimeOffset.UtcNow.AddHours(-1)));
        }

        using (var scope = factory.Services.CreateScope())
        {
            var queue = scope.ServiceProvider.GetRequiredService<IReconcileRequestQueue>();
            await queue.RequeueExpiredAsync(2, DateTimeOffset.UtcNow);
        }

        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var stored = await dbContext.Set<ReconcileRequest>().SingleAsync(request => request.Id == requestId);
            Assert.Equal(ReconcileRequestStatus.Failed, stored.Status);
        }
    }

    [Fact]
    public async Task Fresh_lease_is_not_requeued()
    {
        var client = factory.CreateClient();
        var session = await client.RegisterTenantAsync(NewSlug("req-fresh"));
        var requestId = Guid.NewGuid();

        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            scope.ServiceProvider.GetRequiredService<ITenantContext>().Set(
                new TenantContextSnapshot(session.TenantId, session.TenantSlug, session.UserId, "Owner", false));
            dbContext.Set<ReconcileRequest>().Add(ReconcileRequest.Create(
                session.TenantId,
                Guid.NewGuid(),
                DateTimeOffset.UtcNow));
            await dbContext.SaveChangesAsync();
            requestId = dbContext.Set<ReconcileRequest>()
                .AsNoTracking()
                .OrderByDescending(request => request.RequestedAt)
                .First(request => request.TenantId == session.TenantId).Id;
            await dbContext.Set<ReconcileRequest>()
                .Where(request => request.Id == requestId)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(request => request.Status, ReconcileRequestStatus.Processing)
                    .SetProperty(request => request.ClaimedAt, DateTimeOffset.UtcNow));
        }

        using (var scope = factory.Services.CreateScope())
        {
            var queue = scope.ServiceProvider.GetRequiredService<IReconcileRequestQueue>();
            var recovered = await queue.RequeueExpiredAsync(6, DateTimeOffset.UtcNow);
            Assert.Equal(0, recovered);
        }

        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var stored = await dbContext.Set<ReconcileRequest>().SingleAsync(request => request.Id == requestId);
            Assert.Equal(ReconcileRequestStatus.Processing, stored.Status);
        }
    }

    [Fact]
    public void Next_recheck_uses_recheck_interval_not_defer_window()
    {
        var policy = new CutoffPolicy(
            Options.Create(new ReconciliationCutoffOptions
            {
                Enabled = true,
                WindowMinutes = 120,
                RecheckIntervalMinutes = 15
            }),
            new StubTenantTimeZone());

        var next = policy.NextRecheckAt(DateTimeOffset.UtcNow);

        Assert.True((next - DateTimeOffset.UtcNow).TotalMinutes is > 10 and < 20);
    }

    private sealed class StubTenantTimeZone : ITenantTimeZone
    {
        public Task<TimeZoneInfo> ResolveAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(TimeZoneInfo.Utc);

        public Task<DateTimeOffset> DayStartAsync(DateTimeOffset instant, CancellationToken cancellationToken = default)
            => Task.FromResult(new DateTimeOffset(instant.Year, instant.Month, instant.Day, 0, 0, 0, instant.Offset));

        public Task<DateTimeOffset> MonthStartAsync(DateTimeOffset instant, CancellationToken cancellationToken = default)
            => Task.FromResult(new DateTimeOffset(instant.Year, instant.Month, 1, 0, 0, 0, instant.Offset));
    }

    private static string NewSlug(string prefix)
        => $"{prefix}-{Guid.NewGuid().ToString("N")[..10]}";
}
