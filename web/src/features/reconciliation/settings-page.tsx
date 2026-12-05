import { useState } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { Save, SlidersHorizontal } from 'lucide-react'
import { toast } from 'sonner'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'
import { Skeleton } from '@/components/ui/skeleton'
import { ErrorState } from '@/components/data/error-state'
import {
  getFeatureAvailability,
} from '@/features/usage/api'
import {
  getReconciliationSettings,
  updateReconciliationSettings,
} from '@/features/reconciliation/api'
import { errorMessage } from '@/lib/api-client'
import { qk } from '@/lib/query-keys'
import { useTenantKey } from '@/lib/use-tenant-key'

const strategyLabels: Record<string, string> = {
  OrderId: 'Provider order id',
  ExactReference: 'Order number reference',
  CustomerAndAmount: 'Customer reference + amount',
  AmountAndDate: 'Amount + date window',
}

const strategyOrder = ['OrderId', 'ExactReference', 'CustomerAndAmount', 'AmountAndDate']

export function ReconciliationSettingsPage() {
  const tenantId = useTenantKey()
  const settings = useQuery({ queryKey: qk.reconciliationSettings(tenantId), queryFn: getReconciliationSettings })
  const feature = useQuery({
    queryKey: ['usage', tenantId ?? 'anonymous', 'feature', 'reconciliation.advanced'],
    queryFn: () => getFeatureAvailability('reconciliation.advanced'),
  })

  if (settings.isError) {
    return <ErrorState message={errorMessage(settings.error)} onRetry={() => void settings.refetch()} />
  }

  if (settings.isLoading || !settings.data || feature.isLoading) {
    return (
      <div className="space-y-4" aria-busy="true" aria-label="Loading reconciliation settings">
        <Skeleton className="h-72 w-full rounded-xl" />
      </div>
    )
  }

  const advancedIncluded = feature.data?.enabled ?? false

  return (
    <SettingsForm
      key={`${settings.data.enabledStrategies.join(',')}-${settings.data.autoMatchEnabled}-${settings.data.amountDateWindowDays}`}
      initial={settings.data}
      editable={advancedIncluded}
    />
  )
}

function SettingsForm({ initial, editable }: { initial: { autoMatchEnabled: boolean; enabledStrategies: string[]; amountDateWindowDays: number }; editable: boolean }) {
  const tenantId = useTenantKey()
  const queryClient = useQueryClient()
  const [autoMatchEnabled, setAutoMatchEnabled] = useState(initial.autoMatchEnabled)
  const [enabled, setEnabled] = useState<Set<string>>(new Set(initial.enabledStrategies))
  const [windowDays, setWindowDays] = useState(String(initial.amountDateWindowDays))

  const mutation = useMutation({
    mutationFn: () =>
      updateReconciliationSettings({
        autoMatchEnabled,
        enabledStrategies: strategyOrder.filter((strategy) => enabled.has(strategy)),
        amountDateWindowDays: Number(windowDays),
      }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: qk.reconciliationSettings(tenantId) })
      queryClient.invalidateQueries({ queryKey: qk.dashboardRoot })
      toast.success('Reconciliation settings saved.')
    },
    onError: (error) => toast.error(errorMessage(error)),
  })

  const toggleStrategy = (strategy: string) => {
    setEnabled((current) => {
      const next = new Set(current)
      if (next.has(strategy)) {
        next.delete(strategy)
      } else {
        next.add(strategy)
      }
      return next
    })
  }

  const windowValue = Number(windowDays)
  const canSave =
    editable &&
    (!autoMatchEnabled || enabled.size > 0) &&
    Number.isInteger(windowValue) &&
    windowValue >= 1 &&
    windowValue <= 30

  return (
    <Card className="max-w-2xl border-border/80 shadow-[0_1px_2px_rgba(15,23,42,0.04)]">
      <CardHeader>
        <CardTitle className="flex items-center gap-2 text-base">
          <SlidersHorizontal className="size-4 text-primary" aria-hidden />
          Matching rules
        </CardTitle>
        <CardDescription>
          Strategies run top to bottom; the first one that resolves a payment wins. Payments nothing resolves land in
          the review queue.
        </CardDescription>
      </CardHeader>
      <CardContent className="space-y-5">
        {!editable ? (
          <p className="rounded-md border border-warning/30 bg-warning/15 px-3 py-2 text-xs text-warning-foreground">
            Advanced matching is not part of the current plan. Upgrade to tune these rules; the defaults below stay in
            force meanwhile.
          </p>
        ) : null}

        <fieldset className="space-y-2" disabled={!editable}>
          <legend className="text-xs font-medium text-muted-foreground">Enabled strategies, in order</legend>
          {strategyOrder.map((strategy) => (
            <label key={strategy} className="flex items-center gap-3 rounded-md border border-border/70 px-3 py-2.5">
              <input
                type="checkbox"
                className="size-4 accent-[var(--primary)]"
                checked={enabled.has(strategy)}
                onChange={() => toggleStrategy(strategy)}
              />
              <span className="text-sm text-foreground">{strategyLabels[strategy]}</span>
            </label>
          ))}
        </fieldset>

        <div className="grid gap-4 sm:grid-cols-2">
          <div className="space-y-1.5">
            <Label htmlFor="autoMatch">Auto match</Label>
            <label className="flex items-center gap-3 rounded-md border border-border/70 px-3 py-2.5">
              <input
                id="autoMatch"
                type="checkbox"
                className="size-4 accent-[var(--primary)]"
                checked={autoMatchEnabled}
                disabled={!editable}
                onChange={(event) => setAutoMatchEnabled(event.target.checked)}
              />
              <span className="text-sm text-foreground">Match payments automatically</span>
            </label>
            <p className="text-xs text-muted-foreground">
              Turned off, every payment goes straight to the review queue.
            </p>
          </div>

          <div className="space-y-1.5">
            <Label htmlFor="amountDateWindow">Amount + date window (days)</Label>
            <Input
              id="amountDateWindow"
              type="number"
              min={1}
              max={30}
              value={windowDays}
              disabled={!editable || !enabled.has('AmountAndDate')}
              onChange={(event) => setWindowDays(event.target.value)}
            />
            <p className="text-xs text-muted-foreground">
              How many days either side of a payment the amount+date strategy looks for orders. 1–30.
            </p>
          </div>
        </div>

        <div className="flex flex-wrap gap-2">
          <Button type="button" loading={mutation.isPending} disabled={!canSave} onClick={() => mutation.mutate()}>
            <Save className="size-4" aria-hidden />
            Save changes
          </Button>
          <Button
            type="button"
            variant="outline"
            disabled={!editable || mutation.isPending}
            onClick={() => {
              setAutoMatchEnabled(initial.autoMatchEnabled)
              setEnabled(new Set(initial.enabledStrategies))
              setWindowDays(String(initial.amountDateWindowDays))
            }}
          >
            Cancel
          </Button>
        </div>
      </CardContent>
    </Card>
  )
}
