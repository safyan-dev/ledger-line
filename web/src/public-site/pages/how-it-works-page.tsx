import { Link } from 'react-router-dom'
import { ArrowRight, Check, CircleAlert, Clock, GitCompareArrows, ShieldCheck } from 'lucide-react'
import { Button } from '@/components/ui/button'
import { Card, CardContent } from '@/components/ui/card'
import { FinalCTA } from '@/public-site/components/final-cta'
import { PageHero } from '@/public-site/components/page-hero'
import { ProductShot } from '@/public-site/components/product-shot'
import { Section } from '@/public-site/components/section'
import { SectionHeading } from '@/public-site/components/section-heading'
import { PageMeta } from '@/public-site/seo/page-meta'
import { steps } from '@/public-site/content'

const outcomes = [
  {
    label: 'Matched',
    description: 'The payment and order align. The allocation is recorded against the order.',
    tone: 'text-success',
    dot: 'bg-success',
  },
  {
    label: 'Partially matched',
    description: 'Some of the payment is allocated and the remaining amount stays visible.',
    tone: 'text-success',
    dot: 'bg-success',
  },
  {
    label: 'Mismatched',
    description: 'The payment and order differ in a way the matching rules cannot resolve.',
    tone: 'text-destructive',
    dot: 'bg-destructive',
  },
  {
    label: 'Overpaid',
    description: 'The provider amount is higher than the order expectation and needs review.',
    tone: 'text-accent-amber',
    dot: 'bg-accent-amber',
  },
  {
    label: 'Ambiguous',
    description: 'More than one candidate order fits. The record waits for a human decision.',
    tone: 'text-warning',
    dot: 'bg-warning',
  },
  {
    label: 'Awaiting cut-off',
    description: 'A payment arrived without a matching order and is held for a later recheck.',
    tone: 'text-muted-foreground',
    dot: 'bg-muted-foreground',
  },
  {
    label: 'Unmatched',
    description: 'No candidate order was found. The payment stays visible in the review queue.',
    tone: 'text-muted-foreground',
    dot: 'bg-muted-foreground',
  },
]

const reviewSteps = [
  {
    title: 'Open the break',
    description: 'Inspect the payment, the candidate order and the reason the automatic rules did not decide.',
    icon: CircleAlert,
  },
  {
    title: 'Resolve with a record',
    description: 'Record a manual match or a refund. The actor, timestamp and reason stay attached.',
    icon: GitCompareArrows,
  },
  {
    title: 'Keep the trail',
    description: 'The decision becomes part of the reconciliation and audit history for later review.',
    icon: ShieldCheck,
  },
]

export function HowItWorksPage() {
  return (
    <>
      <PageMeta page="howItWorks" />
      <PageHero
        align="center"
        eyebrow="How it works"
        title="From order to a decision finance can defend."
        description="Reconciliation is a pipeline. Every stage produces a record, and every record can be traced back to the order and provider event that created it."
        actions={
          <>
            <Button size="lg" asChild>
              <Link to="/sign-up">
                Start free
                <ArrowRight className="size-4" aria-hidden />
              </Link>
            </Button>
            <Button size="lg" variant="outline" asChild>
              <Link to="/product">See the product</Link>
            </Button>
          </>
        }
      >
        <ProductShot
          shot="reconciliation"
          variant="hero"
          priority
          alt="Ledgerline reconciliation results showing expected and actual amounts, outcomes and matching rules."
        />
      </PageHero>

      <Section tone="card" bordered>
        <SectionHeading
          eyebrow="The pipeline"
          title="Six stages, each with its own record."
          description="Nothing is inferred silently. The order, the provider event, the match attempt and the final decision all stay linked."
        />
        <ol className="mt-10 grid gap-x-8 gap-y-8 sm:grid-cols-2 lg:grid-cols-3">
          {steps.map((step, index) => (
            <li key={step.title} className="border-t border-border pt-5">
              <div className="flex items-center gap-3">
                <span className="flex size-8 shrink-0 items-center justify-center rounded-full bg-background text-caption font-semibold text-link">
                  {index + 1}
                </span>
                <span className="h-px flex-1 bg-border" aria-hidden />
              </div>
              <h3 className="mt-4 font-sans text-heading-md text-foreground">{step.title}</h3>
              <p className="mt-2 text-body-md leading-6 text-muted-foreground">{step.description}</p>
            </li>
          ))}
        </ol>
      </Section>

      <Section bordered>
        <SectionHeading
          eyebrow="Outcomes"
          title="Every comparison ends in a named state."
          description="The outcome tells the team what happened. The reason tells them why. Neither is left to memory."
        />
        <div className="mt-10 grid gap-x-8 gap-y-4 sm:grid-cols-2 lg:grid-cols-3">
          {outcomes.map((outcome) => (
            <div key={outcome.label} className="border-t pt-4">
              <p className="flex items-center gap-2 font-sans text-heading-sm text-foreground">
                <span className={`size-2 rounded-full ${outcome.dot}`} aria-hidden />
                <span className={outcome.tone}>{outcome.label}</span>
              </p>
              <p className="mt-1.5 text-body-md leading-6 text-muted-foreground">{outcome.description}</p>
            </div>
          ))}
        </div>
      </Section>

      <Section tone="soft" bordered>
        <SectionHeading
          eyebrow="After a break"
          title="Resolve the exception without losing the story."
          description="The review queue is the working surface. The audit trail is the memory behind it."
        />
        <div className="mt-10 grid gap-4 lg:grid-cols-3">
          {reviewSteps.map((step) => {
            const Icon = step.icon
            return (
              <Card key={step.title} className="gap-0 bg-background py-0">
                <CardContent className="p-6">
                  <Icon className="size-5 text-primary" aria-hidden />
                  <h3 className="mt-4 font-sans text-heading-md text-foreground">{step.title}</h3>
                  <p className="mt-2 text-body-md leading-6 text-muted-foreground">{step.description}</p>
                </CardContent>
              </Card>
            )
          })}
        </div>
      </Section>

      <Section tone="card" bordered>
        <div className="grid gap-8 lg:grid-cols-[minmax(0,0.8fr)_minmax(0,1.2fr)] lg:items-center">
          <div>
            <p className="flex items-center gap-2 text-caption font-medium text-muted-foreground">
              <Clock className="size-3.5" aria-hidden />
              Scope
            </p>
            <h2 className="mt-3 font-display text-display-md font-normal text-foreground sm:text-display-lg">
              What Ledgerline does not do.
            </h2>
          </div>
          <ul className="space-y-3">
            {[
              'It does not process card payments or move money.',
              'It does not connect to a live provider account in this build.',
              'It does not replace your accounting system or erase the need for review.',
            ].map((item) => (
              <li key={item} className="flex gap-3 text-body-md leading-6 text-muted-foreground">
                <Check className="mt-1 size-4 shrink-0 text-success" aria-hidden />
                {item}
              </li>
            ))}
          </ul>
        </div>
      </Section>

      <FinalCTA
        tone="quiet"
        title="See the workflow with your own orders."
        description="Create a workspace, add a first order and payment, and follow the reconciliation record from start to decision."
      />
    </>
  )
}
