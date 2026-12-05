using PaymentReconciliation.SharedKernel.Abstractions;
using PaymentReconciliation.SharedKernel.Domain;

namespace PaymentReconciliation.Modules.Orders.Domain;

public enum OrderAllocationDirection
{
    Allocated,
    Reversed
}

public sealed class OrderAllocationPosting : AggregateRoot, ITenantOwned
{
    private OrderAllocationPosting()
    {
    }

    private OrderAllocationPosting(
        Guid id,
        Guid tenantId,
        Guid orderId,
        Guid paymentId,
        decimal amount,
        string currency,
        OrderAllocationDirection direction,
        string actorName,
        DateTimeOffset createdAt)
        : base(id)
    {
        TenantId = tenantId;
        OrderId = orderId;
        PaymentId = paymentId;
        Amount = amount;
        Currency = currency;
        Direction = direction;
        ActorName = actorName;
        CreatedAt = createdAt;
    }

    public Guid TenantId { get; private set; }

    public Guid OrderId { get; private set; }

    public Guid PaymentId { get; private set; }

    public decimal Amount { get; private set; }

    public string Currency { get; private set; } = "USD";

    public OrderAllocationDirection Direction { get; private set; }

    public string ActorName { get; private set; } = "system";

    public DateTimeOffset CreatedAt { get; private set; }

    public static OrderAllocationPosting Post(
        Guid tenantId,
        Guid orderId,
        Guid paymentId,
        decimal amount,
        string currency,
        OrderAllocationDirection direction,
        AuditActor actor,
        DateTimeOffset? createdAt = null)
    {
        if (amount <= 0)
        {
            throw new DomainException("A posting amount must be greater than zero.");
        }

        return new OrderAllocationPosting(
            Guid.NewGuid(),
            tenantId,
            orderId,
            paymentId,
            decimal.Round(amount, 2, MidpointRounding.AwayFromZero),
            currency,
            direction,
            actor.Name,
            createdAt ?? DateTimeOffset.UtcNow);
    }
}
