using PaymentReconciliation.SharedKernel.Abstractions;
using PaymentReconciliation.SharedKernel.Domain;

namespace PaymentReconciliation.Modules.Reconciliation.Domain;

public sealed class ReconciliationSlaEscalation : AggregateRoot, ITenantOwned
{
    private ReconciliationSlaEscalation()
    {
    }

    private ReconciliationSlaEscalation(
        Guid id,
        Guid tenantId,
        Guid paymentId,
        string outcome,
        double ageHours,
        double slaHours,
        DateOnly escalationDate,
        DateTimeOffset escalatedAt)
        : base(id)
    {
        TenantId = tenantId;
        PaymentId = paymentId;
        Outcome = outcome;
        AgeHours = ageHours;
        SlaHours = slaHours;
        EscalationDate = escalationDate;
        EscalatedAt = escalatedAt;
    }

    public Guid TenantId { get; private set; }

    public Guid PaymentId { get; private set; }

    public string Outcome { get; private set; } = string.Empty;

    public double AgeHours { get; private set; }

    public double SlaHours { get; private set; }

    public DateOnly EscalationDate { get; private set; }

    public DateTimeOffset EscalatedAt { get; private set; }

    public static ReconciliationSlaEscalation Create(
        Guid tenantId,
        Guid paymentId,
        string outcome,
        double ageHours,
        double slaHours,
        DateTimeOffset escalatedAt)
    {
        if (paymentId == Guid.Empty)
        {
            throw new DomainException("An SLA escalation requires a payment.");
        }

        var escalation = new ReconciliationSlaEscalation(
            Guid.NewGuid(),
            tenantId,
            paymentId,
            outcome,
            Math.Max(0, ageHours),
            Math.Max(0, slaHours),
            DateOnly.FromDateTime(escalatedAt.UtcDateTime),
            escalatedAt);

        escalation.Raise(new Contracts.Events.ReconciliationSlaBreached(
            tenantId,
            paymentId,
            outcome,
            escalation.AgeHours,
            escalation.SlaHours));

        return escalation;
    }
}
