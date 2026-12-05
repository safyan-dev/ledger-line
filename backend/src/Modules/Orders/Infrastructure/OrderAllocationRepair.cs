using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PaymentReconciliation.Modules.Orders.Domain;
using PaymentReconciliation.Persistence.Abstractions;
using PaymentReconciliation.SharedKernel.Abstractions;

namespace PaymentReconciliation.Modules.Orders.Infrastructure;

// PaidAmount trades a linearizable SUM over postings for an O(1) balance update,
// so it can drift if a write is undone or patched by hand. This sweep compares each
// order balance with the sum of its postings and repairs it, raising an audit
// event so drift is visible rather than silent.
public sealed class OrderAllocationRepair(
    IServiceScopeFactory scopeFactory,
    IOptions<OrderAllocationRepairOptions> options,
    ILogger<OrderAllocationRepair> logger)
{
    public async Task<int> RunAsync(CancellationToken cancellationToken = default)
    {
        List<DriftedOrder> drifted;

        using (var lookupScope = scopeFactory.CreateScope())
        {
            var dbContext = lookupScope.ServiceProvider.GetRequiredService<IAppDbContext>();
            var batchSize = Math.Max(1, options.Value.BatchSize);

            drifted = await dbContext.Set<Order>()
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Select(order => new
                {
                    order.Id,
                    order.TenantId,
                    order.OrderNumber,
                    order.PaidAmount,
                    PostedTotal = dbContext.Set<OrderAllocationPosting>()
                        .Where(allocation => allocation.TenantId == order.TenantId
                                             && allocation.OrderId == order.Id)
                        .Sum(allocation => allocation.Direction == OrderAllocationDirection.Allocated
                            ? allocation.Amount
                            : -allocation.Amount)
                })
                .Where(row => row.PostedTotal != row.PaidAmount)
                .OrderBy(row => row.Id)
                .Take(batchSize)
                .Select(row => new DriftedOrder(
                    row.Id, row.TenantId, row.OrderNumber, row.PaidAmount, row.PostedTotal))
                .ToListAsync(cancellationToken);
        }

        var repaired = 0;
        foreach (var order in drifted)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                if (await RepairOneAsync(order, cancellationToken))
                {
                    repaired += 1;
                }
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                logger.LogError(
                    exception,
                    "Allocation repair failed for order {OrderId}.",
                    order.Id);
            }
        }

        return repaired;
    }

    private async Task<bool> RepairOneAsync(DriftedOrder drifted, CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        scope.ServiceProvider.GetRequiredService<ITenantContext>()
            .Set(new TenantContextSnapshot(drifted.TenantId, string.Empty, null, null, false));

        var dbContext = scope.ServiceProvider.GetRequiredService<IAppDbContext>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        await dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT 1 FROM orders.orders WHERE id = {drifted.Id} FOR UPDATE",
            cancellationToken);

        var order = await dbContext.Set<Order>()
            .FirstOrDefaultAsync(candidate => candidate.Id == drifted.Id, cancellationToken);
        if (order is null)
        {
            return false;
        }

        var postedTotal = await dbContext.Set<OrderAllocationPosting>()
            .Where(allocation => allocation.OrderId == drifted.Id)
            .SumAsync(allocation => allocation.Direction == OrderAllocationDirection.Allocated
                ? allocation.Amount
                : -allocation.Amount,
                cancellationToken);

        order.ApplyPostedTotal(postedTotal, AuditActor.System);
        await unitOfWork.DispatchDomainEventsAsync(cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogWarning(
            "Repaired paid amount for order {OrderNumber}: {PaidAmount} -> {PostedTotal}.",
            order.OrderNumber,
            drifted.PaidAmount,
            postedTotal);
        return true;
    }

    private sealed record DriftedOrder(
        Guid Id,
        Guid TenantId,
        string OrderNumber,
        decimal PaidAmount,
        decimal PostedTotal);
}

public sealed class OrderAllocationRepairOptions
{
    public int BatchSize { get; set; } = 100;
}

public sealed class OrderAllocationRepairWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<OrderAllocationRepairWorker> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromHours(24);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);

        try
        {
            do
            {
                await RepairAsync(stoppingToken);
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Planned shutdown.
        }
    }

    private async Task RepairAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var scope = scopeFactory.CreateScope();
            var repair = scope.ServiceProvider.GetRequiredService<OrderAllocationRepair>();

            var repaired = await repair.RunAsync(cancellationToken);
            if (repaired > 0)
            {
                logger.LogWarning("Repaired {Count} drifted order balance(s).", repaired);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Planned shutdown.
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Order allocation repair failed.");
        }
    }
}
