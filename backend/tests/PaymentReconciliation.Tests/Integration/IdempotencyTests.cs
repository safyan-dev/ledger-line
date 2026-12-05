using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PaymentReconciliation.Persistence;
using PaymentReconciliation.Tests.Integration.Infrastructure;
using Xunit;

namespace PaymentReconciliation.Tests.Integration;

[Collection(LedgerlineCollection.Name)]
public sealed class IdempotencyTests(LedgerlineAppFactory factory)
{
    [Fact]
    public async Task Recording_a_payment_with_the_same_key_replays_the_same_payment()
    {
        var client = factory.CreateClient();
        var session = await client.RegisterTenantAsync(NewSlug("idem-pay"));

        HttpRequestMessage RecordPayment(string key, decimal amount)
        {
            var request = client.Authorized(HttpMethod.Post, "/api/payments", session, JsonContent.Create(new
            {
                provider = "manual",
                amount,
                currency = "USD",
                customerName = "Idempotent customer",
                reference = $"REF-{session.TenantId:N}"[..16]
            }));
            request.Headers.Add("Idempotency-Key", key);
            return request;
        }

        var first = await client.SendAsync(RecordPayment("key-record-1", 100m));
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        var firstBody = await first.Content.ReadFromJsonAsync<JsonElement>();
        var paymentId = firstBody.GetProperty("id").GetGuid();

        var replay = await client.SendAsync(RecordPayment("key-record-1", 100m));
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        var replayBody = await replay.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(paymentId, replayBody.GetProperty("id").GetGuid());

        var reuse = await client.SendAsync(RecordPayment("key-record-1", 250m));
        Assert.Equal(HttpStatusCode.Conflict, reuse.StatusCode);
        var reuseBody = await reuse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("idempotency.key_reuse", reuseBody.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Refunding_with_the_same_key_replays_the_same_refund()
    {
        var client = factory.CreateClient();
        var session = await client.RegisterTenantAsync(NewSlug("idem-refund"), "growth");
        var orderId = await client.CreateOrderAsync(session, 100);

        var paymentResponse = await client.SendAsync(client.Authorized(HttpMethod.Post, "/api/payments", session,
            JsonContent.Create(new { provider = "manual", amount = 100m, currency = "USD" })));
        paymentResponse.EnsureSuccessStatusCode();
        var paymentBody = await paymentResponse.Content.ReadFromJsonAsync<JsonElement>();
        var paymentId = paymentBody.GetProperty("id").GetGuid();

        var matchResponse = await client.SendAsync(client.Authorized(
            HttpMethod.Post,
            "/api/reconciliation/manual-match",
            session,
            JsonContent.Create(new { paymentId, orderId })));
        matchResponse.EnsureSuccessStatusCode();

        HttpRequestMessage Refund(string key, decimal amount)
        {
            var request = client.Authorized(HttpMethod.Post, $"/api/payments/{paymentId}/refunds", session,
                JsonContent.Create(new { amount, reason = "Duplicate charge" }));
            request.Headers.Add("Idempotency-Key", key);
            return request;
        }

        var first = await client.SendAsync(Refund("key-refund-1", 30m));
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        var firstBody = await first.Content.ReadFromJsonAsync<JsonElement>();
        var refundId = firstBody.GetProperty("id").GetGuid();

        var replay = await client.SendAsync(Refund("key-refund-1", 30m));
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        var replayBody = await replay.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(refundId, replayBody.GetProperty("id").GetGuid());

        var reuse = await client.SendAsync(Refund("key-refund-1", 50m));
        Assert.Equal(HttpStatusCode.Conflict, reuse.StatusCode);
        var reuseBody = await reuse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("idempotency.key_reuse", reuseBody.GetProperty("code").GetString());

        var order = await GetOrderPaidAmountAsync(session.TenantId, orderId);
        Assert.Equal(70m, order);
    }

    [Fact]
    public async Task Requests_without_a_key_behave_as_before()
    {
        var client = factory.CreateClient();
        var session = await client.RegisterTenantAsync(NewSlug("idem-none"));

        HttpRequestMessage RecordPayment() => client.Authorized(HttpMethod.Post, "/api/payments", session,
            JsonContent.Create(new { provider = "manual", amount = 100m, currency = "USD" }));

        var first = await client.SendAsync(RecordPayment());
        var second = await client.SendAsync(RecordPayment());

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        var firstId = (await first.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
        var secondId = (await second.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
        Assert.NotEqual(firstId, secondId);
    }

    private async Task<decimal> GetOrderPaidAmountAsync(Guid tenantId, Guid orderId)
    {
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var order = await dbContext.Set<Modules.Orders.Domain.Order>()
            .IgnoreQueryFilters()
            .SingleAsync(candidate => candidate.Id == orderId && candidate.TenantId == tenantId);
        return order.PaidAmount;
    }

    private static string NewSlug(string prefix)
        => $"{prefix}-{Guid.NewGuid().ToString("N")[..10]}";
}
