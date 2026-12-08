import { Link } from 'react-router-dom'
import { ArrowRight } from 'lucide-react'
import { Button } from '@/components/ui/button'
import { FAQAccordion } from '@/public-site/components/faq-accordion'
import { FinalCTA } from '@/public-site/components/final-cta'
import { PageHero } from '@/public-site/components/page-hero'
import { PricingPlans } from '@/public-site/components/pricing-plans'
import { Section } from '@/public-site/components/section'
import { SectionHeading } from '@/public-site/components/section-heading'
import { PageMeta } from '@/public-site/seo/page-meta'

const pricingFaqs = [
  {
    question: 'Can I start on the free plan?',
    answer:
      'Yes. The Free plan is designed as a starting point: create a workspace, record orders and payments, and use the reconciliation core before moving to a higher tier.',
  },
  {
    question: 'Can I change plans later?',
    answer: 'Yes. You can change plans later in workspace settings as your payment volume and team grow.',
  },
  {
    question: 'Does every plan include reconciliation?',
    answer:
      'Every plan includes the reconciliation core. Higher tiers raise usage limits, history and controls rather than removing the workflow that makes Ledgerline useful.',
  },
  {
    question: 'Which payment providers are supported?',
    answer:
      'The current implementation uses simulated provider integrations: a mock provider and a Stripe-shaped adapter. Ledgerline does not connect to a live payment provider account or move money in this build.',
  },
  {
    question: 'Does Ledgerline process actual payments?',
    answer:
      'No. Ledgerline records and reconciles payment events. It does not process card payments, hold funds or move money. Provider integrations in this build are simulated.',
  },
]

export function PricingPage() {
  return (
    <>
      <PageMeta page="pricing" />
      <PageHero
        eyebrow="Pricing"
        title="Plans that scale with payment volume."
        description="Compare the current plans and usage limits, then choose the tier that fits your operation. The plan catalogue is the source of truth."
        actions={
          <>
            <Button size="lg" asChild>
              <Link to="/sign-up">
                Start free
                <ArrowRight className="size-4" aria-hidden />
              </Link>
            </Button>
            <Button size="lg" variant="outline" asChild>
              <Link to="/contact">Ask about a plan</Link>
            </Button>
          </>
        }
      />

      <Section tone="card" bordered>
        <PricingPlans variant="full" showHeading={false} />
        <p className="mt-6 text-caption text-muted-foreground">
          Plans, prices and limits are loaded from the live plan catalogue. In this build, paid tiers
          activate as simulated subscriptions; no payment is collected.
        </p>
      </Section>

      <Section tone="soft" bordered>
        <SectionHeading
          eyebrow="Every plan"
          title="The reconciliation core is always included."
          description="You do not need a higher tier to record a payment, match it to an order or review an exception."
        />
        <ul className="mt-8 grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
          {[
            'Order and payment records',
            'Provider event ingestion',
            'Deterministic matching',
            'Exception review',
          ].map((item) => (
            <li key={item} className="rounded-lg border bg-background px-4 py-3 text-body-md text-foreground">
              {item}
            </li>
          ))}
        </ul>
      </Section>

      <Section bordered>
        <div className="grid gap-10 lg:grid-cols-[minmax(0,0.8fr)_minmax(0,1.2fr)]">
          <SectionHeading
            eyebrow="Pricing questions"
            title="The details before you choose."
            description="If your question is not here, the team can help with plan limits, provider shapes or workspace setup."
            action={
              <Button variant="outline" asChild>
                <Link to="/contact">Contact us</Link>
              </Button>
            }
          />
          <FAQAccordion items={pricingFaqs} />
        </div>
      </Section>

      <FinalCTA
        tone="quiet"
        title="Start with the plan that fits today."
        description="Create your workspace, record a first order and payment, and move up when the volume does."
      />
    </>
  )
}
