import { Check, Minus } from 'lucide-react'
import type { Plan, PlanFeature, PlanLimit } from '@/public-site/api'
import { cn } from '@/lib/utils'

function mergeByKey<T extends { key: string; label: string }>(rows: T[]): T[] {
  const merged = new Map<string, T>()

  for (const row of rows) {
    if (!merged.has(row.key)) {
      merged.set(row.key, row)
    }
  }

  return [...merged.values()]
}

export function PlanComparison({ plans }: { plans: Plan[] }) {
  const ordered = [...plans].sort((left, right) => left.sortOrder - right.sortOrder)
  const limits = mergeByKey<PlanLimit>(ordered.flatMap((plan) => plan.limits))
  const features = mergeByKey<PlanFeature>(ordered.flatMap((plan) => plan.features))

  return (
    <div className="mt-14 border-t border-border pt-10">
      <div className="flex flex-col gap-3 sm:flex-row sm:items-end sm:justify-between">
        <div>
          <p className="flex items-center gap-2 text-caption font-medium text-muted-foreground">
            <span className="h-px w-5 bg-primary" aria-hidden />
            Compare
          </p>
          <h3 className="mt-3 font-display text-display-md font-normal text-foreground">
            Limits and features at a glance.
          </h3>
        </div>
        <p className="max-w-md text-body-md leading-6 text-muted-foreground">
          Values come from the current plan catalogue.
        </p>
      </div>

      <div className="mt-8 overflow-hidden rounded-lg border border-border/80 bg-background">
        <table className="w-full table-fixed border-collapse text-left">
          <thead>
            <tr className="border-b border-border bg-muted/60">
              <th
                scope="col"
                className="w-[30%] px-2 py-3 text-caption font-medium text-muted-foreground sm:px-4"
              >
                Plan
              </th>
              {ordered.map((plan) => (
                <th
                  key={plan.code}
                  scope="col"
                  className={cn(
                    'w-[23.3%] px-2 py-3 align-bottom sm:px-4',
                    plan.recommended && 'bg-primary/5',
                  )}
                >
                  <span className="block font-sans text-caption font-medium text-foreground">{plan.name}</span>
                  <span className="mt-1 block text-micro font-normal text-muted-foreground">{plan.priceNote}</span>
                </th>
              ))}
            </tr>
          </thead>
          <tbody>
            {limits.map((limit) => (
              <tr key={limit.key} className="border-b border-border/70">
                <th scope="row" className="px-2 py-3 text-micro font-medium text-muted-foreground sm:px-4">
                  {limit.label}
                </th>
                {ordered.map((plan) => {
                  const value = plan.limits.find((item) => item.key === limit.key)

                  return (
                    <td
                      key={plan.code}
                      className={cn(
                        'px-2 py-3 text-body-tabular text-foreground sm:px-4',
                        plan.recommended && 'bg-primary/5',
                      )}
                    >
                      {value?.display ?? '—'}
                    </td>
                  )
                })}
              </tr>
            ))}

            {features.map((feature) => (
              <tr key={feature.key} className="border-b border-border/70 last:border-0">
                <th scope="row" className="px-2 py-3 text-micro font-medium text-muted-foreground sm:px-4">
                  {feature.label}
                </th>
                {ordered.map((plan) => {
                  const value = plan.features.find((item) => item.key === feature.key)

                  return (
                    <td
                      key={plan.code}
                      className={cn(
                        'px-2 py-3 text-micro sm:px-4',
                        plan.recommended && 'bg-primary/5',
                      )}
                    >
                      {value ? (
                        value.included ? (
                          <>
                            <Check className="size-4 text-success" aria-hidden />
                            <span className="sr-only">Included</span>
                          </>
                        ) : (
                          <>
                            <Minus className="size-4 text-muted-foreground/60" aria-hidden />
                            <span className="sr-only">Not included</span>
                          </>
                        )
                      ) : (
                        <span className="text-muted-foreground">—</span>
                      )}
                    </td>
                  )
                })}
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  )
}
