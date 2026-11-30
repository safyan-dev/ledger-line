using Microsoft.EntityFrameworkCore;
using PaymentReconciliation.Modules.Reconciliation.Application;
using PaymentReconciliation.Modules.Reconciliation.Domain;
using PaymentReconciliation.Persistence.Abstractions;

namespace PaymentReconciliation.Modules.Reconciliation.Infrastructure;

public sealed class ReconciliationRepository(IAppDbContext dbContext) : IReconciliationRepository
{
    public void Add(ReconciliationRecord record)
        => dbContext.Set<ReconciliationRecord>().Add(record);

    public async Task<IReadOnlyList<ReconciliationRecord>> GetDueForRecheckAsync(
        DateTimeOffset now,
        int batchSize,
        CancellationToken cancellationToken)
        // The recheck sweep is cross-tenant by design, so it must bypass the
        // tenant query filter; each record is re-scoped to its own tenant before
        // any write happens.
        => await dbContext.Set<ReconciliationRecord>()
            .IgnoreQueryFilters()
            .Where(record => record.Outcome == ReconciliationOutcome.PendingCutoff)
            .Where(record => record.RecheckAfter != null && record.RecheckAfter <= now)
            .OrderBy(record => record.RecheckAfter)
            .Take(batchSize)
            .ToListAsync(cancellationToken);
}
