import { Link } from 'react-router-dom'
import { ArrowRight, Check, GitCompareArrows } from 'lucide-react'
import { BrandMark } from '@/components/brand/brand-mark'
import { Button } from '@/components/ui/button'
import { FAQAccordion } from '@/public-site/components/faq-accordion'
import { FinalCTA } from '@/public-site/components/final-cta'
import { ModuleShowcase } from '@/public-site/components/module-showcase'
import { ProductShot } from '@/public-site/components/product-shot'
import { ProofList } from '@/public-site/components/proof-list'
import { PublicContainer } from '@/public-site/components/public-container'
import { RoleTabs } from '@/public-site/components/role-tabs'
import { Section } from '@/public-site/components/section'
import { SectionHeading } from '@/public-site/components/section-heading'
import { TrustPanel } from '@/public-site/components/trust-panel'
import { PageMeta } from '@/public-site/seo/page-meta'
import { faqs, keyCapabilities, problems, productModules, steps } from '@/public-site/content'

const workflowPhases = [
  {
    label: '01',
    title: 'Bring the record in',
    description: 'Orders define what should arrive. Provider events capture what did.',
    items: [steps[0].title, steps[1].title, steps[2].title],
  },
  {
    label: '02',
    title: 'Test every match',
    description: 'Each payment is compared against candidate orders using the rules you enable.',
    items: [steps[3].title, steps[4].title],
  },
  {
    label: '03',
    title: 'Work what is left',
    description: 'Exceptions move to the review queue with their evidence intact.',
    items: [steps[5].title],
  },
]

const trustPoints = keyCapabilities.slice(0, 3).map((capability) => ({
  title: capability.title,
  description: capability.description,
  icon: capability.icon,
}))

export function HomePage() {
  return (
    <>
      <PageMeta page="home" />
      <Hero />
      <ProblemSection />
      <ModuleSection />
      <Workflow />
      <RoleSection />
      <TrustBand />
      <PricingTeaser />
      <FaqSection />
      <FinalCTA tone="quiet" />
    </>
  )
}

function Hero() {
  return (
    <section className="relative overflow-hidden border-b border-border/70 bg-background">
      <div
        aria-hidden
        className="pointer-events-none absolute left-1/2 top-0 h-[28rem] w-[52rem] -translate-x-1/2 rounded-full bg-primary/5 blur-3xl"
      />
      <PublicContainer className="relative py-14 sm:py-20 lg:py-24">
        <div className="mx-auto max-w-4xl text-center">
          <div className="flex justify-center">
            <BrandMark subtitle={false} />
          </div>
          <h1 className="mt-8 font-display text-display-hero text-foreground sm:text-display-xxl lg:text-display-xxxl">
            Know what every payment is — and where it stands.
          </h1>
          <p className="mx-auto mt-6 max-w-2xl text-body-lg leading-7 text-muted-foreground">
            Ledgerline records orders and provider payment events, reconciles them against each other, and
            gives finance one review queue for the payments that do not line up.
          </p>
          <div className="mt-8 flex flex-col items-center justify-center gap-4 sm:flex-row">
            <Button size="lg" asChild>
              <Link to="/sign-up">
                Start free
                <ArrowRight className="size-4" aria-hidden />
              </Link>
            </Button>
            <Link
              to="/how-it-works"
              className="inline-flex items-center gap-2 rounded-md px-2 py-1 text-body-md font-medium text-foreground underline-offset-4 hover:text-link hover:underline focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring/60"
            >
              See how it works
              <ArrowRight className="size-4" aria-hidden />
            </Link>
          </div>
        </div>

        <div className="mx-auto mt-12 max-w-6xl sm:mt-16">
          <ProductShot
            shot="dashboard"
            variant="hero"
            mobile
            priority
            alt="The Ledgerline reconciliation dashboard showing matched payments, unmatched exceptions and a review queue."
          />
        </div>
      </PublicContainer>
    </section>
  )
}

function ProblemSection() {
  return (
    <Section tone="card" bordered>
      <ProofList
        eyebrow="Why reconciliation breaks"
        title="Orders and payments stop telling the same story."
        description="Every provider names the same transaction differently. Retries create duplicates. Spreadsheets hide the gap until month-end."
        items={problems}
      />
    </Section>
  )
}

function ModuleSection() {
  return (
    <Section bordered>
      <SectionHeading
        align="center"
        eyebrow="The product"
        title="One workspace, built around the questions finance asks."
        description="Capture the payment, reconcile it against the order, and give every break a recorded decision."
        action={
          <Button variant="outline" asChild>
            <Link to="/product">
              See the product
              <ArrowRight className="size-4" aria-hidden />
            </Link>
          </Button>
        }
      />
      <div className="mt-16 space-y-20 lg:mt-24 lg:space-y-32">
        {productModules.map((module, index) => (
          <ModuleShowcase key={module.index} module={module} reversed={index % 2 === 1} />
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
              See how it works
              <ArrowRight className="size-4" aria-hidden />
            </Link>
          </Button>
        }
      />
      <div className="mt-10 grid gap-8 lg:grid-cols-3 lg:gap-6">
        {workflowPhases.map((phase) => (
          <div key={phase.label} className="border-t border-border pt-6">
            <div className="flex items-center justify-between gap-4">
              <span className="font-display text-display-md leading-none text-primary/70">{phase.label}</span>
              <GitCompareArrows className="size-4 text-muted-foreground" aria-hidden />
            </div>
            <h3 className="mt-5 font-sans text-heading-lg text-foreground">{phase.title}</h3>
            <p className="mt-2 text-body-md leading-6 text-muted-foreground">{phase.description}</p>
            <ul className="mt-5 space-y-2">
              {phase.items.map((item) => (
                <li key={item} className="flex gap-2 text-caption leading-5 text-muted-foreground">
                  <Check className="mt-0.5 size-3.5 shrink-0 text-success" aria-hidden />
                  {item}
                </li>
              ))}
            </ul>
          </div>
        ))}
      </div>
    </Section>
  )
}

function RoleSection() {
  return (
    <Section tone="card" bordered>
      <SectionHeading
        align="center"
        eyebrow="Use cases"
        title="One record, three points of view."
        description="Finance, operations and reconciliation analysts work from the same orders, payments and exceptions."
        action={
          <Button variant="outline" asChild>
            <Link to="/use-cases">
              Explore use cases
              <ArrowRight className="size-4" aria-hidden />
            </Link>
          </Button>
        }
      />
      <div className="mt-10">
        <RoleTabs />
      </div>
    </Section>
  )
}

function TrustBand() {
  return (
    <Section tone="dark">
      <TrustPanel
        eyebrow="Built for review"
        title="Reconciliation you can defend after the fact."
        description="The record keeps the evidence: the event, the rule, the outcome and the person who decided."
        points={trustPoints}
      />
    </Section>
  )
}

function PricingTeaser() {
  return (
    <Section bordered>
      <div className="mx-auto max-w-2xl text-center">
        <p className="flex items-center justify-center gap-2 text-caption font-medium text-muted-foreground">
          <span className="h-px w-5 bg-primary" aria-hidden />
          Pricing
        </p>
        <h2 className="mt-4 font-display text-display-lg text-foreground sm:text-display-xl">
          Start free. Move up when volume does.
        </h2>
        <p className="mx-auto mt-4 max-w-xl text-body-lg leading-7 text-muted-foreground">
          Every plan includes the reconciliation core. Limits and features come from the live plan catalogue.
        </p>
        <div className="mt-8 flex flex-col items-center justify-center gap-3 sm:flex-row">
          <Button size="lg" asChild>
            <Link to="/pricing">
              View pricing
              <ArrowRight className="size-4" aria-hidden />
            </Link>
          </Button>
          <Button size="lg" variant="outline" asChild>
            <Link to="/sign-up">Start free</Link>
          </Button>
        </div>
      </div>
    </Section>
  )
}

function FaqSection() {
  return (
    <Section id="faq" tone="soft" bordered>
      <div className="grid gap-10 lg:grid-cols-[minmax(0,0.8fr)_minmax(0,1.2fr)]">
        <div>
          <p className="flex items-center gap-2 text-caption font-medium text-muted-foreground">
            <span className="h-px w-5 bg-primary" aria-hidden />
            Common questions
          </p>
          <h2 className="mt-3 max-w-md font-display text-display-lg text-foreground sm:text-display-xl">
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
