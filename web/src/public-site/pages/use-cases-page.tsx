import { Link } from 'react-router-dom'
import { ArrowRight, Check } from 'lucide-react'
import { Button } from '@/components/ui/button'
import { FinalCTA } from '@/public-site/components/final-cta'
import { PageHero } from '@/public-site/components/page-hero'
import { Section } from '@/public-site/components/section'
import { SectionHeading } from '@/public-site/components/section-heading'
import { PageMeta } from '@/public-site/seo/page-meta'
import { useCases } from '@/public-site/content'
import { cn } from '@/lib/utils'

export function UseCasesPage() {
  return (
    <>
      <PageMeta page="useCases" />
      <PageHero
        eyebrow="Use cases"
        title="One record for the people who have to explain the numbers."
        description="Finance, operations and reconciliation analysts see the same orders, payments and exceptions. The work changes by role; the source of truth does not."
        actions={
          <>
            <Button size="lg" asChild>
              <Link to="/sign-up">
                Get started free
                <ArrowRight className="size-4" aria-hidden />
              </Link>
            </Button>
            <Button size="lg" variant="outline" asChild>
              <Link to="/pricing">View pricing</Link>
            </Button>
          </>
        }
      />

      {useCases.map((useCase, index) => {
        const Icon = useCase.icon
        const reversed = index % 2 === 1

        return (
          <Section key={useCase.id} id={useCase.id} tone={index % 2 === 0 ? 'card' : 'canvas'} bordered>
            <div
              className={cn(
                'grid gap-8 lg:grid-cols-[minmax(0,0.9fr)_minmax(0,1.1fr)] lg:items-center lg:gap-14',
                reversed && 'lg:grid-cols-[minmax(0,1.1fr)_minmax(0,0.9fr)]',
              )}
            >
              <div className={cn(reversed && 'lg:order-2')}>
                <div className="flex size-10 items-center justify-center rounded-md bg-primary/10 text-primary">
                  <Icon className="size-5" aria-hidden />
                </div>
                <p className="mt-5 text-micro-cap uppercase text-muted-foreground">{useCase.role}</p>
                <h2 className="mt-2 font-display text-display-md font-normal text-foreground sm:text-display-lg">
                  {useCase.title}
                </h2>
                <p className="mt-3 text-body-lg leading-7 text-muted-foreground">{useCase.description}</p>
                <p className="mt-4 text-body-md leading-6 text-muted-foreground">{useCase.detail}</p>
              </div>

              <div className={cn(reversed && 'lg:order-1')}>
                <div className="rounded-lg border bg-background p-6 sm:p-8">
                  <p className="text-micro-cap uppercase text-muted-foreground">What changes</p>
                  <ul className="mt-4 space-y-3">
                    {useCase.outcomes.map((outcome) => (
                      <li
                        key={outcome}
                        className="flex gap-3 border-b border-border/70 pb-3 text-body-md leading-6 text-foreground last:border-0 last:pb-0"
                      >
                        <Check className="mt-1 size-4 shrink-0 text-success" aria-hidden />
                        {outcome}
                      </li>
                    ))}
                  </ul>
                </div>
              </div>
            </div>
          </Section>
        )
      })}

      <Section tone="soft" bordered>
        <SectionHeading
          eyebrow="One workspace"
          title="Different jobs, one shared reconciliation record."
          description="The same payment can be a finance close item, an operations follow-up and a reconciliation break. Ledgerline keeps those views attached to one record instead of three exports."
        />
        <div className="mt-8">
          <Button variant="outline" asChild>
            <Link to="/how-it-works">
              See the reconciliation workflow
              <ArrowRight className="size-4" aria-hidden />
            </Link>
          </Button>
        </div>
      </Section>

      <FinalCTA
        title="Bring your payment operations into one view."
        description="Start with the free plan, record your first orders and payments, and work the exceptions from a shared queue."
      />
    </>
  )
}
