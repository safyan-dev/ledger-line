using PaymentReconciliation.SharedKernel.Abstractions;
using PaymentReconciliation.SharedKernel.Domain;

namespace PaymentReconciliation.Modules.Reconciliation.Domain;

public sealed class ReconciliationSettings : AggregateRoot, ITenantOwned
{
    private ReconciliationSettings()
    {
    }

    public ReconciliationSettings(
        Guid tenantId,
        bool autoMatchEnabled,
        IReadOnlyList<MatchStrategy> enabledStrategies,
        int amountDateWindowDays)
        : base(tenantId)
    {
        TenantId = tenantId;
        AutoMatchEnabled = autoMatchEnabled;
        EnabledStrategies = [.. enabledStrategies];
        AmountDateWindowDays = amountDateWindowDays;
    }

    public Guid TenantId { get; private set; }

    public bool AutoMatchEnabled { get; private set; }

    public IReadOnlyList<MatchStrategy> EnabledStrategies { get; private set; } = [];

    public int AmountDateWindowDays { get; private set; }

    public static readonly IReadOnlyList<MatchStrategy> DefaultStrategies =
    [
        MatchStrategy.OrderId,
        MatchStrategy.ExactReference,
        MatchStrategy.CustomerAndAmount,
        MatchStrategy.AmountAndDate
    ];

    public const int DefaultAmountDateWindowDays = 3;

    public static ReconciliationSettings Defaults(Guid tenantId)
        => new(tenantId, true, DefaultStrategies, DefaultAmountDateWindowDays);

    public void Update(bool autoMatchEnabled, IReadOnlyList<MatchStrategy> enabledStrategies, int amountDateWindowDays, AuditActor actor)
    {
        if (autoMatchEnabled && enabledStrategies.Count == 0)
        {
            throw new DomainException("Auto match requires at least one enabled strategy.");
        }

        AutoMatchEnabled = autoMatchEnabled;
        EnabledStrategies = [.. enabledStrategies];
        AmountDateWindowDays = amountDateWindowDays;
        Raise(new Contracts.Events.ReconciliationSettingsUpdated(
            TenantId,
            AutoMatchEnabled,
            [.. enabledStrategies.Select(strategy => strategy.ToString())],
            amountDateWindowDays,
            actor));
    }
}
