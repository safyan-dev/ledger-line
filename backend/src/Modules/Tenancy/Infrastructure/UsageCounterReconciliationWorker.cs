using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PaymentReconciliation.Modules.Tenancy.Contracts;
using PaymentReconciliation.SharedKernel.Abstractions;

namespace PaymentReconciliation.Modules.Tenancy.Infrastructure;

// The counter trades a linearizable COUNT(*) for an O(1) UPDATE, so it can drift
// if a row is deleted or a write is undone. This sweep compares each counter with
// the authoritative count and repairs it, logging every difference so drift is
// visible rather than silent.
public sealed class UsageCounterReconciliationWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<UsageCounterReconciliationWorker> logger) : BackgroundService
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
            var clock = scope.ServiceProvider.GetRequiredService<IClock>();
            var repair = scope.ServiceProvider.GetRequiredService<UsageCounterRepair>();

            var repaired = await repair.RunAsync(clock.UtcNow, cancellationToken);
            if (repaired > 0)
            {
                logger.LogWarning("Repaired {Count} drifted usage counter(s).", repaired);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Planned shutdown.
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Usage counter repair failed.");
        }
    }
}
