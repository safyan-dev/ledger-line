using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PaymentReconciliation.Modules.Auditing.Domain;
using PaymentReconciliation.Modules.Orders.Application;
using PaymentReconciliation.Modules.Orders.Contracts;
using PaymentReconciliation.Modules.Orders.Domain;
using PaymentReconciliation.Modules.Orders.Infrastructure;
using PaymentReconciliation.Modules.Payments.Domain;
using PaymentReconciliation.Persistence;
using PaymentReconciliation.Persistence.Abstractions;
using PaymentReconciliation.SharedKernel.Abstractions;
using PaymentReconciliation.SharedKernel.Domain;
using PaymentReconciliation.Tests.Integration.Infrastructure;
using Xunit;

namespace PaymentReconciliation.Tests.Integration;

[Collection(LedgerlineCollection.Name)]
public sealed class AllocationLedgerTests(LedgerlineAppFactory factory)
{
    [Fact]
    public async Task Double_allocation_of_same_payment_is_rejected_by_unique_posting_index()
    {
        var session = await SeedOrderWithPaymentAsync(NewSlug("ledger"));

        using (var scope = factory.Services.CreateScope())
        {
            await SetTenantAsync(scope, session.TenantId);
            var facade = scope.ServiceProvider.GetRequiredService<IOrdersFacade>();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            var result = await facade.AllocatePaymentAsync(
                session.OrderId, 100m, "USD", session.PaymentId, AuditActor.System);
            Assert.True(result.IsSuccess);
            await unitOfWork.SaveChangesAsync();
        }

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            await SetTenantAsync(scope, session.TenantId);
            var facade = scope.ServiceProvider.GetRequiredService<IOrdersFacade>();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            await facade.AllocatePaymentAsync(
                session.OrderId, 100m, "USD", session.PaymentId, AuditActor.System);

            await Assert.ThrowsAnyAsync<DbUpdateException>(() => unitOfWork.SaveChangesAsync());
        }

        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var postings = await dbContext.Set<OrderAllocationPosting>()
                .IgnoreQueryFilters()
                .Where(posting => posting.OrderId == session.OrderId)
                .ToListAsync();
            var order = await dbContext.Set<Order>().IgnoreQueryFilters()
                .SingleAsync(order => order.Id == session.OrderId);

            Assert.Single(postings);
            Assert.Equal(OrderAllocationDirection.Allocated, postings[0].Direction);
            Assert.Equal(100m, order.PaidAmount);
        }
    }

    [Fact]
    public async Task Refund_posts_reversal_and_control_total_holds()
    {
        var session = await SeedOrderWithPaymentAsync(NewSlug("ledger"));

        using (var scope = factory.Services.CreateScope())
        {
            await SetTenantAsync(scope, session.TenantId);
            var facade = scope.ServiceProvider.GetRequiredService<IOrdersFacade>();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            var allocated = await facade.AllocatePaymentAsync(
                session.OrderId, 100m, "USD", session.PaymentId, AuditActor.System);
            Assert.True(allocated.IsSuccess);
            await unitOfWork.SaveChangesAsync();
            var reversed = await facade.ReversePaymentAllocationAsync(
                session.OrderId, session.PaymentId, 30m, "USD", AuditActor.System);
            Assert.True(reversed.IsSuccess);
            await unitOfWork.SaveChangesAsync();
        }

        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var postings = (await dbContext.Set<OrderAllocationPosting>()
                .IgnoreQueryFilters()
                .Where(posting => posting.OrderId == session.OrderId)
                .ToListAsync())
                .OrderBy(PostingOrder)
                .ToList();
            var order = await dbContext.Set<Order>().IgnoreQueryFilters()
                .SingleAsync(order => order.Id == session.OrderId);

            Assert.Equal(2, postings.Count);
            Assert.Equal(OrderAllocationDirection.Allocated, postings[0].Direction);
            Assert.Equal(OrderAllocationDirection.Reversed, postings[1].Direction);
            Assert.Equal(70m, order.PaidAmount);
        }
    }

    [Fact]
    public async Task Repair_worker_recomputes_drifted_balance_and_writes_audit()
    {
        var session = await SeedOrderWithPaymentAsync(NewSlug("ledger"));

        using (var scope = factory.Services.CreateScope())
        {
            await SetTenantAsync(scope, session.TenantId);
            var facade = scope.ServiceProvider.GetRequiredService<IOrdersFacade>();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            var allocated = await facade.AllocatePaymentAsync(
                session.OrderId, 100m, "USD", session.PaymentId, AuditActor.System);
            Assert.True(allocated.IsSuccess);
            await unitOfWork.SaveChangesAsync();
        }

        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await dbContext.Set<Order>()
                .IgnoreQueryFilters()
                .Where(order => order.Id == session.OrderId)
                .ExecuteUpdateAsync(setters => setters.SetProperty(order => order.PaidAmount, 500m));
        }

        using (var scope = factory.Services.CreateScope())
        {
            var repair = scope.ServiceProvider.GetRequiredService<OrderAllocationRepair>();
            var repaired = await repair.RunAsync();
            Assert.Equal(1, repaired);
        }

        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var order = await dbContext.Set<Order>().IgnoreQueryFilters()
                .SingleAsync(order => order.Id == session.OrderId);
            Assert.Equal(100m, order.PaidAmount);

            var audit = await dbContext.Set<AuditLog>()
                .IgnoreQueryFilters()
                .Where(log => log.EntityId == session.OrderId
                              && log.Action == "order.allocations_repaired")
                .ToListAsync();
            Assert.Single(audit);
        }
    }

    private static int PostingOrder(OrderAllocationPosting posting)
        => posting.Direction == OrderAllocationDirection.Allocated ? 0 : 1;

    private async Task<(Guid TenantId, Guid OrderId, Guid PaymentId)> SeedOrderWithPaymentAsync(string slug)
    {
        var client = factory.CreateClient();
        var session = await client.RegisterTenantAsync(slug);

        using var scope = factory.Services.CreateScope();
        await SetTenantAsync(scope, session.TenantId);
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        var order = Order.Create(
            $"ORD-{slug}",
            "Ledger customer",
            null,
            null,
            new Money(100m, "USD"),
            AuditActor.System,
            tenantId: session.TenantId);
        var payment = Payment.Create(
            "mock",
            $"pay_{slug}",
            new Money(100m, "USD"),
            "Ledger customer",
            null,
            null,
            DateTimeOffset.UtcNow,
            AuditActor.System,
            tenantId: session.TenantId);
        dbContext.Set<Order>().Add(order);
        dbContext.Set<Payment>().Add(payment);
        await unitOfWork.SaveChangesAsync();

        return (session.TenantId, order.Id, payment.Id);
    }

    private static async Task SetTenantAsync(IServiceScope scope, Guid tenantId)
        => scope.ServiceProvider.GetRequiredService<ITenantContext>()
            .Set(new TenantContextSnapshot(tenantId, string.Empty, null, null, false));

    private static string NewSlug(string prefix)
        => $"{prefix}-{Guid.NewGuid().ToString("N")[..10]}";
}
