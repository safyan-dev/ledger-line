using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PaymentReconciliation.Modules.Reconciliation.Domain;
using PaymentReconciliation.Modules.Payments.Domain;
using PaymentReconciliation.Persistence;
using PaymentReconciliation.SharedKernel.Abstractions;
using PaymentReconciliation.Tests.Integration.Infrastructure;
using Xunit;

namespace PaymentReconciliation.Tests.Integration;

[Collection(LedgerlineCollection.Name)]
public sealed class NormalizedLookupTests(LedgerlineAppFactory factory)
{
    [Fact]
    public async Task Reference_matching_survives_case_differences_via_normalized_columns()
    {
        var client = factory.CreateClient();
        var session = await client.RegisterTenantAsync(NewSlug("norm"));

        await client.CreateOrderAsync(session, 100, orderNumber: "ORD-MiXeD-42");

        var providerPaymentId = WebhookTestClient.NewProviderPaymentId();
        var webhook = WebhookTestClient.PaymentPayload(
            WebhookTestClient.NewEventId(),
            providerPaymentId,
            100,
            reference: "ord-mixed-42");
        var sent = await WebhookTestClient.SendSignedAsync(client, session.TenantSlug, webhook);
        sent.EnsureSuccessStatusCode();

        using var scope = factory.Services.CreateScope();
        SetTenant(scope, session.TenantId);
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var record = await WaitForRecordAsync(dbContext, session.TenantId, providerPaymentId);

        Assert.Equal(ReconciliationOutcome.Matched, record.Outcome);
        Assert.Equal(MatchStrategy.ExactReference, record.Strategy);
    }

    private static async Task<ReconciliationRecord> WaitForRecordAsync(
        AppDbContext dbContext,
        Guid tenantId,
        string providerPaymentId)
    {
        var deadline = DateTime.UtcNow.AddSeconds(15);
        while (DateTime.UtcNow < deadline)
        {
            var payment = await dbContext.Set<Payment>()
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
