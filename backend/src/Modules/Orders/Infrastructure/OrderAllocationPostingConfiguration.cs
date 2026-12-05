using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PaymentReconciliation.Modules.Orders.Domain;

namespace PaymentReconciliation.Modules.Orders.Infrastructure;

public sealed class OrderAllocationPostingConfiguration : IEntityTypeConfiguration<OrderAllocationPosting>
{
    public void Configure(EntityTypeBuilder<OrderAllocationPosting> builder)
    {
        builder.ToTable("order_allocations", "orders");

        builder.HasKey(allocation => allocation.Id);

        builder.Property(allocation => allocation.Amount)
            .HasPrecision(18, 2);

        builder.Property(allocation => allocation.Currency)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(allocation => allocation.Direction)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();

        builder.Property(allocation => allocation.ActorName)
            .HasMaxLength(160)
            .IsRequired();

        builder.HasIndex(allocation => new { allocation.TenantId, allocation.OrderId })
            .HasDatabaseName("ix_order_allocations_order");

        builder.HasIndex(allocation => new { allocation.TenantId, allocation.OrderId, allocation.PaymentId })
            .HasDatabaseName("ux_order_allocations_payment")
            .IsUnique()
            .HasFilter("\"direction\" = 'Allocated'");

        builder.Ignore(allocation => allocation.DomainEvents);
    }
}
