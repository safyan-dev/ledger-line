import type { ReactNode } from 'react'
import { cn } from '@/lib/utils'

const statusTone: Record<string, string> = {
  Matched: 'border-success/30 bg-success/10 text-success',
  Unmatched: 'border-warning/30 bg-warning/10 text-warning',
  Mismatch: 'border-destructive/30 bg-destructive/10 text-destructive',
  Overpaid: 'border-accent-amber/40 bg-accent-amber/10 text-accent-amber',
}

const paymentRows = [
  ['mock_pi_9f2a', '$248.00', 'Matched'],
  ['stripe_pi_4c18', '$96.50', 'Unmatched'],
  ['mock_pi_7b31', '$1,200.00', 'Mismatch'],
  ['stripe_pi_1d90', '$72.00', 'Matched'],
] as const

const reconciliationRows = [
  ['mock_pi_9f2a', '$248.00', '$248.00', 'Matched'],
  ['stripe_pi_4c18', '$96.50', '$96.50', 'Unmatched'],
  ['mock_pi_7b31', '$1,200.00', '$1,150.00', 'Mismatch'],
  ['stripe_pi_2e44', '$480.00', '$520.00', 'Overpaid'],
] as const

function Status({ label }: { label: keyof typeof statusTone }) {
  return (
    <span
      className={cn(
        'inline-flex w-fit items-center gap-1.5 rounded-full border px-2 py-0.5 text-micro font-medium',
        statusTone[label],
      )}
    >
      <span className="size-1.5 rounded-full bg-current" aria-hidden />
      {label}
    </span>
  )
}

function Frame({
  label,
  title,
  children,
}: {
  label: string
  title: string
  children: ReactNode
}) {
  return (
    <div
      role="img"
      aria-label={label}
      className="overflow-hidden rounded-xl border border-white/10 bg-surface-dark text-on-dark shadow-[0_24px_60px_-30px_rgba(20,20,19,0.55)]"
    >
      <div className="flex items-center justify-between border-b border-white/10 bg-surface-dark-elevated px-4 py-2.5">
        <div className="flex items-center gap-1.5" aria-hidden>
          <span className="size-2 rounded-full bg-destructive/70" />
          <span className="size-2 rounded-full bg-warning/70" />
          <span className="size-2 rounded-full bg-success/70" />
        </div>
        <span className="text-micro-cap font-semibold uppercase text-on-dark-soft">{title}</span>
      </div>
      <div aria-hidden className="space-y-4 p-4 sm:p-5">
        {children}
      </div>
    </div>
  )
}

function Metric({ label, value, tone }: { label: string; value: string; tone: string }) {
  return (
    <div className="rounded-md border border-white/10 bg-surface-dark-soft px-3 py-2.5">
      <p className="text-micro font-medium uppercase tracking-wide text-on-dark-soft">{label}</p>
      <p className={cn('mt-1 text-heading-md font-semibold tabular-nums tracking-tight', tone)}>{value}</p>
    </div>
  )
}

function DashboardPreview() {
  return (
    <Frame
      title="Dashboard"
      label="Ledgerline dashboard preview showing matched, unmatched and mismatched payments with recent rows."
    >
      <div className="grid grid-cols-3 gap-2">
        <Metric label="Matched" value="1,284" tone="text-success" />
        <Metric label="Unmatched" value="18" tone="text-warning" />
        <Metric label="Mismatches" value="4" tone="text-destructive" />
      </div>
      <div className="space-y-2">
        {[
          ['ORD-1042', '$248.00', 'Matched'],
          ['ORD-1043', '$96.50', 'Unmatched'],
          ['ORD-1044', '$1,200.00', 'Mismatch'],
        ].map(([reference, amount, status]) => (
          <div
            key={reference}
            className="flex items-center justify-between gap-3 rounded-md border border-white/10 bg-surface-dark-soft px-3 py-2"
          >
            <span className="text-xs font-medium text-on-dark">{reference}</span>
            <span className="text-xs tabular-nums text-on-dark-soft">{amount}</span>
            <Status label={status as keyof typeof statusTone} />
          </div>
        ))}
      </div>
    </Frame>
  )
}

function PaymentsPreview() {
  return (
    <Frame
      title="Payments"
      label="Ledgerline payments table preview with provider references, amounts and statuses."
    >
      <div className="space-y-2 sm:hidden">
        {paymentRows.map(([reference, amount, status]) => (
          <div
            key={reference}
            className="flex items-center justify-between gap-3 rounded-md border border-white/10 bg-surface-dark-soft px-3 py-2"
          >
            <div className="min-w-0">
              <p className="truncate font-mono text-micro text-on-dark">{reference}</p>
              <p className="mt-0.5 text-caption tabular-nums text-on-dark-soft">{amount}</p>
            </div>
            <Status label={status as keyof typeof statusTone} />
          </div>
        ))}
      </div>

      <div className="hidden sm:block">
        <div className="grid grid-cols-[1fr_auto_auto] gap-3 border-b border-white/10 pb-2 text-micro uppercase tracking-wide text-on-dark-soft">
          <span>Provider reference</span>
          <span className="text-right">Amount</span>
          <span className="text-right">Status</span>
        </div>
        {paymentRows.map(([reference, amount, status]) => (
          <div
            key={reference}
            className="grid grid-cols-[1fr_auto_auto] items-center gap-3 border-b border-white/5 py-2 text-xs last:border-0"
          >
            <span className="truncate font-mono text-micro text-on-dark">{reference}</span>
            <span className="text-right tabular-nums text-on-dark-soft">{amount}</span>
            <span className="text-right">
              <Status label={status as keyof typeof statusTone} />
            </span>
          </div>
        ))}
      </div>
    </Frame>
  )
}

function ReconciliationPreview() {
  return (
    <Frame
      title="Reconciliation"
      label="Ledgerline reconciliation results preview comparing expected and actual amounts by outcome."
    >
      <div className="space-y-2 sm:hidden">
        {reconciliationRows.map(([reference, expected, actual, outcome]) => (
          <div
            key={reference}
            className="rounded-md border border-white/10 bg-surface-dark-soft px-3 py-2"
          >
            <div className="flex items-center justify-between gap-3">
              <span className="truncate font-mono text-micro text-on-dark">{reference}</span>
              <Status label={outcome as keyof typeof statusTone} />
            </div>
            <div className="mt-2 flex flex-wrap gap-x-4 gap-y-1 text-caption text-on-dark-soft">
              <span>
                Expected <span className="tabular-nums text-on-dark">{expected}</span>
              </span>
              <span>
                Actual <span className="tabular-nums text-on-dark">{actual}</span>
              </span>
            </div>
          </div>
        ))}
      </div>

      <div className="hidden sm:block">
        <div className="grid grid-cols-[1fr_auto_auto_auto] gap-3 border-b border-white/10 pb-2 text-micro uppercase tracking-wide text-on-dark-soft">
          <span>Payment</span>
          <span className="text-right">Expected</span>
          <span className="text-right">Actual</span>
          <span className="text-right">Outcome</span>
        </div>
        {reconciliationRows.map(([reference, expected, actual, outcome]) => (
          <div
            key={reference}
            className="grid grid-cols-[1fr_auto_auto_auto] items-center gap-3 border-b border-white/5 py-2 text-xs last:border-0"
          >
            <span className="truncate font-mono text-micro text-on-dark">{reference}</span>
            <span className="text-right tabular-nums text-on-dark-soft">{expected}</span>
            <span className="text-right tabular-nums text-on-dark">{actual}</span>
            <span className="text-right">
              <Status label={outcome as keyof typeof statusTone} />
            </span>
          </div>
        ))}
      </div>
    </Frame>
  )
}

function ReviewPreview() {
  return (
    <Frame
      title="Review"
      label="Ledgerline discrepancy review preview showing a payment, its order and a manual match action."
    >
      <div className="flex items-start justify-between gap-4">
        <div>
          <p className="text-micro uppercase tracking-wide text-on-dark-soft">Unmatched payment</p>
          <p className="mt-1 font-mono text-sm text-on-dark">mock_pi_4c18</p>
        </div>
        <Status label="Unmatched" />
      </div>
      <dl className="grid grid-cols-2 gap-3 border-y border-white/10 py-4 text-caption">
        {[
          ['Provider', 'mock'],
          ['Amount', '$96.50'],
          ['Reference', 'ORD-1043'],
          ['Received', '2 minutes ago'],
        ].map(([label, value]) => (
          <div key={label}>
            <dt className="text-micro uppercase tracking-wide text-on-dark-soft">{label}</dt>
            <dd className="mt-0.5 text-on-dark">{value}</dd>
          </div>
        ))}
      </dl>
      <div className="rounded-md border border-white/10 bg-surface-dark-soft p-3">
        <p className="text-micro uppercase tracking-wide text-on-dark-soft">Reason</p>
        <p className="mt-1 text-xs leading-5 text-on-dark-soft">
          No candidate order matched the reference, customer or amount. Deferred for cut-off recheck.
        </p>
      </div>
    </Frame>
  )
}

export function ProductPreview({ view }: { view: 'dashboard' | 'payments' | 'reconciliation' | 'review' }) {
  if (view === 'payments') return <PaymentsPreview />
  if (view === 'reconciliation') return <ReconciliationPreview />
  if (view === 'review') return <ReviewPreview />
  return <DashboardPreview />
}
