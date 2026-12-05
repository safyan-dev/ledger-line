namespace PaymentReconciliation.Modules.Reconciliation.Domain;

public enum ReconcileRequestStatus
{
    Pending,
    Processing,
    Completed,
    Failed
}

public sealed class ReconcileRequest : SharedKernel.Domain.AggregateRoot, SharedKernel.Abstractions.ITenantOwned
{
    private ReconcileRequest()
    {
    }

    private ReconcileRequest(
        Guid id,
        Guid tenantId,
        Guid paymentId,
        DateTimeOffset requestedAt)
        : base(id)
    {
        TenantId = tenantId;
        PaymentId = paymentId;
        RequestedAt = requestedAt;
        NextAttemptAt = requestedAt;
        Status = ReconcileRequestStatus.Pending;
    }

    public Guid TenantId { get; private set; }

    public Guid PaymentId { get; private set; }

    public ReconcileRequestStatus Status { get; private set; }

    public int AttemptCount { get; private set; }

    public DateTimeOffset RequestedAt { get; private set; }

    public DateTimeOffset NextAttemptAt { get; private set; }

    public string? LastError { get; private set; }

    public DateTimeOffset? ClaimedAt { get; private set; }

    public string? ClaimedBy { get; private set; }

    public static ReconcileRequest Create(Guid tenantId, Guid paymentId, DateTimeOffset requestedAt)
    {
        if (paymentId == Guid.Empty)
        {
            throw new SharedKernel.Domain.DomainException("A reconciliation request requires a payment.");
        }

        return new ReconcileRequest(Guid.NewGuid(), tenantId, paymentId, requestedAt);
    }

    public void ScheduleRetry(string reason, DateTimeOffset nextAttemptAt)
    {
        AttemptCount += 1;
        LastError = reason;
        NextAttemptAt = nextAttemptAt;
        Status = ReconcileRequestStatus.Pending;
        ClaimedAt = null;
        ClaimedBy = null;
    }

    public void Complete()
    {
        Status = ReconcileRequestStatus.Completed;
        LastError = null;
        ClaimedAt = null;
        ClaimedBy = null;
    }

    public void Fail(string reason)
    {
        AttemptCount += 1;
        LastError = reason;
        Status = ReconcileRequestStatus.Failed;
        ClaimedAt = null;
        ClaimedBy = null;
    }
}
