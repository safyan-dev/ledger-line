using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PaymentReconciliation.Modules.Reconciliation.Domain;

namespace PaymentReconciliation.Modules.Reconciliation.Infrastructure;

public sealed class ReconciliationSlaEscalationConfiguration : IEntityTypeConfiguration<ReconciliationSlaEscalation>
{
    public void Configure(EntityTypeBuilder<ReconciliationSlaEscalation> builder)
    {
        builder.ToTable("sla_escalations", "reconciliation");

        builder.HasKey(escalation => escalation.Id);

        builder.Property(escalation => escalation.Outcome)
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(escalation => escalation.AgeHours)
            .HasPrecision(10, 2);

        builder.Property(escalation => escalation.SlaHours)
            .HasPrecision(10, 2);

        builder.HasIndex(escalation => new { escalation.TenantId, escalation.PaymentId, escalation.EscalationDate })
            .HasDatabaseName("ux_sla_escalations_payment_date")
            .IsUnique();

        builder.Ignore(escalation => escalation.DomainEvents);
    }
}
