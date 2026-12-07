import { Link } from 'react-router-dom'
import { ArrowRight } from 'lucide-react'
import { Button } from '@/components/ui/button'
import { FeatureCard } from '@/public-site/components/feature-card'
import { FinalCTA } from '@/public-site/components/final-cta'
import { PageHero } from '@/public-site/components/page-hero'
import { ProductExperience } from '@/public-site/components/product-experience'
import { ScreenPreview } from '@/public-site/components/screen-preview'
import { Section } from '@/public-site/components/section'
import { SectionHeading } from '@/public-site/components/section-heading'
import { PageMeta } from '@/public-site/seo/page-meta'
import { capabilities, keyCapabilities } from '@/public-site/content'

export function ProductPage() {
  return (
    <>
      <PageMeta page="product" />
      <PageHero
        eyebrow="Product"
        title="Every payment, order and decision in one place."
        description="Ledgerline connects order expectations to provider payment events, reconciles the two, and puts the exceptions where the team can work them."
        actions={
          <>
            <Button size="lg" asChild>
              <Link to="/sign-up">
                Get started free
                <ArrowRight className="size-4" aria-hidden />
              </Link>
            </Button>
            <Button size="lg" variant="outline" asChild>
              <Link to="/how-it-works">See the workflow</Link>
            </Button>
          </>
        }
      >
        <ScreenPreview />
      </PageHero>

      <Section tone="card" bordered>
        <SectionHeading
          eyebrow="What it covers"
          title="The complete payment record."
          description="Nine capabilities, one shared source of truth. Each one exists to answer a specific question about money that has not lined up."
        />
        <div className="mt-10 grid gap-4 lg:grid-cols-3">
          {capabilities.map((capability) => (
            <FeatureCard key={capability.key} capability={capability} variant="full" />
          ))}
        </div>
      </Section>

      <Section id="product-experience" tone="soft" bordered>
        <SectionHeading
          eyebrow="Product experience"
          title="Triage the exception, not the entire ledger."
          description="The workspace is organised around what matched, what did not, and what needs a decision."
        />
        <div className="mt-10">
          <ProductExperience />
        </div>
      </Section>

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

      <FinalCTA
        title="Put every payment on the same record."
        description="Create a workspace, record your first orders and payments, and review the exceptions from one queue."
      />
    </>
  )
}
