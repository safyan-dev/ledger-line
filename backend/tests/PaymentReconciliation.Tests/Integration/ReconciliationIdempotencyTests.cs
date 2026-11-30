using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PaymentReconciliation.Modules.Reconciliation.Domain;
using PaymentReconciliation.Persistence;
using PaymentReconciliation.SharedKernel.Abstractions;
using PaymentReconciliation.Tests.Integration.Infrastructure;
using Xunit;

namespace PaymentReconciliation.Tests.Integration;

[Collection(LedgerlineCollection.Name)]
public sealed class ReconciliationIdempotencyTests(LedgerlineAppFactory factory)
{
    [Fact]
    public async Task A_retried_request_cannot_create_a_second_record()
    {
        var client = factory.CreateClient();
        var owner = await client.RegisterTenantAsync(NewSlug("idempotent"));
        var paymentId = await SendPaymentAsync(client, owner);

        await WebhookTestClient.WaitForReconciliationAsync(client, owner, paymentId);

        using var scope = factory.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<ITenantContext>()
            .Set(new TenantContextSnapshot(owner.TenantId, owner.TenantSlug, owner.UserId, "Owner", false));

        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var existing = await dbContext.Set<ReconciliationRecord>()
            .FirstAsync(record => record.PaymentId == paymentId);

        var requestId = Guid.NewGuid();
        existing.AttachRequest(requestId);

        // A second record for the same payment and request must be rejected by the
        // unique index, which is what makes the worker safe to retry.
        var duplicate = ReconciliationRecord.Create(
            paymentId,
            orderId: null,
            ReconciliationOutcome.Unmatched,
            MatchStrategy.None,
            expectedAmount: null,
            actualAmount: 100m,
            currency: "USD",
            reason: "duplicate attempt",
            notes: null,
            AuditActor.System,
            tenantId: owner.TenantId);

        duplicate.AttachRequest(requestId);
        dbContext.Set<ReconciliationRecord>().Add(duplicate);

        await Assert.ThrowsAsync<DbUpdateException>(() => dbContext.SaveChangesAsync());
    }

    private static async Task<Guid> SendPaymentAsync(HttpClient client, TestSession owner)
    {
        var eventId = WebhookTestClient.NewEventId();
        var payload = WebhookTestClient.PaymentPayload(
            eventId,
            WebhookTestClient.NewProviderPaymentId(),
            100m,
            reference: $"IDEM-{Guid.NewGuid():N}");

        var ack = await WebhookTestClient.SendSignedAsync(client, owner.TenantSlug, payload);
        Assert.Equal(System.Net.HttpStatusCode.Accepted, ack.StatusCode);

        var webhook = await WebhookTestClient.WaitForEventAsync(
            client,
            owner,
            eventId,
            item => item.GetProperty("status").GetString() == "Processed");

        return webhook.GetProperty("paymentId").GetGuid();
    }

    private static string NewSlug(string prefix) => $"{prefix}-{Guid.NewGuid():N}"[..28].ToLowerInvariant();
}
