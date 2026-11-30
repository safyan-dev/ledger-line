using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PaymentReconciliation.Modules.Reconciliation.Application;

namespace PaymentReconciliation.Modules.Reconciliation.Infrastructure;

public sealed class ReconciliationWorker(
    IServiceScopeFactory scopeFactory,
    IOptions<ReconciliationCutoffOptions> options,
    ILogger<ReconciliationWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(
            TimeSpan.FromMilliseconds(Math.Max(100, options.Value.PollMilliseconds)));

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
            var processor = scope.ServiceProvider.GetRequiredService<IReconciliationWorkerProcessor>();
            await processor.ProcessDueAsync(cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Planned shutdown.
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Reconciliation worker polling failed.");
        }
    }
}
