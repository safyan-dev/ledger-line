using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PaymentReconciliation.Modules.Reconciliation.Domain;
using PaymentReconciliation.Modules.Tenancy.Domain;
using PaymentReconciliation.Persistence;
using PaymentReconciliation.Persistence.Abstractions;
using PaymentReconciliation.SharedKernel.Abstractions;
using PaymentReconciliation.Tests.Integration.Infrastructure;
using Xunit;

namespace PaymentReconciliation.Tests.Integration;

[Collection(LedgerlineCollection.Name)]
public sealed class ReconciliationSettingsTests(LedgerlineAppFactory factory)
{
    [Fact]
    public async Task Settings_default_to_the_standard_cascade()
    {
        var client = factory.CreateClient();
        var session = await client.RegisterTenantAsync(NewSlug("settings-default"));

        var response = await client.SendAsync(client.Authorized(
            HttpMethod.Get,
            "/api/reconciliation/settings",
            session));

        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(body.GetProperty("autoMatchEnabled").GetBoolean());
        var strategies = body.GetProperty("enabledStrategies").EnumerateArray()
            .Select(item => item.GetString())
            .ToList();
        Assert.Equal(
            ["OrderId", "ExactReference", "CustomerAndAmount", "AmountAndDate"],
            strategies);
        Assert.Equal(3, body.GetProperty("amountDateWindowDays").GetInt32());
    }

    [Fact]
    public async Task Updating_settings_requires_the_plan_feature()
    {
        var client = factory.CreateClient();
        var free = await client.RegisterTenantAsync(NewSlug("settings-free"));

        var response = await client.SendAsync(client.Authorized(
            HttpMethod.Put,
            "/api/reconciliation/settings",
            free,
            JsonContent.Create(new
            {
                autoMatchEnabled = false,
                enabledStrategies = new[] { "OrderId" },
                amountDateWindowDays = 3
            })));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("plan.feature_not_included", body.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Growth_tenant_can_disable_auto_match()
    {
        var client = factory.CreateClient();
        var session = await client.RegisterTenantAsync(NewSlug("settings-growth"), "growth");

        var updated = await client.SendAsync(client.Authorized(
            HttpMethod.Put,
            "/api/reconciliation/settings",
            session,
            JsonContent.Create(new
            {
                autoMatchEnabled = false,
                enabledStrategies = new[] { "OrderId", "ExactReference" },
                amountDateWindowDays = 7
            })));

        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        var body = await updated.Content.ReadFromJsonAsync<JsonElement>();
        Assert.False(body.GetProperty("autoMatchEnabled").GetBoolean());
        Assert.Equal(7, body.GetProperty("amountDateWindowDays").GetInt32());

        await client.CreateOrderAsync(session, 100);
        var providerPaymentId = WebhookTestClient.NewProviderPaymentId();
        var webhook = WebhookTestClient.PaymentPayload(
            WebhookTestClient.NewEventId(),
            providerPaymentId,
            100,
            reference: "ORD-NOMATCH");
        var sent = await WebhookTestClient.SendSignedAsync(client, session.TenantSlug, webhook);
        sent.EnsureSuccessStatusCode();

        using var scope = factory.Services.CreateScope();
        SetTenant(scope, session.TenantId);
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var record = await WaitForRecordAsync(dbContext, session.TenantId, providerPaymentId);
        Assert.Equal(ReconciliationOutcome.Unmatched.ToString(), record.Outcome.ToString());
        Assert.Contains("Auto match is disabled", record.Reason);
    }

    [Fact]
    public async Task Non_owner_cannot_update_settings()
    {
        var client = factory.CreateClient();
        var owner = await client.RegisterTenantAsync(NewSlug("settings-owner"), "growth");
        var memberTenant = await client.RegisterTenantAsync(NewSlug("settings-member"));

        await factory.AddMembershipAsync(owner.TenantId, memberTenant.UserId, TenantRole.Finance);
        var memberSession = await client.LoginAsync(
            $"owner@{memberTenant.TenantSlug}.test",
            owner.TenantId,
            owner.TenantSlug);

        var response = await client.SendAsync(client.Authorized(
            HttpMethod.Put,
            "/api/reconciliation/settings",
            memberSession,
            JsonContent.Create(new
            {
                autoMatchEnabled = false,
                enabledStrategies = new[] { "OrderId" },
                amountDateWindowDays = 3
            })));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    private static async Task<ReconciliationRecord> WaitForRecordAsync(
        AppDbContext dbContext,
        Guid tenantId,
        string providerPaymentId)
    {
        var deadline = DateTime.UtcNow.AddSeconds(15);
        while (DateTime.UtcNow < deadline)
        {
            var payment = await dbContext.Set<Modules.Payments.Domain.Payment>()
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(candidate =>
                    candidate.TenantId == tenantId
                    && candidate.ProviderPaymentId == providerPaymentId);
            if (payment is not null)
            {
                var record = await dbContext.Set<ReconciliationRecord>()
                    .IgnoreQueryFilters()
                    .FirstOrDefaultAsync(candidate => candidate.PaymentId == payment.Id);
                if (record is not null)
                {
                    return record;
                }
            }

            await Task.Delay(200);
        }

        throw new TimeoutException("The reconciliation record never appeared for the payment.");
    }

    private static void SetTenant(IServiceScope scope, Guid tenantId)
        => scope.ServiceProvider.GetRequiredService<ITenantContext>()
            .Set(new TenantContextSnapshot(tenantId, string.Empty, null, null, false));

    private static string NewSlug(string prefix)
        => $"{prefix}-{Guid.NewGuid().ToString("N")[..10]}";
}
