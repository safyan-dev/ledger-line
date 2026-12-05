using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PaymentReconciliation.SharedKernel.Domain;

namespace PaymentReconciliation.Modules.Tenancy.Infrastructure;

public sealed class IdempotencyResultConfiguration : IEntityTypeConfiguration<IdempotencyResult>
{
    public void Configure(EntityTypeBuilder<IdempotencyResult> builder)
    {
        builder.ToTable("idempotency_results", "tenancy");

        builder.HasKey(result => result.Id);

        builder.Property(result => result.Key)
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(result => result.Endpoint)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(result => result.RequestHash)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(result => result.ResponseKind)
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(result => new { result.TenantId, result.Key })
            .HasDatabaseName("ux_idempotency_results_tenant_key")
            .IsUnique();

        builder.Ignore(result => result.DomainEvents);
    }
}
