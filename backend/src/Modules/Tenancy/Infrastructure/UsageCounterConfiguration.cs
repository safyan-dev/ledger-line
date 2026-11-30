using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PaymentReconciliation.Modules.Tenancy.Domain;

namespace PaymentReconciliation.Modules.Tenancy.Infrastructure;

public sealed class UsageCounterConfiguration : IEntityTypeConfiguration<UsageCounter>
{
    public void Configure(EntityTypeBuilder<UsageCounter> builder)
    {
        builder.ToTable("usage_counters", "tenancy");

        builder.HasKey(counter => counter.Id);

        builder.Property(counter => counter.Metric)
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(counter => counter.PeriodKey)
            .HasMaxLength(16)
            .IsRequired();

        // One row per tenant, metric and billing period. Enforcement keys on the
        // same triple, so the UPDATE can never touch the wrong period.
        builder.HasIndex(counter => new { counter.TenantId, counter.Metric, counter.PeriodKey })
            .HasDatabaseName("ux_usage_counters_tenant_metric_period")
            .IsUnique();

        builder.Ignore(counter => counter.DomainEvents);
    }
}
