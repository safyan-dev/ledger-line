using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PaymentReconciliation.Modules.Reconciliation.Domain;

namespace PaymentReconciliation.Modules.Reconciliation.Infrastructure;

public sealed class ReconciliationSettingsConfiguration : IEntityTypeConfiguration<ReconciliationSettings>
{
    public void Configure(EntityTypeBuilder<ReconciliationSettings> builder)
    {
        builder.ToTable("reconciliation_settings", "reconciliation");

        builder.HasKey(settings => settings.Id);

        builder.Property(settings => settings.EnabledStrategies)
            .HasConversion(
                strategies => string.Join(',', strategies.Select(strategy => strategy.ToString())),
                value => value
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Select(Enum.Parse<MatchStrategy>)
                    .ToList())
            .HasMaxLength(200)
            .IsRequired();

        builder.Ignore(settings => settings.DomainEvents);
    }
}
