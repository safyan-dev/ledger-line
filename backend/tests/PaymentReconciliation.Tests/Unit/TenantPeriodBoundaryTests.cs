using PaymentReconciliation.Modules.Tenancy.Infrastructure;
using Xunit;

namespace PaymentReconciliation.Tests.Unit;

public sealed class TenantPeriodBoundaryTests
{
    private static readonly TimeZoneInfo Karachi = TimeZoneInfo.FindSystemTimeZoneById("Asia/Karachi");

    [Fact]
    public void Day_start_is_local_midnight_not_utc_midnight()
    {
        // 09:00 Karachi on 1 Dec 2026 == 04:00 UTC.
        var instant = new DateTimeOffset(2026, 12, 1, 4, 0, 0, TimeSpan.Zero);

        var dayStart = TenantTimeZone.DayStart(instant, Karachi);

        // Local midnight on 1 Dec is 19:00 UTC on 30 Nov.
        Assert.Equal(new DateTimeOffset(2026, 11, 30, 19, 0, 0, TimeSpan.Zero), dayStart);
    }

    [Fact]
    public void Day_start_differs_from_utc_midnight()
    {
        var instant = new DateTimeOffset(2026, 12, 1, 4, 0, 0, TimeSpan.Zero);
        var utcMidnight = new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);

        Assert.NotEqual(utcMidnight, TenantTimeZone.DayStart(instant, Karachi));
    }

    [Fact]
    public void Month_start_keeps_early_local_payment_in_the_new_month()
    {
        // 02:00 Karachi on 1 Dec 2026 == 21:00 UTC on 30 Nov. A UTC month
        // boundary would still be November; the tenant-local one must not be.
        var instant = new DateTimeOffset(2026, 12, 1, 2, 0, 0, Karachi.BaseUtcOffset);

        var monthStart = TenantTimeZone.MonthStart(instant, Karachi);
        var utcMonthStart = new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);

        Assert.Equal(new DateTimeOffset(2026, 11, 30, 19, 0, 0, TimeSpan.Zero), monthStart);
        Assert.True(instant >= monthStart, "A payment at 02:00 local on 1 Dec belongs to December.");
        Assert.True(instant < utcMonthStart, "Under a UTC boundary it would still fall in November.");
    }

    [Fact]
    public void Utc_tenant_matches_utc_midnight()
    {
        var instant = new DateTimeOffset(2026, 12, 1, 9, 30, 0, TimeSpan.Zero);

        Assert.Equal(
            new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero),
            TenantTimeZone.DayStart(instant, TimeZoneInfo.Utc));
        Assert.Equal(
            new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero),
            TenantTimeZone.MonthStart(instant, TimeZoneInfo.Utc));
    }

    [Fact]
    public void Unknown_timezone_falls_back_to_utc()
    {
        Assert.Equal(TimeZoneInfo.Utc, TenantTimeZone.TryFind("Not/AZone"));
        Assert.Equal(TimeZoneInfo.Utc, TenantTimeZone.TryFind(null));
        Assert.Equal(Karachi, TenantTimeZone.TryFind("Asia/Karachi"));
    }
}
