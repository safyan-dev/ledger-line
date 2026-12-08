import { useQuery } from '@tanstack/react-query'
import { Link } from 'react-router-dom'
import { ArrowRight } from 'lucide-react'
import { Button } from '@/components/ui/button'
import { Card, CardContent } from '@/components/ui/card'
import { Skeleton } from '@/components/ui/skeleton'
import { fetchPlans } from '@/public-site/api'
import { PlanComparison } from '@/public-site/components/plan-comparison'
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
          <div
            className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3"
            aria-busy="true"
            aria-label="Loading plans"
          >
            {Array.from({ length: 3 }).map((_, index) => (
              <Card key={index} className="gap-0 border-border/80 py-0">
                <CardContent className="space-y-4 p-6 sm:p-8">
                  <Skeleton className="h-5 w-24" />
                  <Skeleton className="h-4 w-full" />
                  <Skeleton className="h-10 w-32" />
                  <Skeleton className="h-24 w-full" />
                  <Skeleton className="h-9 w-full" />
                </CardContent>
              </Card>
            ))}
          </div>
        ) : plans.isError ? (
          <Card className="gap-0 border-border/80 bg-background py-0">
            <CardContent className="flex flex-col items-start gap-3 p-6 sm:flex-row sm:items-center sm:justify-between sm:p-8">
              <div>
                <p className="text-body-md font-medium text-foreground">Plan details are temporarily unavailable.</p>
                <p className="mt-1 text-body-md text-muted-foreground">
                  The live catalogue could not be loaded. You can still create a workspace and review plans later.
                </p>
              </div>
              <div className="flex flex-wrap gap-2">
                <Button variant="outline" asChild>
                  <Link to="/contact">Talk to us</Link>
                </Button>
                <Button asChild>
                  <Link to="/sign-up">Start free</Link>
                </Button>
              </div>
            </CardContent>
          </Card>
        ) : !plans.data || plans.data.length === 0 ? (
          <Card className="gap-0 border-border/80 bg-background py-0">
            <CardContent className="p-6 sm:p-8">
              <p className="text-body-md font-medium text-foreground">No plans are published yet.</p>
              <p className="mt-1 text-body-md text-muted-foreground">
                The plan catalogue is empty. Start a workspace and check back, or talk to us.
              </p>
              <div className="mt-4 flex flex-wrap gap-2">
                <Button asChild>
                  <Link to="/sign-up">Start free</Link>
                </Button>
                <Button variant="outline" asChild>
                  <Link to="/contact">Talk to us</Link>
                </Button>
              </div>
            </CardContent>
          </Card>
        ) : (
          <>
            <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
              {[...plans.data]
                .sort((left, right) => left.sortOrder - right.sortOrder)
                .map((plan) => (
                  <PlanPreviewCard key={plan.code} plan={plan} variant={variant} />
                ))}
            </div>
            {variant === 'full' ? <PlanComparison plans={plans.data} /> : null}
          </>
        )}
      </div>
    </div>
  )
}
