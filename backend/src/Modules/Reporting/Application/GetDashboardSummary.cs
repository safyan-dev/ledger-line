using Microsoft.Extensions.Options;
using PaymentReconciliation.Modules.Auditing.Contracts;
using PaymentReconciliation.Modules.Orders.Contracts;
using PaymentReconciliation.Modules.Payments.Contracts;
using PaymentReconciliation.Modules.Reconciliation.Contracts;
using PaymentReconciliation.Modules.Reporting.Contracts;
using PaymentReconciliation.Modules.Webhooks.Contracts;
using PaymentReconciliation.SharedKernel.Abstractions;
using PaymentReconciliation.SharedKernel.Cqrs;
using PaymentReconciliation.SharedKernel.Results;

namespace PaymentReconciliation.Modules.Reporting.Application;

public sealed record GetDashboardSummaryQuery : IQuery<DashboardSummaryDto>;

public sealed class GetDashboardSummaryHandler(
    IOrderReporting orders,
    IPaymentReporting payments,
    IReconciliationReporting reconciliation,
    IWebhookReporting webhooks,
    IAuditReporting audit,
    ITenantTimeZone tenantTimeZone,
    IOptions<ReconciliationSlaOptions> slaOptions,
    IClock clock)
    : IQueryHandler<GetDashboardSummaryQuery, DashboardSummaryDto>
{
    private static readonly HashSet<string> MatchedOutcomes =
    [
        "Matched",
        "PartiallyMatched",
        "ManuallyMatched"
    ];

    // Awaiting cut-off is not a terminal outcome, so it must not count as a
    // failure nor dilute the match rate while it is still pending.
    private const string PendingCutoffOutcome = "PendingCutoff";

    public async Task<Result<DashboardSummaryDto>> Handle(
        GetDashboardSummaryQuery query,
        CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var since = now.AddDays(-14);
        var sevenDaysAgo = now.AddDays(-7);
        var todayStart = await tenantTimeZone.DayStartAsync(now, cancellationToken);

        var ordersCreated = await orders.CountAsync(cancellationToken);
        var webhooksReceived = await webhooks.CountAsync(cancellationToken);
        var paymentSnapshot = await payments.GetSnapshotAsync(since, todayStart, cancellationToken);
        var reconciliationSnapshot = await reconciliation.GetSnapshotAsync(since, cancellationToken);
        var opsMetrics = await reconciliation.GetOpsMetricsAsync(now, cancellationToken);
        var recentAudit = await audit.GetRecentAsync(8, cancellationToken);

        var records = reconciliationSnapshot.Recent;

        var unmatchedSlaHours = (double?)slaOptions.Value.HoursFor("Unmatched")
            ?? slaOptions.Value.DefaultHours;
        var reviewQueue = paymentSnapshot.ReviewQueue
            .Select(item =>
            {
                var ageHours = Math.Max(0, (int)(now - item.ReceivedAt).TotalHours);
                return new ReviewQueueItemDto(
                    item.Id,
                    item.ProviderPaymentId,
                    item.Amount,
                    item.Currency,
                    item.CustomerName,
                    item.Reference,
                    item.ReceivedAt,
                    ageHours,
                    unmatchedSlaHours,
                    slaOptions.Value.Enabled && ageHours > unmatchedSlaHours);
            })
            .ToList();

        var records7d = records
            .Where(record => record.CreatedAt >= sevenDaysAgo)
            .Where(record => record.Outcome != PendingCutoffOutcome)
            .ToList();
        var matched7d = records7d.Count(record => MatchedOutcomes.Contains(record.Outcome));
        var matchedRate = records7d.Count == 0
            ? 0m
            : decimal.Round(matched7d * 100m / records7d.Count, 1, MidpointRounding.AwayFromZero);

        var volume = Enumerable.Range(0, 14)
            .Select(offset => DateOnly.FromDateTime(now.UtcDateTime.Date.AddDays(-13 + offset)))
            .Select(date => new VolumePointDto(
                date,
                paymentSnapshot.Recent
                    .Where(payment => payment.Status == "Matched"
                                      && DateOnly.FromDateTime(payment.ReceivedAt.UtcDateTime.Date) == date)
                    .Sum(payment => payment.Amount),
                paymentSnapshot.Recent
                    .Where(payment => payment.Status == "Unmatched"
                                      && DateOnly.FromDateTime(payment.ReceivedAt.UtcDateTime.Date) == date)
                    .Sum(payment => payment.Amount),
                records
                    .Where(record => record.Strategy == "Manual"
                                     && DateOnly.FromDateTime(record.CreatedAt.UtcDateTime.Date) == date)
                    .Sum(record => record.ActualAmount)))
            .ToList();

        var activity = recentAudit
            .Select(item => new ActivityItemDto(
                item.Id,
                item.ActorName,
                item.Action,
                item.Module,
                item.EntityType,
                item.EntityId,
                item.Summary,
                item.OccurredAt))
            .ToList();

        var summary = new DashboardSummaryDto(
            new DashboardKpisDto(
                matchedRate,
                opsMetrics.StpRate7d,
                paymentSnapshot.UnmatchedAmount,
                paymentSnapshot.PaymentsToday,
                paymentSnapshot.PendingReview),
            new DashboardFlowDto(
                ordersCreated,
                webhooksReceived,
                paymentSnapshot.TotalRecorded,
                paymentSnapshot.Successful,
                paymentSnapshot.Matched,
                paymentSnapshot.PendingReview,
                reconciliationSnapshot.ManualMatches),
            volume,
            opsMetrics.Daily
                .Select(point => new OpsDailyPointDto(
                    point.Date,
                    point.StpRate,
                    point.AutoMatched,
                    point.ManualMatches,
                    point.Breaks))
                .ToList(),
            opsMetrics.Aging
                .Select(bucket => new BreakAgingBucketDto(bucket.Label, bucket.Count))
                .ToList(),
            opsMetrics.OpenBreaks,
            opsMetrics.OldestOpenBreakHours,
            reviewQueue,
            activity);

        return Result.Success(summary);
    }
}
