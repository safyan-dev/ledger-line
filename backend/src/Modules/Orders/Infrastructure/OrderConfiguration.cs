using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PaymentReconciliation.Modules.Orders.Domain;

namespace PaymentReconciliation.Modules.Orders.Infrastructure;

public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders", "orders");

        builder.HasKey(order => order.Id);

        builder.Property(order => order.OrderNumber)
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(order => new { order.TenantId, order.OrderNumber }).IsUnique();

        builder.Property(order => order.OrderNumberNormalized)
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(order => new { order.TenantId, order.OrderNumberNormalized })
            .HasDatabaseName("ux_orders_tenant_order_number_normalized")
            .IsUnique();

        builder.Property(order => order.CustomerName)
            .HasMaxLength(160)
            .IsRequired();

        builder.Property(order => order.CustomerReference)
            .HasMaxLength(64);

        builder.Property(order => order.CustomerReferenceNormalized)
            .HasMaxLength(64);

        // Enforce reference uniqueness
        builder.HasIndex(order => new { order.TenantId, order.CustomerReference })
            .IsUnique()
            .HasFilter("customer_reference IS NOT NULL");

        builder.HasIndex(order => new { order.TenantId, order.CustomerReferenceNormalized })
            .HasDatabaseName("ux_orders_tenant_customer_reference_normalized")
            .IsUnique()
            .HasFilter("customer_reference_normalized IS NOT NULL");

        builder.Property(order => order.Description)
            .HasMaxLength(400);

        builder.Property(order => order.ExpectedAmount)
            .HasPrecision(18, 2);

        // Matches the amount+date fallback strategy in PaymentMatcher, which
        // filters exactly these four columns over a ±3 day window. Without this
        // the lookup degrades as order history grows.
        builder.HasIndex(order => new { order.TenantId, order.ExpectedAmount, order.Currency, order.CreatedAt })
            .HasDatabaseName("ix_orders_amount_lookup");

        builder.Property(order => order.PaidAmount)
            .HasPrecision(18, 2);

        builder.Property(order => order.Currency)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(order => order.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Ignore(order => order.DomainEvents);
    }
}
