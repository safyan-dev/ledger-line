using PaymentReconciliation.Modules.Reconciliation.Domain;

namespace PaymentReconciliation.Modules.Reconciliation.Application;

public interface IReconciliationRepository
{
    void Add(ReconciliationRecord record);

    Task<IReadOnlyList<ReconciliationRecord>> GetDueForRecheckAsync(
        DateTimeOffset now,
        int batchSize,
        CancellationToken cancellationToken);
}
