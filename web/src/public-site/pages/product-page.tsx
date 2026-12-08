import { Link } from 'react-router-dom'
import { ArrowRight } from 'lucide-react'
import { Button } from '@/components/ui/button'
import { CapabilityList } from '@/public-site/components/capability-list'
import { FinalCTA } from '@/public-site/components/final-cta'
import { ModuleShowcase } from '@/public-site/components/module-showcase'
import { PageHero } from '@/public-site/components/page-hero'
import { ProductShot } from '@/public-site/components/product-shot'
import { Section } from '@/public-site/components/section'
import { SectionHeading } from '@/public-site/components/section-heading'
import { PageMeta } from '@/public-site/seo/page-meta'
import { capabilities, keyCapabilities, productModules } from '@/public-site/content'

export function ProductPage() {
  return (
    <>
      <PageMeta page="product" />
      <PageHero
        align="center"
        eyebrow="Product"
        title="Every payment, order and decision in one place."
        description="Ledgerline connects order expectations to provider payment events, reconciles the two, and puts the exceptions where the team can work them."
        actions={
          <>
            <Button size="lg" asChild>
              <Link to="/sign-up">
                Start free
                <ArrowRight className="size-4" aria-hidden />
              </Link>
            </Button>
            <Button size="lg" variant="outline" asChild>
              <Link to="/how-it-works">See how it works</Link>
            </Button>
          </>
        }
      >
        <ProductShot
          shot="dashboard"
          variant="hero"
          priority
          alt="The Ledgerline reconciliation dashboard showing matched coverage, exceptions and the review queue."
        />
      </PageHero>

      <Section id="product-experience" tone="card" bordered>
        <SectionHeading
          align="center"
          eyebrow="The workspace"
          title="Three surfaces, one reconciliation record."
          description="Each view answers a different question without breaking the link back to the order and provider event."
        />
        <div className="mt-14 space-y-20 lg:mt-20 lg:space-y-28">
          {productModules.map((module, index) => (
            <ModuleShowcase key={module.index} module={module} reversed={index % 2 === 1} />
          ))}
        </div>
      </Section>

      <Section bordered>
        <SectionHeading
          eyebrow="What it covers"
          title="The complete payment record."
          description="Nine capabilities, one shared source of truth. Each one answers a specific question about money that has not lined up."
        />
        <CapabilityList capabilities={capabilities} />
      </Section>

      <Section tone="soft" bordered>
        <SectionHeading
          eyebrow="Under the hood"
          title="The details that keep the numbers honest."
          description="Idempotent ingestion, duplicate protection, a matching cascade and an audit trail are part of the core product."
        />
        <div className="mt-10 grid gap-x-8 gap-y-6 sm:grid-cols-2 lg:grid-cols-3">
          {keyCapabilities.map((capability) => {
            const Icon = capability.icon
            return (
              <div key={capability.title} className="flex gap-3 border-t border-border pt-5">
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
        tone="quiet"
        title="Put every payment on the same record."
        description="Create a workspace, record your first orders and payments, and review the exceptions from one queue."
      />
    </>
  )
}
