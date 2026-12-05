using PaymentReconciliation.SharedKernel.Abstractions;
using PaymentReconciliation.SharedKernel.Domain;

namespace PaymentReconciliation.Modules.Reconciliation.Contracts.Events;

public sealed record ReconciliationCompleted(
    Guid ReconciliationRecordId,
    Guid PaymentId,
    Guid? OrderId,
    string Outcome,
    string Strategy,
    decimal ActualAmount,
    decimal? ExpectedAmount,
    decimal Difference,
    string Currency,
    AuditActor Actor) : DomainEvent;

public sealed record ReconciliationSlaBreached(
    Guid TenantId,
    Guid PaymentId,
    string Outcome,
    double AgeHours,
    double SlaHours) : DomainEvent;

public sealed record ReconciliationSettingsUpdated(
    Guid TenantId,
    bool AutoMatchEnabled,
    IReadOnlyList<string> EnabledStrategies,
    int AmountDateWindowDays,
    AuditActor Actor) : DomainEvent;
