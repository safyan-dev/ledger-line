using PaymentReconciliation.SharedKernel.Domain;

namespace PaymentReconciliation.Modules.Tenancy.Domain;

// A monthly usage tally used for plan-limit enforcement. It exists so the limit
// check is a single atomic UPDATE instead of a per-tenant advisory lock plus a
// COUNT(*) over the month.
public sealed class UsageCounter : AggregateRoot
{
    private UsageCounter()
    {
    }

    public Guid TenantId { get; private set; }

    public string Metric { get; private set; } = string.Empty;

    public string PeriodKey { get; private set; } = string.Empty;

    public DateTimeOffset PeriodStart { get; private set; }

    public int Used { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }
}
