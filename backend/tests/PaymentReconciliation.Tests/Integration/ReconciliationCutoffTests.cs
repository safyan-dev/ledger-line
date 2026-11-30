using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using PaymentReconciliation.Modules.Reconciliation.Application;
using PaymentReconciliation.Modules.Reconciliation.Domain;
using PaymentReconciliation.Persistence;
using PaymentReconciliation.Persistence.Abstractions;
using PaymentReconciliation.Tests.Integration.Infrastructure;
using PaymentReconciliation.SharedKernel.Abstractions;
using Xunit;

namespace PaymentReconciliation.Tests.Integration;

[Collection(LedgerlineCollection.Name)]
public sealed class ReconciliationCutoffTests(LedgerlineAppFactory factory)
{
    [Fact]
    public async Task Unmatched_payment_is_deferred_not_finalised()
    {
        var client = factory.CreateClient();
        var owner = await client.RegisterTenantAsync(NewSlug("cutoffdefer"));
        var reference = $"DEFER-{Guid.NewGuid():N}";

        var paymentId = await SendPaymentAsync(client, owner, reference);

        var payment = await WebhookTestClient.GetPaymentAsync(client, owner, paymentId);
        Assert.Equal("Received", payment.GetProperty("status").GetString());

        var records = await WebhookTestClient.WaitForReconciliationAsync(client, owner, paymentId);
        var record = Assert.Single(records);
        Assert.Equal("PendingCutoff", record.GetProperty("outcome").GetString());
    }

    [Fact]
    public async Task Deferred_payment_resolves_when_the_order_appears()
    {
        var client = factory.CreateClient();
        var owner = await client.RegisterTenantAsync(NewSlug("cutoffresolve"));
        var orderNumber = $"LATE-{Guid.NewGuid().ToString("N")[..8]}";

        var paymentId = await SendPaymentAsync(client, owner, orderNumber);

        var before = await WebhookTestClient.WaitForReconciliationAsync(client, owner, paymentId);
        Assert.Equal("PendingCutoff", Assert.Single(before).GetProperty("outcome").GetString());

        var orderId = await client.CreateOrderAsync(owner, 100m, orderNumber);

        // Drive the deferred decision directly: the worker is time-based, so the
        // test makes the record due rather than waiting for the timer.
        await ResolveDueRecordAsync(owner.TenantId, paymentId);

        var payment = await WebhookTestClient.GetPaymentAsync(client, owner, paymentId);
        Assert.Equal("Matched", payment.GetProperty("status").GetString());
        Assert.Equal(orderId, payment.GetProperty("orderId").GetGuid());

        var order = await WebhookTestClient.GetOrderAsync(client, owner, orderId);
        Assert.Equal("Paid", order.GetProperty("status").GetString());
        Assert.Equal(100m, order.GetProperty("paidAmount").GetDecimal());

        var records = await WebhookTestClient.GetReconciliationAsync(client, owner, paymentId);
        Assert.Equal("Matched", Assert.Single(records).GetProperty("outcome").GetString());
    }

    [Fact]
    public async Task Pending_cutoff_record_carries_a_recheck_time_and_zero_attempts()
    {
        var client = factory.CreateClient();
        var owner = await client.RegisterTenantAsync(NewSlug("cutoffshape"));
        var paymentId = await SendPaymentAsync(client, owner, $"SHAPE-{Guid.NewGuid():N}");

        await WebhookTestClient.WaitForReconciliationAsync(client, owner, paymentId);

        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        scope.ServiceProvider.GetRequiredService<ITenantContext>()
            .Set(new TenantContextSnapshot(owner.TenantId, owner.TenantSlug, owner.UserId, "Owner", false));

        var record = await dbContext.Set<ReconciliationRecord>()
            .FirstAsync(candidate => candidate.PaymentId == paymentId);

        Assert.Equal(ReconciliationOutcome.PendingCutoff, record.Outcome);
        Assert.Equal(0, record.CutoffAttempts);
        Assert.NotNull(record.RecheckAfter);
        Assert.True(record.RecheckAfter > DateTimeOffset.UtcNow);
    }

    [Fact]
    public void Cutoff_window_default_is_configured()
    {
        using var scope = factory.Services.CreateScope();
        var options = scope.ServiceProvider
            .GetRequiredService<IOptions<ReconciliationCutoffOptions>>()
            .Value;

        Assert.True(options.Enabled);
        Assert.True(options.WindowMinutes > 0);
        Assert.True(options.MaxAttempts > 0);
    }

    private async Task ResolveDueRecordAsync(Guid tenantId, Guid paymentId)
    {
        using var scope = factory.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<ITenantContext>()
            .Set(new TenantContextSnapshot(tenantId, string.Empty, null, null, false));

        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        var record = await dbContext.Set<ReconciliationRecord>()
            .FirstAsync(candidate => candidate.PaymentId == paymentId);

        record.DeferAgain(DateTimeOffset.UtcNow.AddMinutes(-1), "made due for the test");
        await unitOfWork.SaveChangesAsync();

        using var processorScope = factory.Services.CreateScope();
        var processor = processorScope.ServiceProvider
            .GetRequiredService<IReconciliationCutoffProcessor>();
        await processor.ProcessDueAsync();
    }

    private static async Task<Guid> SendPaymentAsync(
        HttpClient client,
        TestSession owner,
        string reference)
    {
        var eventId = WebhookTestClient.NewEventId();
        var payload = WebhookTestClient.PaymentPayload(
            eventId,
            WebhookTestClient.NewProviderPaymentId(),
            100m,
            reference: reference);

        var ack = await WebhookTestClient.SendSignedAsync(client, owner.TenantSlug, payload);
        Assert.Equal(HttpStatusCode.Accepted, ack.StatusCode);

        var webhook = await WebhookTestClient.WaitForEventAsync(
            client,
            owner,
            eventId,
            item => item.GetProperty("status").GetString() == "Processed");

        return webhook.GetProperty("paymentId").GetGuid();
    }

    private static string NewSlug(string prefix) => $"{prefix}-{Guid.NewGuid():N}"[..28].ToLowerInvariant();
}
