import { Card, CardContent } from '@/components/ui/card'
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@/components/ui/table'
import { cn } from '@/lib/utils'

const rowTones = {
  success: 'border-success/30 bg-success/10 text-success',
  warning: 'border-warning/30 bg-warning/10 text-warning',
  danger: 'border-destructive/30 bg-destructive/10 text-destructive',
} as const

const metrics = [
  { label: 'Matched', value: '1,284', tone: 'text-success' },
  { label: 'Unmatched', value: '18', tone: 'text-warning' },
  { label: 'Mismatches', value: '4', tone: 'text-destructive' },
]

const rows = [
  { reference: 'ORD-1042', amount: '$248.00', status: 'Matched', tone: 'success' as const },
  { reference: 'ORD-1043', amount: '$96.50', status: 'Unmatched', tone: 'warning' as const },
  { reference: 'ORD-1044', amount: '$1,200.00', status: 'Amount mismatch', tone: 'danger' as const },
  { reference: 'ORD-1045', amount: '$72.00', status: 'Matched', tone: 'success' as const },
]

function StatusBadge({
  label,
  tone,
}: {
  label: string
  tone: (typeof rows)[number]['tone']
}) {
  return (
    <span
      className={cn(
        'inline-flex w-fit shrink-0 items-center justify-center gap-1.5 whitespace-nowrap rounded-full border px-2 py-0.5 text-micro font-medium',
        rowTones[tone],
      )}
    >
      <span className="size-1.5 rounded-full bg-current" aria-hidden />
      {label}
    </span>
  )
}

export function ScreenPreview() {
  return (
    <div
      className="relative min-w-0"
      role="img"
      aria-label="Preview of the Ledgerline reconciliation dashboard: matched, unmatched and mismatched payment totals with a payment table."
    >
      <Card className="min-w-0 overflow-hidden border-white/10 bg-surface-dark py-0 text-on-dark shadow-[0_24px_60px_-30px_rgba(20,20,19,0.55)] dark:bg-surface-dark-soft">
        <div className="flex items-center justify-between border-b border-white/10 bg-surface-dark-elevated px-4 py-2.5">
          <div className="flex items-center gap-1.5" aria-hidden>
            <span className="size-2 rounded-full bg-destructive/70" />
            <span className="size-2 rounded-full bg-warning/70" />
            <span className="size-2 rounded-full bg-success/70" />
          </div>
          <span className="text-micro-cap font-semibold uppercase text-on-dark-soft">Product preview</span>
        </div>

        <CardContent className="space-y-4 p-4 sm:p-5" aria-hidden>
          <div className="grid grid-cols-3 gap-2">
            {metrics.map((metric) => (
              <div key={metric.label} className="rounded-md border border-white/10 bg-surface-dark-soft px-3 py-2.5 dark:bg-surface-dark-elevated">
                <p className="text-micro font-medium uppercase tracking-wide text-on-dark-soft">{metric.label}</p>
                <p className={`mt-1 text-heading-md font-semibold tabular-nums tracking-tight ${metric.tone}`}>
                  {metric.value}
                </p>
              </div>
            ))}
          </div>

          <div className="space-y-2 sm:hidden">
            {rows.map((row) => (
              <div
                key={row.reference}
                className="flex items-center justify-between gap-3 rounded-md border border-white/10 bg-surface-dark-soft px-3 py-2.5"
              >
                <div className="min-w-0">
                  <p className="truncate font-medium text-on-dark">{row.reference}</p>
                  <p className="mt-0.5 text-caption tabular-nums text-on-dark-soft">{row.amount}</p>
                </div>
                <StatusBadge label={row.status} tone={row.tone} />
              </div>
            ))}
          </div>

          <div className="hidden overflow-x-auto rounded-md border border-white/10 sm:block">
            <Table>
              <TableHeader>
                <TableRow className="border-white/10 hover:bg-transparent">
                  <TableHead className="h-8 px-3 text-micro text-on-dark-soft">Reference</TableHead>
                  <TableHead className="h-8 px-3 text-right text-micro text-on-dark-soft">Amount</TableHead>
                  <TableHead className="h-8 px-3 text-right text-micro text-on-dark-soft">Status</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {rows.map((row) => (
                  <TableRow key={row.reference} className="border-white/10 hover:bg-transparent">
                    <TableCell className="px-3 py-2 font-medium text-on-dark">{row.reference}</TableCell>
                    <TableCell className="px-3 py-2 text-right tabular-nums text-on-dark-soft">{row.amount}</TableCell>
                    <TableCell className="px-3 py-2 text-right">
                      <StatusBadge label={row.status} tone={row.tone} />
                    </TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          </div>
        </CardContent>
      </Card>
    </div>
  )
}
