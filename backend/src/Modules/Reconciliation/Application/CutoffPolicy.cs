using Microsoft.Extensions.Options;
using PaymentReconciliation.SharedKernel.Abstractions;

namespace PaymentReconciliation.Modules.Reconciliation.Application;

public interface ICutoffPolicy
{
    Task<bool> ShouldDeferAsync(
        DateTimeOffset receivedAt,
        DateTimeOffset now,
        CancellationToken cancellationToken = default);

    DateTimeOffset NextRecheckAt(DateTimeOffset now);
}

public sealed class CutoffPolicy(
    IOptions<ReconciliationCutoffOptions> options,
    ITenantTimeZone tenantTimeZone) : ICutoffPolicy
{
    public async Task<bool> ShouldDeferAsync(
        DateTimeOffset receivedAt,
        DateTimeOffset now,
        CancellationToken cancellationToken = default)
    {
        var settings = options.Value;
        if (!settings.Enabled)
        {
            return false;
        }

        var window = TimeSpan.FromMinutes(Math.Max(1, settings.WindowMinutes));
        if (now - receivedAt <= window)
        {
            return true;
        }

        var dayStart = await tenantTimeZone.DayStartAsync(now, cancellationToken);
        var monthStart = await tenantTimeZone.MonthStartAsync(now, cancellationToken);

        return IsNearBoundary(receivedAt, now, dayStart, window)
               || IsNearBoundary(receivedAt, now, monthStart, window);
    }

    public DateTimeOffset NextRecheckAt(DateTimeOffset now)
        => now.AddMinutes(Math.Max(1, options.Value.RecheckIntervalMinutes));

    private static bool IsNearBoundary(
        DateTimeOffset receivedAt,
        DateTimeOffset now,
        DateTimeOffset boundary,
        TimeSpan window)
        => receivedAt >= boundary.Add(-window) && receivedAt <= boundary.Add(window) && now >= boundary;
}
