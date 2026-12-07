import { Link } from 'react-router-dom'
import { ArrowRight, Check, Sparkles } from 'lucide-react'
import { Button } from '@/components/ui/button'
import { Card, CardContent } from '@/components/ui/card'
import { PublicContainer } from '@/public-site/components/public-container'
import { FAQAccordion } from '@/public-site/components/faq-accordion'
import { FeatureCard } from '@/public-site/components/feature-card'
import { FinalCTA } from '@/public-site/components/final-cta'
import { PricingPlans } from '@/public-site/components/pricing-plans'
import { ProductExperience } from '@/public-site/components/product-experience'
import { ReconciliationDiagram } from '@/public-site/components/reconciliation-diagram'
import { ScrollReveal } from '@/public-site/components/scroll-reveal'
import { ScreenPreview } from '@/public-site/components/screen-preview'
import { Section } from '@/public-site/components/section'
import { SectionHeading } from '@/public-site/components/section-heading'
import { PageMeta } from '@/public-site/seo/page-meta'
import {
  capabilities,
  capabilityHighlights,
  faqs,
  keyCapabilities,
  problems,
  steps,
  useCases,
  valuePoints,
} from '@/public-site/content'

export function HomePage() {
  return (
    <>
      <PageMeta page="home" />
      <Hero />
      <ValueStrip />
      <ProblemSection />
      <ProductOverview />
      <Workflow />
      <UseCaseSection />
      <KeyCapabilitySection />
      <ExperienceSection />
      <PricingSection />
      <FaqSection />
      <FinalCTA />
    </>
  )
}

function Hero() {
  return (
    <section className="relative overflow-hidden border-b border-border/70 bg-background">
      <div
        aria-hidden
        className="pointer-events-none absolute -right-32 -top-32 size-[36rem] rounded-full bg-primary/5 blur-3xl"
      />
      <PublicContainer className="relative grid gap-12 py-14 sm:py-20 lg:grid-cols-[minmax(0,1fr)_minmax(0,1.02fr)] lg:items-center lg:gap-16 lg:py-24">
        <div className="max-w-xl min-w-0">
          <p className="inline-flex items-center gap-2 rounded-full border border-border bg-card px-3 py-1 text-micro-cap uppercase text-muted-foreground">
            <span className="size-1.5 rounded-full bg-primary" aria-hidden />
            Payment reconciliation
          </p>

          <h1 className="mt-6 font-display text-[2.6rem] font-normal leading-[1.06] tracking-[-0.025em] text-foreground sm:text-display-xl lg:text-display-xxl">
            Know what every payment is — and where it stands.
          </h1>

          <p className="mt-5 max-w-lg text-body-lg leading-7 text-muted-foreground">
            Ledgerline records orders and provider payment events, reconciles them against each other, and
            gives finance one review queue for the payments that do not line up.
          </p>

          <div className="mt-8 flex flex-col gap-3 sm:flex-row">
            <Button size="lg" asChild>
              <Link to="/sign-up">
                Get started free
                <ArrowRight className="size-4" aria-hidden />
              </Link>
            </Button>
            <Button size="lg" variant="outline" asChild>
              <Link to="/how-it-works">See how it works</Link>
            </Button>
          </div>

          <ul className="mt-8 flex flex-wrap gap-x-6 gap-y-3">
            {capabilityHighlights.map((highlight) => (
              <li key={highlight.label} className="flex items-center gap-2 text-caption text-muted-foreground">
                <highlight.icon className="size-4 text-primary" aria-hidden />
                {highlight.label}
              </li>
            ))}
          </ul>
        </div>

        <div className="min-w-0">
          <ScreenPreview />
        </div>
      </PublicContainer>
    </section>
  )
}

function ValueStrip() {
  return (
    <section className="border-b border-border/70 bg-muted">
      <PublicContainer className="grid gap-6 py-8 sm:grid-cols-2 lg:grid-cols-4 lg:gap-8 lg:py-10">
        {valuePoints.map((point) => (
          <div key={point.title} className="flex gap-3">
            <span className="mt-0.5 flex size-5 shrink-0 items-center justify-center rounded-full bg-success/10 text-success">
              <Check className="size-3.5" aria-hidden />
            </span>
            <div>
              <p className="text-body-md font-medium text-foreground">{point.title}</p>
              <p className="mt-1 text-caption leading-5 text-muted-foreground">{point.description}</p>
            </div>
          </div>
        ))}
      </PublicContainer>
    </section>
  )
}

function ProblemSection() {
  return (
    <Section tone="card" bordered>
      <SectionHeading
        eyebrow="Why reconciliation breaks"
        title="Orders and payments stop telling the same story."
        description="Every provider names the same transaction differently. Retries create duplicates. Spreadsheets hide the gap until month-end."
      />
      <div className="mt-10 grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
        {problems.map((problem, index) => (
          <div key={problem.title} className="rounded-lg border bg-background p-5">
            <span className="text-caption font-medium tabular-nums text-muted-foreground">
              0{index + 1}
            </span>
            <h3 className="mt-3 font-sans text-heading-sm text-foreground">{problem.title}</h3>
            <p className="mt-2 text-body-md leading-6 text-muted-foreground">{problem.description}</p>
          </div>
        ))}
      </div>
    </Section>
  )
}

function ProductOverview() {
  return (
    <Section bordered>
      <SectionHeading
        eyebrow="Product"
        title="One workspace for the whole payment lifecycle."
        description="Each capability answers a question finance asks when money does not line up."
        action={
          <Button variant="outline" asChild>
            <Link to="/product">
              Explore the product
              <ArrowRight className="size-4" aria-hidden />
            </Link>
          </Button>
        }
      />
      <div className="mt-10 grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
        {capabilities.slice(0, 6).map((capability) => (
          <FeatureCard key={capability.key} capability={capability} />
        ))}
      </div>
    </Section>
  )
}

function Workflow() {
  return (
    <Section tone="soft" bordered>
      <SectionHeading
        eyebrow="How it works"
        title="From order to a decision finance can defend."
        description="Reconciliation is a pipeline, not a spreadsheet. Every stage leaves a record."
        action={
          <Button variant="outline" asChild>
            <Link to="/how-it-works">
              Walk through the workflow
              <ArrowRight className="size-4" aria-hidden />
            </Link>
          </Button>
        }
      />
      <div className="mt-10 grid gap-8 lg:grid-cols-[minmax(0,0.9fr)_minmax(0,1.1fr)] lg:items-start">
        <ol className="space-y-4">
          {steps.map((step, index) => (
            <li key={step.title} className="flex gap-4">
              <span className="flex size-7 shrink-0 items-center justify-center rounded-full border bg-background text-xs font-semibold text-link">
                {index + 1}
              </span>
              <div>
                <h3 className="font-sans text-heading-sm text-foreground">{step.title}</h3>
                <p className="mt-1 text-body-md leading-6 text-muted-foreground">{step.description}</p>
              </div>
            </li>
          ))}
        </ol>

        <div className="rounded-lg border bg-background p-4 sm:p-6">
          <ReconciliationDiagram className="h-auto w-full" />
          <p className="mt-4 text-center text-caption text-muted-foreground">
            Every comparison produces a recorded outcome and the strategy that produced it.
          </p>
        </div>
      </div>
    </Section>
  )
}

function UseCaseSection() {
  return (
    <Section tone="card" bordered>
      <SectionHeading
        eyebrow="Use cases"
        title="Built for the people who have to explain the numbers."
        description="Finance, operations and reconciliation analysts work from the same records and the same exceptions."
        action={
          <Button variant="outline" asChild>
            <Link to="/use-cases">
              See all use cases
              <ArrowRight className="size-4" aria-hidden />
            </Link>
          </Button>
        }
      />
      <div className="mt-10 grid gap-4 lg:grid-cols-3">
        {useCases.map((useCase, index) => {
          const Icon = useCase.icon
          return (
            <ScrollReveal key={useCase.id} delay={index * 70} className="h-full">
              <Card className="h-full gap-0 bg-background py-0">
                <CardContent className="flex h-full flex-col p-6">
                  <div className="flex size-9 items-center justify-center rounded-md bg-primary/10 text-primary">
                    <Icon className="size-[18px]" aria-hidden />
                  </div>
                  <p className="mt-4 text-micro-cap uppercase text-muted-foreground">{useCase.role}</p>
                  <h3 className="mt-2 font-sans text-heading-md text-foreground">{useCase.title}</h3>
                  <p className="mt-2 text-body-md leading-6 text-muted-foreground">{useCase.description}</p>
                  <ul className="mt-4 space-y-1.5 text-caption text-muted-foreground">
                    {useCase.outcomes.map((outcome) => (
                      <li key={outcome} className="flex gap-2">
                        <Check className="mt-0.5 size-3.5 shrink-0 text-success" aria-hidden />
                        {outcome}
                      </li>
                    ))}
                  </ul>
                </CardContent>
              </Card>
            </ScrollReveal>
          )
        })}
      </div>
    </Section>
  )
}

function KeyCapabilitySection() {
  return (
    <Section bordered>
      <SectionHeading
        eyebrow="Under the hood"
        title="The details that keep the numbers honest."
        description="Idempotent ingestion, duplicate protection, a matching cascade and an audit trail are part of the core product."
      />
      <div className="mt-10 grid gap-x-8 gap-y-6 sm:grid-cols-2 lg:grid-cols-3">
        {keyCapabilities.map((capability) => {
          const Icon = capability.icon
          return (
            <div key={capability.title} className="flex gap-3 border-t pt-5">
              <Icon className="mt-0.5 size-4 shrink-0 text-primary" aria-hidden />
              <div>
                <h3 className="font-sans text-heading-sm text-foreground">{capability.title}</h3>
                <p className="mt-1 text-body-md leading-6 text-muted-foreground">{capability.description}</p>
              </div>
            </div>
          )
        })}
      </div>
    </Section>
  )
}

function ExperienceSection() {
  return (
    <Section tone="soft" bordered>
      <SectionHeading
        eyebrow="Product experience"
        title="Triage the exception, not the entire ledger."
        description="The workspace is organised around the questions that matter: what matched, what did not, and what needs a decision."
      />
      <ScrollReveal className="mt-10">
        <ProductExperience />
      </ScrollReveal>
    </Section>
  )
}

function PricingSection() {
  return (
    <Section bordered>
      <PricingPlans />
    </Section>
  )
}

function FaqSection() {
  return (
    <Section id="faq" tone="card" bordered>
      <div className="grid gap-10 lg:grid-cols-[minmax(0,0.8fr)_minmax(0,1.2fr)]">
        <div>
          <p className="inline-flex items-center gap-2 rounded-full border border-border bg-background px-3 py-1 text-micro-cap uppercase text-muted-foreground">
            <Sparkles className="size-3 text-primary" aria-hidden />
            Common questions
          </p>
          <h2 className="mt-3 font-display text-display-md font-normal text-foreground sm:text-display-lg">
            The short answers.
          </h2>
          <p className="mt-3 max-w-sm text-body-md leading-6 text-muted-foreground">
            Still deciding whether Ledgerline fits your workflow?
          </p>
          <Button className="mt-5" variant="outline" asChild>
            <Link to="/contact">
              Talk to us
              <ArrowRight className="size-4" aria-hidden />
            </Link>
          </Button>
        </div>
        <FAQAccordion items={faqs} />
      </div>
    </Section>
  )
}
