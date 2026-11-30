using PaymentReconciliation.Modules.Reconciliation.Contracts.Events;
using PaymentReconciliation.SharedKernel.Abstractions;
using PaymentReconciliation.SharedKernel.Domain;

namespace PaymentReconciliation.Modules.Reconciliation.Domain;

public enum ReconciliationOutcome
{
    Matched,
    PartiallyMatched,
    AmountMismatch,
    Overpaid,
    Unmatched,
    Ambiguous,
    ManuallyMatched,
    PendingCutoff
}

public enum MatchStrategy
{
    ExactReference,
    CustomerAndAmount,
    AmountAndDate,
    OrderId,
    Manual,
    None
}

public sealed class ReconciliationRecord : AggregateRoot, ITenantOwned
{
    private ReconciliationRecord()
    {
    }

    private ReconciliationRecord(
        Guid id,
        Guid paymentId,
        Guid? orderId,
        ReconciliationOutcome outcome,
        MatchStrategy strategy,
        decimal? expectedAmount,
        decimal actualAmount,
        string currency,
        decimal difference,
        string? reason,
        string? notes,
        string matchedBy,
        DateTimeOffset createdAt)
        : base(id)
    {
        PaymentId = paymentId;
        OrderId = orderId;
        Outcome = outcome;
        Strategy = strategy;
        ExpectedAmount = expectedAmount;
        ActualAmount = actualAmount;
        Currency = currency;
        Difference = difference;
        Reason = reason;
        Notes = notes;
        MatchedBy = matchedBy;
        CreatedAt = createdAt;
    }

    public Guid PaymentId { get; private set; }

    public Guid TenantId { get; private set; }

    public Guid? OrderId { get; private set; }

    public ReconciliationOutcome Outcome { get; private set; }

    public MatchStrategy Strategy { get; private set; }

    public decimal? ExpectedAmount { get; private set; }

    public decimal ActualAmount { get; private set; }

    public decimal Difference { get; private set; }

    public string Currency { get; private set; } = "USD";

    public string? Reason { get; private set; }

    public string? Notes { get; private set; }

    public string MatchedBy { get; private set; } = "system";

    public DateTimeOffset CreatedAt { get; private set; }

    public int CutoffAttempts { get; private set; }

    public DateTimeOffset? RecheckAfter { get; private set; }

    // The reconcile_request that produced this record. Makes a retried request
    // idempotent: the unique index on (tenant, payment, request) rejects a
    // duplicate rather than appending a second record.
    public Guid? RequestId { get; private set; }

    public void AttachRequest(Guid requestId) => RequestId = requestId;

    public static ReconciliationRecord Create(
        Guid paymentId,
        Guid? orderId,
        ReconciliationOutcome outcome,
        MatchStrategy strategy,
        decimal? expectedAmount,
        decimal actualAmount,
        string currency,
        string? reason,
        string? notes,
        AuditActor actor,
        DateTimeOffset? createdAt = null,
        Guid? tenantId = null)
    {
        if (paymentId == Guid.Empty)
        {
            throw new DomainException("A reconciliation record requires a payment.");
        }

        if (actualAmount <= 0)
        {
            throw new DomainException("Reconciled payment amount must be greater than zero.");
        }

        var difference = expectedAmount is null
            ? 0m
            : decimal.Round(actualAmount - expectedAmount.Value, 2, MidpointRounding.AwayFromZero);

        var record = new ReconciliationRecord(
            Guid.NewGuid(),
            paymentId,
            orderId,
            outcome,
            strategy,
            expectedAmount,
            actualAmount,
            currency,
            difference,
            reason,
            notes,
            actor.Name,
            createdAt ?? DateTimeOffset.UtcNow)
        {
            TenantId = tenantId ?? Guid.Empty
        };

        record.Raise(new ReconciliationCompleted(
            record.Id,
            paymentId,
            orderId,
            outcome.ToString(),
            strategy.ToString(),
            actualAmount,
            expectedAmount,
            difference,
            currency,
            actor));

        return record;
    }

    public bool IsAwaitingCutoff => Outcome == ReconciliationOutcome.PendingCutoff;

    public static ReconciliationRecord CreatePendingCutoff(
        Guid paymentId,
        decimal actualAmount,
        string currency,
        string reason,
        DateTimeOffset recheckAfter,
        AuditActor actor,
        DateTimeOffset? createdAt = null,
        Guid? tenantId = null)
    {
        var record = Create(
            paymentId,
            orderId: null,
            ReconciliationOutcome.PendingCutoff,
            MatchStrategy.None,
            expectedAmount: null,
            actualAmount,
            currency,
            reason,
            notes: null,
            actor,
            createdAt,
            tenantId);

        record.RecheckAfter = recheckAfter;
        return record;
    }

    public void ResolveAfterCutoff(
        ReconciliationOutcome outcome,
        MatchStrategy strategy,
        Guid? orderId,
        decimal? expectedAmount,
        string? reason,
        AuditActor actor)
    {
        if (!IsAwaitingCutoff)
        {
            throw new DomainException("Only a record awaiting cut-off can be resolved.");
        }

        if (outcome == ReconciliationOutcome.PendingCutoff)
        {
            throw new DomainException("A cut-off resolution requires a settled outcome.");
        }

        Outcome = outcome;
        Strategy = strategy;
        OrderId = orderId;
        ExpectedAmount = expectedAmount;
        Difference = expectedAmount is null
            ? 0m
            : decimal.Round(ActualAmount - expectedAmount.Value, 2, MidpointRounding.AwayFromZero);
        Reason = reason;
        MatchedBy = actor.Name;
        RecheckAfter = null;

        Raise(new ReconciliationCompleted(
            Id,
            PaymentId,
            orderId,
            outcome.ToString(),
            strategy.ToString(),
            ActualAmount,
            expectedAmount,
            Difference,
            Currency,
            actor));
    }

    public void DeferAgain(DateTimeOffset recheckAfter, string reason)
    {
        if (!IsAwaitingCutoff)
        {
            throw new DomainException("Only a record awaiting cut-off can be deferred again.");
        }

        CutoffAttempts += 1;
        RecheckAfter = recheckAfter;
        Reason = reason;
    }

    public void ExpireCutoff(string reason, AuditActor actor)
    {
        if (!IsAwaitingCutoff)
        {
            throw new DomainException("Only a record awaiting cut-off can expire.");
        }

        Outcome = ReconciliationOutcome.Unmatched;
        Reason = reason;
        MatchedBy = actor.Name;
        RecheckAfter = null;

        Raise(new ReconciliationCompleted(
            Id,
            PaymentId,
            OrderId,
            ReconciliationOutcome.Unmatched.ToString(),
            Strategy.ToString(),
            ActualAmount,
            ExpectedAmount,
            Difference,
            Currency,
            actor));
    }
}
