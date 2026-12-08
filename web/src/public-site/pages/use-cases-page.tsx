import { Link } from 'react-router-dom'
import { ArrowRight, Check } from 'lucide-react'
import { Button } from '@/components/ui/button'
import { FinalCTA } from '@/public-site/components/final-cta'
import { PageHero } from '@/public-site/components/page-hero'
import { RoleTabs } from '@/public-site/components/role-tabs'
import { Section } from '@/public-site/components/section'
import { SectionHeading } from '@/public-site/components/section-heading'
import { PageMeta } from '@/public-site/seo/page-meta'
import { useCases } from '@/public-site/content'

export function UseCasesPage() {
  return (
    <>
      <PageMeta page="useCases" />
      <PageHero
        align="center"
        eyebrow="Use cases"
        title="One record for the people who have to explain the numbers."
        description="Finance, operations and reconciliation analysts see the same orders, payments and exceptions. The work changes by role; the source of truth does not."
        actions={
          <>
            <Button size="lg" asChild>
              <Link to="/sign-up">
                Start free
                <ArrowRight className="size-4" aria-hidden />
              </Link>
            </Button>
            <Button size="lg" variant="outline" asChild>
              <Link to="/pricing">View pricing</Link>
            </Button>
          </>
        }
      />

      <Section tone="card" bordered>
        <SectionHeading
          align="center"
          eyebrow="Choose your view"
          title="Start with the job you own."
          description="Each role gets the same underlying records, arranged around the decision they need to make."
        />
        <div className="mt-10">
          <RoleTabs />
        </div>
      </Section>

      <Section bordered>
        <SectionHeading
          eyebrow="One workspace"
          title="Different jobs, one shared reconciliation record."
          description="The same payment can be a finance close item, an operations follow-up and a reconciliation break. Ledgerline keeps those views attached to one record instead of three exports."
        />
        <div className="mt-10 grid gap-8 md:grid-cols-3">
          {useCases.map((useCase, index) => {
            const Icon = useCase.icon
            return (
              <div key={useCase.id} className="border-t border-border pt-6">
                <div className="flex items-center justify-between gap-4">
                  <Icon className="size-4 text-primary" aria-hidden />
                  <span className="text-caption tabular-nums text-muted-foreground">0{index + 1}</span>
                </div>
                <p className="mt-4 text-micro-cap uppercase text-muted-foreground">{useCase.role}</p>
                <h3 className="mt-2 font-sans text-heading-md text-foreground">{useCase.title}</h3>
                <ul className="mt-4 space-y-2 text-caption leading-5 text-muted-foreground">
                  {useCase.outcomes.map((outcome) => (
                    <li key={outcome} className="flex gap-2">
                      <Check className="mt-0.5 size-3.5 shrink-0 text-success" aria-hidden />
                      {outcome}
                    </li>
                  ))}
                </ul>
              </div>
            )
          })}
        </div>
        <div className="mt-10">
          <Button variant="outline" asChild>
            <Link to="/how-it-works">
              See the reconciliation workflow
              <ArrowRight className="size-4" aria-hidden />
            </Link>
          </Button>
        </div>
      </Section>

      <FinalCTA
        tone="quiet"
        title="Bring your payment operations into one view."
        description="Start free, record your first orders and payments, and work the exceptions from a shared queue."
      />
    </>
  )
}
