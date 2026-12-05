using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PaymentReconciliation.SharedKernel.Abstractions;
using PaymentReconciliation.SharedKernel.Cqrs;

namespace PaymentReconciliation.Modules.Reconciliation.Application;

public interface IReconciliationWorkerProcessor
{
    Task<int> ProcessDueAsync(CancellationToken cancellationToken = default);
}

public sealed class ReconciliationWorkerProcessor(
    IServiceScopeFactory scopeFactory,
    IOptions<ReconciliationCutoffOptions> options,
    ILogger<ReconciliationWorkerProcessor> logger) : IReconciliationWorkerProcessor
{
    public async Task<int> ProcessDueAsync(CancellationToken cancellationToken = default)
    {
        List<ReconcileRequestItem> due;
        var now = DateTimeOffset.UtcNow;

        using (var claimScope = scopeFactory.CreateScope())
        {
            var queue = claimScope.ServiceProvider.GetRequiredService<IReconcileRequestQueue>();

            var recovered = await queue.RequeueExpiredAsync(
                Math.Max(1, options.Value.MaxAttempts),
                now,
                cancellationToken);
            if (recovered > 0)
            {
                logger.LogWarning(
                    "Recovered {Count} interrupted reconciliation request(s) whose lease expired.",
                    recovered);
            }

            due = (await queue.ClaimDueAsync(
                Math.Max(1, options.Value.BatchSize),
                now,
                cancellationToken)).ToList();
        }

        foreach (var item in due)
        {
            await ProcessOneAsync(item, cancellationToken);
        }

        if (due.Count > 0)
        {
            logger.LogInformation("Processed {Count} reconciliation request(s).", due.Count);
        }

        return due.Count;
    }

    private async Task ProcessOneAsync(ReconcileRequestItem item, CancellationToken cancellationToken)
    {
        try
        {
            using var scope = scopeFactory.CreateScope();
            scope.ServiceProvider.GetRequiredService<ITenantContext>()
                .Set(new TenantContextSnapshot(item.TenantId, string.Empty, null, null, false));

            var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();
            var queue = scope.ServiceProvider.GetRequiredService<IReconcileRequestQueue>();

            var result = await dispatcher.SendAsync(
                new ReconcilePaymentCommand(item.PaymentId, item.Id),
                cancellationToken);

            if (result.IsSuccess)
            {
                await queue.CompleteAsync(item.Id, cancellationToken);
                return;
            }

            var reason = result.Error!.Message;
            if (item.AttemptCount + 1 >= Math.Max(1, options.Value.MaxAttempts))
            {
                await queue.FailAsync(item.Id, reason, cancellationToken);
                logger.LogError(
                    "Reconciliation request {RequestId} failed permanently: {Reason}.",
                    item.Id,
                    reason);
                return;
            }

            var exponent = Math.Min(10, Math.Max(0, item.AttemptCount));
            var delaySeconds = Math.Min(3600, Math.Pow(2, exponent) * 5);
            await queue.ScheduleRetryAsync(
                item.Id,
                reason,
                DateTimeOffset.UtcNow.AddSeconds(delaySeconds),
                cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Planned shutdown.
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Reconciliation request {RequestId} threw.", item.Id);
        }
    }
}
