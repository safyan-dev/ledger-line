using Microsoft.EntityFrameworkCore;
using PaymentReconciliation.Modules.Tenancy.Contracts;
using PaymentReconciliation.Modules.Tenancy.Domain;
using PaymentReconciliation.Persistence.Abstractions;
using PaymentReconciliation.SharedKernel.Abstractions;

namespace PaymentReconciliation.Modules.Tenancy.Infrastructure;

public sealed class UsageCounterRepair(
    IAppDbContext dbContext,
    IEnumerable<IUsageCounterSource> counterSources,
    ITenantTimeZone tenantTimeZone,
    IUsageCounterStore usageCounters)
{
    public async Task<int> RunAsync(DateTimeOffset now, CancellationToken cancellationToken = default)
    {
        var sources = counterSources.ToDictionary(source => source.Metric);
        var repaired = 0;

        var tenants = await dbContext.Set<Tenant>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Select(tenant => tenant.Id)
            .ToListAsync(cancellationToken);

        foreach (var tenantId in tenants)
        {
            var periodStart = await tenantTimeZone.MonthStartAsync(now, cancellationToken);
            var periodEnd = periodStart.AddMonths(1);
            var periodKey = periodStart.ToString("yyyy-MM");

            foreach (var (metric, source) in sources)
            {
                var actual = await source.CountAsync(tenantId, periodStart, periodEnd, cancellationToken);

                var recorded = await dbContext.Set<UsageCounter>()
                    .IgnoreQueryFilters()
                    .AsNoTracking()
                    .Where(counter => counter.TenantId == tenantId
                                      && counter.Metric == metric.ToString()
                                      && counter.PeriodKey == periodKey)
                    .Select(counter => (int?)counter.Used)
                    .FirstOrDefaultAsync(cancellationToken);

                if (recorded == actual)
                {
                    continue;
                }

                await usageCounters.SynchronizeAsync(
                    tenantId,
                    metric,
                    periodStart,
                    periodEnd,
                    periodKey,
                    actual,
                    cancellationToken);

                repaired += 1;
            }
        }

        return repaired;
    }
}
