import { useQuery } from '@tanstack/react-query'
import { Link } from 'react-router-dom'
import { ArrowRight } from 'lucide-react'
import { Button } from '@/components/ui/button'
import { Card, CardContent } from '@/components/ui/card'
import { Skeleton } from '@/components/ui/skeleton'
import { fetchPlans } from '@/public-site/api'
import { PlanPreviewCard } from '@/public-site/components/plan-preview-card'
import { SectionHeading } from '@/public-site/components/section-heading'

export function PricingPlans({
  variant = 'preview',
  showHeading = true,
}: {
  variant?: 'preview' | 'full'
  showHeading?: boolean
}) {
  const plans = useQuery({ queryKey: ['plans'], queryFn: fetchPlans, staleTime: 5 * 60_000 })

  return (
    <div>
      {showHeading ? (
        <SectionHeading
          eyebrow="Pricing"
          title="Start free. Move up when volume does."
          description="Every plan includes the reconciliation core. Higher tiers raise usage limits, history and controls."
          action={
            variant === 'preview' ? (
              <Button variant="outline" asChild>
                <Link to="/pricing">
                  Compare plans
                  <ArrowRight className="size-4" aria-hidden />
                </Link>
              </Button>
            ) : undefined
          }
        />
      ) : null}

      <div className={showHeading ? 'mt-10' : ''}>
        {plans.isLoading ? (
          <div className="grid gap-4 lg:grid-cols-3" aria-busy="true" aria-label="Loading plans">
            {Array.from({ length: 3 }).map((_, index) => (
              <Card key={index} className="gap-0 border-border/80 py-0">
                <CardContent className="space-y-4 p-6">
                  <Skeleton className="h-5 w-24" />
                  <Skeleton className="h-4 w-full" />
                  <Skeleton className="h-10 w-32" />
                  <Skeleton className="h-24 w-full" />
                  <Skeleton className="h-9 w-full" />
                </CardContent>
              </Card>
            ))}
          </div>
        ) : plans.isError || !plans.data ? (
          <Card className="gap-0 border-border/80 py-0">
            <CardContent className="flex flex-col items-start gap-3 p-6 sm:flex-row sm:items-center sm:justify-between">
              <div>
                <p className="text-body-md font-medium text-foreground">Plan details are temporarily unavailable.</p>
                <p className="mt-1 text-body-md text-muted-foreground">
                  You can still create an account and review plans later.
                </p>
              </div>
              <Button variant="outline" asChild>
                <Link to="/contact">Contact us</Link>
              </Button>
            </CardContent>
          </Card>
        ) : (
          <div className="grid gap-4 lg:grid-cols-3">
            {[...plans.data]
              .sort((left, right) => left.sortOrder - right.sortOrder)
              .map((plan) => (
                <PlanPreviewCard key={plan.code} plan={plan} variant={variant} />
              ))}
          </div>
        )}
      </div>
    </div>
  )
}
