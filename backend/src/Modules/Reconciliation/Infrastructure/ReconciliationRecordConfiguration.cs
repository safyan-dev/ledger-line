using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PaymentReconciliation.Modules.Reconciliation.Domain;

namespace PaymentReconciliation.Modules.Reconciliation.Infrastructure;

public sealed class ReconciliationRecordConfiguration : IEntityTypeConfiguration<ReconciliationRecord>
{
    public void Configure(EntityTypeBuilder<ReconciliationRecord> builder)
    {
        builder.ToTable("reconciliation_records", "reconciliation");

        builder.HasKey(record => record.Id);

        builder.HasIndex(record => record.PaymentId);

        builder.HasIndex(record => new { record.TenantId, record.PaymentId })
            .IsUnique()
            .HasFilter("\"outcome\" IN ('Matched', 'PartiallyMatched', 'ManuallyMatched')")
            .HasDatabaseName("ux_reconciliation_records_payment_success");

        // One record per payment per request attempt. A retried reconcile_request
        // for the same payment must not append a second record, which is what
        // happened before: the success index above only guards winning outcomes.
        builder.HasIndex(record => new { record.TenantId, record.PaymentId, record.RequestId })
            .HasDatabaseName("ux_reconciliation_records_payment_request")
            .IsUnique()
            .HasFilter("\"request_id\" IS NOT NULL");
        builder.HasIndex(record => record.OrderId);
        builder.HasIndex(record => record.Outcome);
        builder.HasIndex(record => record.CreatedAt);

        builder.HasIndex(record => new { record.TenantId, record.CreatedAt })
            .HasDatabaseName("ix_reconciliation_records_tenant_created");

        builder.HasIndex(record => new { record.TenantId, record.PaymentId, record.CreatedAt })
            .HasDatabaseName("ix_reconciliation_records_payment_created");

        builder.HasIndex(record => new { record.Outcome, record.RecheckAfter })
            .HasDatabaseName("ix_reconciliation_records_cutoff_recheck")
            .HasFilter("\"outcome\" = 'PendingCutoff'");

        builder.Property(record => record.RecheckAfter);

        builder.Property(record => record.CutoffAttempts)
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(record => record.Outcome)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(record => record.Strategy)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(record => record.ExpectedAmount).HasPrecision(18, 2);
        builder.Property(record => record.ActualAmount).HasPrecision(18, 2);
        builder.Property(record => record.Difference).HasPrecision(18, 2);

        builder.Property(record => record.Currency).HasMaxLength(3).IsRequired();
        builder.Property(record => record.Reason).HasMaxLength(400);
        builder.Property(record => record.Notes).HasMaxLength(400);

        builder.Property(record => record.MatchedBy)
            .HasMaxLength(160)
            .IsRequired();

        builder.Ignore(record => record.DomainEvents);
    }
}
