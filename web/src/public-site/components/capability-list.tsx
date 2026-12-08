import { Check } from 'lucide-react'
import type { Capability } from '@/public-site/content'

const groups = [
  {
    label: 'Capture',
    title: 'Record the full payment story',
    description: 'Orders, provider events and payment state share one structure from the first webhook.',
    keys: ['payment-tracking', 'order-management', 'webhook-processing'],
  },
  {
    label: 'Reconcile',
    title: 'Match with evidence',
    description: 'The engine compares the records it can defend, classifies the result and keeps duplicates out.',
    keys: ['reconciliation', 'exceptions', 'duplicate-handling'],
  },
  {
    label: 'Review',
    title: 'Close the loop',
    description: 'Reporting, audit history and shared review keep every decision traceable after the fact.',
    keys: ['audit-history', 'reporting', 'collaboration'],
  },
] as const

export function CapabilityList({ capabilities }: { capabilities: Capability[] }) {
  const byKey = new Map(capabilities.map((capability) => [capability.key, capability]))

  return (
    <div className="mt-12 space-y-12">
      {groups.map((group, groupIndex) => {
        const items = group.keys
          .map((key) => byKey.get(key))
          .filter((capability): capability is Capability => Boolean(capability))

        return (
          <section key={group.label} aria-labelledby={`capability-group-${groupIndex}`}>
            <div className="flex flex-col gap-3 border-t border-border pt-6 md:flex-row md:items-end md:justify-between">
              <div className="flex items-baseline gap-3">
                <span className="font-mono text-caption text-primary">
                  {String(groupIndex + 1).padStart(2, '0')}
                </span>
                <div>
                  <p className="text-caption font-medium text-muted-foreground">{group.label}</p>
                  <h3
                    id={`capability-group-${groupIndex}`}
                    className="mt-1 font-display text-display-md font-normal text-foreground"
                  >
                    {group.title}
                  </h3>
                </div>
              </div>
              <p className="max-w-md text-body-md leading-6 text-muted-foreground">{group.description}</p>
            </div>

            <div className="mt-6 divide-y divide-border border-y border-border">
              {items.map((capability) => {
                const Icon = capability.icon

                return (
                  <article
                    key={capability.key}
                    className="grid gap-5 py-6 md:grid-cols-[minmax(0,0.4fr)_minmax(0,0.6fr)] md:gap-10"
                  >
                    <div className="flex gap-3">
                      <div className="flex size-9 shrink-0 items-center justify-center rounded-md bg-primary/10 text-primary">
                        <Icon className="size-[18px]" aria-hidden />
                      </div>
                      <h4 className="font-sans text-heading-md text-foreground">{capability.title}</h4>
                    </div>

                    <div className="grid gap-4 sm:grid-cols-2">
                      <div>
                        <p className="text-caption font-medium text-foreground">Problem</p>
                        <p className="mt-1 text-body-md leading-6 text-muted-foreground">
                          {capability.problem}
                        </p>
                      </div>
                      <div>
                        <p className="text-caption font-medium text-foreground">How it works</p>
                        <p className="mt-1 text-body-md leading-6 text-muted-foreground">
                          {capability.solution}
                        </p>
                      </div>
                      <p className="flex gap-2 text-body-md leading-6 text-muted-foreground sm:col-span-2">
                        <Check className="mt-1 size-4 shrink-0 text-success" aria-hidden />
                        <span>{capability.value}</span>
                      </p>
                    </div>
                  </article>
                )
              })}
            </div>
          </section>
        )
      })}
    </div>
  )
}
