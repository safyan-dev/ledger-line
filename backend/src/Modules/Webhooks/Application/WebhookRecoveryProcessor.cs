using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PaymentReconciliation.Modules.Webhooks.Domain;
using PaymentReconciliation.Persistence.Abstractions;
using PaymentReconciliation.SharedKernel.Abstractions;

namespace PaymentReconciliation.Modules.Webhooks.Application;

public interface IWebhookRecoveryProcessor
{
    Task RecoverStuckEventsAsync(CancellationToken cancellationToken);
}

public sealed class WebhookRecoveryProcessor(
    IServiceScopeFactory scopeFactory,
    IOptions<WebhookIngestionOptions> options,
    ILogger<WebhookRecoveryProcessor> logger) : IWebhookRecoveryProcessor
{
    public async Task RecoverStuckEventsAsync(CancellationToken cancellationToken)
    {
        try
        {
            List<(Guid Id, Guid TenantId)> stuck;

            using (var lookupScope = scopeFactory.CreateScope())
            {
                var dbContext = lookupScope.ServiceProvider.GetRequiredService<IAppDbContext>();
                var cutoff = DateTimeOffset.UtcNow.AddMinutes(-Math.Max(1, options.Value.StuckMinutes));
                var leaseCutoff = DateTimeOffset.UtcNow.AddMinutes(-Math.Max(1, options.Value.LeaseMinutes));
                var rows = await dbContext.Set<WebhookEvent>()
                    .IgnoreQueryFilters()
                    .AsNoTracking()
                    .Where(webhookEvent =>
                        (webhookEvent.Status == WebhookStatus.Received
                         && webhookEvent.ReceivedAt < cutoff)
                        || (webhookEvent.Status == WebhookStatus.Processing
                            && (webhookEvent.ClaimedAt == null || webhookEvent.ClaimedAt < leaseCutoff)))
                    .Select(webhookEvent => new { webhookEvent.Id, webhookEvent.TenantId })
                    .ToListAsync(cancellationToken);

                stuck = rows
                    .Select(item => (item.Id, item.TenantId))
                    .ToList();
            }

            // Process concurrently, each item in its own scope. The per-row scope
            // is required: the tenant context is scoped, and MarkFailed raises a
            // domain event that writes an audit record, so this cannot collapse
            // into a set-based UPDATE without losing that trail.
            await Parallel.ForEachAsync(
                stuck,
                new ParallelOptions
                {
                    MaxDegreeOfParallelism = Math.Max(1, options.Value.OutboxConcurrency),
                    CancellationToken = cancellationToken
                },
                async (entry, token) =>
                {
                    var (id, tenantId) = entry;

                    using var scope = scopeFactory.CreateScope();
                    scope.ServiceProvider.GetRequiredService<ITenantContext>()
                        .Set(new TenantContextSnapshot(tenantId, string.Empty, null, null, false));
                    var dbContext = scope.ServiceProvider.GetRequiredService<IAppDbContext>();
                    var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                    var webhookEvent = await dbContext.Set<WebhookEvent>()
                        .FirstOrDefaultAsync(candidate => candidate.Id == id, token);

                    if (webhookEvent is null)
                    {
                        return;
                    }

                    if (webhookEvent.AttemptCount >= Math.Max(1, options.Value.MaxAttempts))
                    {
                        webhookEvent.MarkFailed("processing_interrupted");
                        await unitOfWork.DispatchDomainEventsAsync(token);
                    }
                    else
                    {
                        webhookEvent.ScheduleRetry(
                            "processing_interrupted",
                            DateTimeOffset.UtcNow.AddSeconds(Math.Max(1, options.Value.RetryBaseSeconds)));
                    }

                    await unitOfWork.SaveChangesAsync(token);
                });

            if (stuck.Count > 0)
            {
                logger.LogWarning("Recovered {Count} interrupted webhook event(s).", stuck.Count);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Planned shutdown.
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Webhook recovery sweep failed.");
        }
    }
}
