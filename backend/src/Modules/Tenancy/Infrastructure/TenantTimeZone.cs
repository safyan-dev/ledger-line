using Microsoft.EntityFrameworkCore;
using PaymentReconciliation.Modules.Tenancy.Domain;
using PaymentReconciliation.Persistence.Abstractions;
using PaymentReconciliation.SharedKernel.Abstractions;

namespace PaymentReconciliation.Modules.Tenancy.Infrastructure;

public sealed class TenantTimeZone(
    IAppDbContext dbContext,
    ITenantContext tenantContext) : ITenantTimeZone
{
    private TimeZoneInfo? _cached;

    public async Task<TimeZoneInfo> ResolveAsync(CancellationToken cancellationToken = default)
    {
        if (_cached is not null)
        {
            return _cached;
        }

        _cached = await LoadAsync(cancellationToken);
        return _cached;
    }

    public async Task<DateTimeOffset> DayStartAsync(
        DateTimeOffset instant,
        CancellationToken cancellationToken = default)
        => DayStart(instant, await ResolveAsync(cancellationToken));

    public async Task<DateTimeOffset> MonthStartAsync(
        DateTimeOffset instant,
        CancellationToken cancellationToken = default)
        => MonthStart(instant, await ResolveAsync(cancellationToken));

    internal static DateTimeOffset DayStart(DateTimeOffset instant, TimeZoneInfo zone)
    {
        var local = TimeZoneInfo.ConvertTime(instant, zone);
        return ToInstant(local.Date, zone);
    }

    internal static DateTimeOffset MonthStart(DateTimeOffset instant, TimeZoneInfo zone)
    {
        var local = TimeZoneInfo.ConvertTime(instant, zone);
        return ToInstant(new DateTime(local.Year, local.Month, 1), zone);
    }

    private async Task<TimeZoneInfo> LoadAsync(CancellationToken cancellationToken)
    {
        if (tenantContext.TenantId is not { } tenantId)
        {
            return TimeZoneInfo.Utc;
        }

        var timeZoneId = await dbContext.Set<Tenant>()
            .AsNoTracking()
            .Where(tenant => tenant.Id == tenantId)
            .Select(tenant => tenant.TimeZone)
            .FirstOrDefaultAsync(cancellationToken);

        return TryFind(timeZoneId);
    }

    internal static TimeZoneInfo TryFind(string? timeZoneId)
        => !string.IsNullOrWhiteSpace(timeZoneId)
           && TimeZoneInfo.TryFindSystemTimeZoneById(timeZoneId, out var zone)
            ? zone
            : TimeZoneInfo.Utc;

    private static DateTimeOffset ToInstant(DateTime localDate, TimeZoneInfo zone)
    {
        var unspecified = DateTime.SpecifyKind(localDate, DateTimeKind.Unspecified);

        if (zone.IsInvalidTime(unspecified))
        {
            unspecified = unspecified.AddHours(1);
        }

        return new DateTimeOffset(unspecified, zone.GetUtcOffset(unspecified)).ToUniversalTime();
    }
}
