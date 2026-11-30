using PaymentReconciliation.Modules.Payments.Contracts.Events;
using PaymentReconciliation.Modules.Reconciliation.Domain;
using PaymentReconciliation.Persistence.Abstractions;
using PaymentReconciliation.SharedKernel.Abstractions;
using PaymentReconciliation.SharedKernel.Events;
using PaymentReconciliation.SharedKernel.Results;

namespace PaymentReconciliation.Modules.Reconciliation.Application;

// Queues reconciliation instead of performing it. This runs inside the payment
// transaction, so it must stay a single INSERT: any matching work here would
// lengthen the write and, worse, let a matching failure roll back a valid
// payment. The durable request is committed with the payment, so it cannot be
// lost either.
public sealed class EnqueueReconciliationHandler(
    IAppDbContext dbContext,
    ITenantContext tenantContext) : IDomainEventHandler<PaymentRecorded>
{
    public Task<Result> HandleAsync(PaymentRecorded domainEvent, CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.TenantId;
        if (tenantId is not { } id || id == Guid.Empty)
        {
            return Task.FromResult(Result.Success());
        }

        dbContext.Set<ReconcileRequest>()
            .Add(ReconcileRequest.Create(id, domainEvent.PaymentId, DateTimeOffset.UtcNow));

        return Task.FromResult(Result.Success());
    }
}
