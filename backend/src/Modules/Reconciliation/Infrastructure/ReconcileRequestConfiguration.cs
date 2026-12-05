using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PaymentReconciliation.Modules.Reconciliation.Domain;

namespace PaymentReconciliation.Modules.Reconciliation.Infrastructure;

public sealed class ReconcileRequestConfiguration : IEntityTypeConfiguration<ReconcileRequest>
{
    public void Configure(EntityTypeBuilder<ReconcileRequest> builder)
    {
        builder.ToTable("reconcile_requests", "reconciliation");

        builder.HasKey(request => request.Id);

        builder.Property(request => request.Status)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();

        builder.Property(request => request.LastError)
            .HasMaxLength(400);

        builder.Property(request => request.ClaimedBy)
            .HasMaxLength(64);

        builder.HasIndex(request => request.ClaimedAt)
            .HasDatabaseName("ix_reconcile_requests_lease_recovery")
            .HasFilter("\"status\" = 'Processing'");

        // One open request per payment: a retried webhook must not queue a
        // second reconciliation for the same payment.
        builder.HasIndex(request => new { request.TenantId, request.PaymentId })
            .HasDatabaseName("ux_reconcile_requests_payment")
            .IsUnique()
            .HasFilter("\"status\" IN ('Pending', 'Processing')");

        builder.HasIndex(request => new { request.Status, request.NextAttemptAt })
            .HasDatabaseName("ix_reconcile_requests_claim");

        builder.Ignore(request => request.DomainEvents);
    }
}
