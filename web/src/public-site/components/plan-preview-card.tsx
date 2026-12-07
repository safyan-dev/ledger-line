import { useNavigate } from 'react-router-dom'
import { ArrowRight, Check, Minus } from 'lucide-react'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import { Card, CardContent } from '@/components/ui/card'
import type { Plan } from '@/public-site/api'
import { setSelectedPlan } from '@/lib/session'
import { cn } from '@/lib/utils'

export function PlanPreviewCard({
  plan,
  variant = 'preview',
  className,
}: {
  plan: Plan
  variant?: 'preview' | 'full'
  className?: string
}) {
  const navigate = useNavigate()
  const featured = plan.recommended
  const included = plan.features.filter((feature) => feature.included)
  const excluded = plan.features.filter((feature) => !feature.included)
  const limits = variant === 'full' ? plan.limits : plan.limits.slice(0, 4)
  const includedFeatures = variant === 'full' ? included : included.slice(0, 4)
  const excludedFeatures = variant === 'full' ? excluded : excluded.slice(0, 1)

  const choose = () => {
    setSelectedPlan({ code: plan.code, name: plan.name })
    navigate(`/sign-up?plan=${encodeURIComponent(plan.code)}`)
  }

  return (
    <Card
      className={cn(
        'h-full gap-0 py-0',
        featured
          ? 'border-primary/30 bg-surface-dark text-on-dark shadow-[0_18px_50px_-24px_rgba(20,20,19,0.65)] dark:bg-surface-dark-elevated'
          : 'border-border bg-background',
        className,
      )}
    >
      <CardContent className="flex h-full flex-col gap-5 p-6 sm:p-8">
        <div className="space-y-1.5">
          <div className="flex items-center justify-between gap-2">
            <h3 className={cn('font-sans text-heading-lg', featured ? 'text-on-dark' : 'text-foreground')}>
              {plan.name}
            </h3>
            {featured ? (
              <Badge className="border-transparent bg-primary text-primary-foreground">Recommended</Badge>
            ) : null}
          </div>
          <p className={cn('text-body-md', featured ? 'text-on-dark-soft' : 'text-muted-foreground')}>
            {plan.tagline}
          </p>
        </div>

        <div>
          <p className={cn('font-display text-display-md', featured ? 'text-on-dark' : 'text-foreground')}>
            {plan.priceNote}
          </p>
          <p className={cn('mt-1 text-caption', featured ? 'text-on-dark-soft' : 'text-muted-foreground')}>
            {plan.audience}
          </p>
        </div>

        <dl
          className={cn(
            'grid grid-cols-2 gap-3 border-y py-4',
            featured ? 'border-white/10' : 'border-border',
          )}
        >
          {limits.map((limit) => (
            <div key={limit.key}>
              <dt
                className={cn(
                  'text-micro uppercase',
                  featured ? 'text-on-dark-soft' : 'text-muted-foreground',
                )}
              >
                {limit.label}
              </dt>
              <dd className={cn('mt-0.5 text-body-tabular', featured ? 'text-on-dark' : 'text-foreground')}>
                {limit.display}
              </dd>
            </div>
          ))}
        </dl>

        <ul className="space-y-2 text-body-md">
          {includedFeatures.map((feature) => (
            <li
              key={feature.key}
              className={cn('flex gap-2', featured ? 'text-on-dark-soft' : 'text-muted-foreground')}
            >
              <Check className="mt-0.5 size-4 shrink-0 text-success" aria-hidden />
              <span>{feature.label}</span>
            </li>
          ))}
          {excludedFeatures.map((feature) => (
            <li
              key={feature.key}
              className={cn('flex gap-2', featured ? 'text-on-dark-soft' : 'text-muted-foreground')}
            >
              <Minus
                className={cn('mt-0.5 size-4 shrink-0', featured ? 'text-on-dark-soft/70' : 'text-muted-foreground/60')}
                aria-hidden
              />
              <span>
                {feature.label}
                {feature.note ? <span className="text-caption"> · {feature.note}</span> : null}
              </span>
            </li>
          ))}
        </ul>

        <Button
          className="mt-auto w-full"
          variant={featured ? 'default' : 'outline'}
          onClick={choose}
        >
          {plan.monthlyPrice === 0 ? 'Start free' : `Get started with ${plan.name}`}
          <ArrowRight className="size-4" aria-hidden />
        </Button>
      </CardContent>
    </Card>
  )
}
