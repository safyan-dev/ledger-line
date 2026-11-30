using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PaymentReconciliation.Modules.Reconciliation.Application;

namespace PaymentReconciliation.Modules.Reconciliation.Infrastructure;

public sealed class ReconciliationRecheckWorker(
    IServiceScopeFactory scopeFactory,
    IOptions<ReconciliationCutoffOptions> options,
    ILogger<ReconciliationRecheckWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!options.Value.Enabled)
        {
            logger.LogInformation("Reconciliation cut-off recheck is disabled.");
            return;
        }

        using var timer = new PeriodicTimer(
            TimeSpan.FromMinutes(Math.Max(1, options.Value.RecheckIntervalMinutes)));

        try
        {
            do
            {
                await RunOnceAsync(stoppingToken);
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Planned shutdown.
        }
    }

    private async Task RunOnceAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var scope = scopeFactory.CreateScope();
            var processor = scope.ServiceProvider
                .GetRequiredService<IReconciliationCutoffProcessor>();

            await processor.ProcessDueAsync(cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Planned shutdown.
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Reconciliation cut-off recheck failed.");
        }
    }
}
