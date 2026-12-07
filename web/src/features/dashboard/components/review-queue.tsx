import { ArrowRight, ArrowUpRight, CircleAlert, Inbox, Undo2 } from 'lucide-react'
import { Link } from 'react-router-dom'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { EmptyState } from '@/components/data/empty-state'
import { StatusBadge } from '@/components/data/status-badge'
import { formatAge, formatMoney } from '@/lib/format'
import type { ReviewQueueItem } from '@/types/api'

function slaTone(item: ReviewQueueItem): 'danger' | 'warning' | null {
  if (item.ageHours > item.slaHours) {
    return 'danger'
  }
  return item.ageHours >= item.slaHours * 0.8 ? 'warning' : null
}

export function ReviewQueue({
  items,
  onMatch,
  onRefund,
}: {
  items: ReviewQueueItem[]
  onMatch: (item: ReviewQueueItem) => void
  onRefund: (item: ReviewQueueItem) => void
}) {
  return (
    <Card className="flex h-full min-w-0 flex-col border-warning/25 shadow-[0_1px_2px_rgba(15,23,42,0.04)]">
      <CardHeader className="border-b border-border/70 pb-4">
        <div className="flex items-center gap-2">
          <span className="flex size-7 items-center justify-center rounded-md bg-warning/15 text-warning-foreground">
            <CircleAlert className="size-4" aria-hidden />
          </span>
          <CardTitle className="text-base">Exception queue</CardTitle>
        </div>
        <CardDescription>Payments requiring a decision, ordered by age and SLA exposure.</CardDescription>
      </CardHeader>
      <CardContent className="flex flex-1 flex-col px-0 pb-2">
        {items.length === 0 ? (
          <EmptyState
            icon={<Inbox className="size-4" aria-hidden />}
            title="Queue is clear"
            description="Every recorded payment has been matched or refunded."
          />
        ) : (
          <ul className="divide-y divide-border/70">
            {items.map((item) => {
              const tone = slaTone(item)
              return (
                <li
                  key={item.paymentId}
                  className={
                    tone === 'danger'
                      ? 'flex flex-wrap items-center justify-between gap-2 border-l-2 border-l-destructive bg-destructive/[0.03] px-6 py-3'
                      : tone === 'warning'
                        ? 'flex flex-wrap items-center justify-between gap-2 border-l-2 border-l-warning bg-warning/[0.04] px-6 py-3'
                        : 'flex flex-wrap items-center justify-between gap-2 border-l-2 border-l-transparent px-6 py-3'
                  }
                >
                  <div className="min-w-0 flex-1">
                    <Link
                      to={`/payments/${item.paymentId}`}
                      className="block truncate font-mono text-xs font-medium text-foreground hover:text-link hover:underline"
                    >
                      {item.providerPaymentId}
                    </Link>
                    <p className="mt-0.5 flex items-center gap-1.5 truncate text-[11px] text-muted-foreground">
                      <span className="truncate">
                        {item.customerName ?? 'Unknown customer'} · waiting {formatAge(item.ageHours)}
                      </span>
                      {tone === 'danger' ? (
                        <StatusBadge tone="danger">SLA breached</StatusBadge>
                      ) : tone === 'warning' ? (
                        <StatusBadge tone="warning">Due soon</StatusBadge>
                      ) : null}
                    </p>
                  </div>
                  <div className="flex shrink-0 items-center gap-1.5">
                    <span className="mr-1 text-sm font-semibold tabular-nums">{formatMoney(item.amount, item.currency)}</span>
                    <Button variant="outline" size="sm" className="h-7 px-2 text-xs" onClick={() => onMatch(item)}>
                      Match
                      <ArrowUpRight className="size-3" aria-hidden />
                    </Button>
                    <Button
                      variant="ghost"
                      size="sm"
                      className="h-7 px-2 text-xs text-muted-foreground"
                      onClick={() => onRefund(item)}
                    >
                      <Undo2 className="size-3" aria-hidden />
                      Refund
                    </Button>
                  </div>
                </li>
              )
            })}
          </ul>
        )}
        <div className="mt-auto flex items-center justify-between gap-3 border-t border-border/70 px-6 pt-3 text-[11px] text-muted-foreground">
          <span>Oldest exceptions shown first</span>
          <Link to="/payments?status=Unmatched" className="inline-flex items-center gap-1 font-medium text-link hover:underline">
            Open payments
            <ArrowRight className="size-3" aria-hidden />
          </Link>
        </div>
      </CardContent>
    </Card>
  )
}
