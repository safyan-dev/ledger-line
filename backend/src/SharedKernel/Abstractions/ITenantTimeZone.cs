namespace PaymentReconciliation.SharedKernel.Abstractions;

public interface ITenantTimeZone
{
    Task<TimeZoneInfo> ResolveAsync(CancellationToken cancellationToken = default);

    Task<DateTimeOffset> DayStartAsync(DateTimeOffset instant, CancellationToken cancellationToken = default);

    Task<DateTimeOffset> MonthStartAsync(DateTimeOffset instant, CancellationToken cancellationToken = default);
}
