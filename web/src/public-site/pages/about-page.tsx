import { Link } from 'react-router-dom'
import { ArrowRight, Check, LockKeyhole, ScrollText, Users } from 'lucide-react'
import { Button } from '@/components/ui/button'
import { Card, CardContent } from '@/components/ui/card'
import { FinalCTA } from '@/public-site/components/final-cta'
import { PageHero } from '@/public-site/components/page-hero'
import { Section } from '@/public-site/components/section'
import { SectionHeading } from '@/public-site/components/section-heading'
import { PageMeta } from '@/public-site/seo/page-meta'
import { aboutPrinciples, useCases } from '@/public-site/content'

const buildPrinciples = [
  {
    title: 'Reliable ingestion',
    description: 'Provider events are stored once and processed consistently, even when a delivery is retried.',
    icon: LockKeyhole,
  },
  {
    title: 'Deterministic matching',
    description: 'The matching cascade is explicit. The same inputs produce the same result and the same recorded reason.',
    icon: ScrollText,
  },
  {
    title: 'Shared accountability',
    description: 'Review, manual matches and exceptions are visible to the team instead of trapped in one person’s spreadsheet.',
    icon: Users,
  },
]

export function AboutPage() {
  return (
    <>
      <PageMeta page="about" />
      <PageHero
        eyebrow="About Ledgerline"
        title="Built for the team that has to explain the numbers."
        description="Ledgerline exists because payment reconciliation is still treated as a spreadsheet problem. It is not. It is a record-keeping and decision problem, and the evidence needs to survive the review."
        actions={
          <>
            <Button size="lg" asChild>
              <Link to="/product">
                See the product
                <ArrowRight className="size-4" aria-hidden />
              </Link>
            </Button>
            <Button size="lg" variant="outline" asChild>
              <Link to="/contact">Talk to us</Link>
            </Button>
          </>
        }
      />

      <Section tone="card" bordered>
        <div className="grid gap-10 lg:grid-cols-[minmax(0,0.85fr)_minmax(0,1.15fr)] lg:gap-16">
          <SectionHeading
            eyebrow="Why we exist"
            title="The reconciliation gap is a trust gap."
            description="When orders and payments stop talking, finance cannot answer simple questions with confidence: which orders are paid, which payments are unexplained, and who decided what."
          />
          <div className="space-y-4 text-body-md leading-7 text-muted-foreground">
            <p>
              Most teams can see money arrive. The harder problem is proving that the money belongs to the
              right order, that a retry did not create a second payment, and that a manual adjustment has a
              reason behind it.
            </p>
            <p>
              Ledgerline treats those questions as product requirements. The order, the provider event, the
              match attempt and the final decision are part of one record. The review queue is where the team
              works; the audit trail is how the work survives.
            </p>
            <p>
              This build is focused on the reconciliation workflow and uses simulated provider integrations.
              It is a working product surface, not a claim that moving money is a solved detail.
            </p>
          </div>
        </div>
      </Section>

      <Section bordered>
        <SectionHeading
          eyebrow="Principles"
          title="What we optimize for."
          description="These are product principles, not slogans. They decide what gets built and what gets rejected."
        />
        <div className="mt-10 grid gap-4 md:grid-cols-2 lg:grid-cols-3">
          {aboutPrinciples.map((principle) => {
            const Icon = principle.icon
            return (
              <Card key={principle.title} className="gap-0 py-0">
                <CardContent className="p-6 sm:p-8">
                  <Icon className="size-5 text-primary" aria-hidden />
                  <h3 className="mt-4 font-sans text-heading-md text-foreground">{principle.title}</h3>
                  <p className="mt-2 text-body-md leading-6 text-muted-foreground">{principle.description}</p>
                </CardContent>
              </Card>
            )
          })}
        </div>
      </Section>

      <Section tone="soft" bordered>
        <SectionHeading
          eyebrow="How we build"
          title="Boring where it matters."
          description="Payment records should not be clever. They should be complete, explainable and safe to review later."
        />
        <div className="mt-10 grid gap-x-8 gap-y-6 md:grid-cols-2 lg:grid-cols-3">
          {buildPrinciples.map((principle, index) => {
            const Icon = principle.icon
            return (
              <div key={principle.title} className="border-t pt-5">
                <div className="flex items-center justify-between">
                  <Icon className="size-4 text-primary" aria-hidden />
                  <span className="text-caption tabular-nums text-muted-foreground">0{index + 1}</span>
                </div>
                <h3 className="mt-4 font-sans text-heading-md text-foreground">{principle.title}</h3>
                <p className="mt-2 text-body-md leading-6 text-muted-foreground">{principle.description}</p>
              </div>
            )
          })}
        </div>
      </Section>

      <Section tone="card" bordered>
        <SectionHeading
          eyebrow="Who it is for"
          title="One workspace, three points of view."
          description="The same reconciliation record supports the close, the customer follow-up and the exception review."
        />
        <div className="mt-10 grid gap-4 md:grid-cols-2 lg:grid-cols-3">
          {useCases.map((useCase) => (
            <div key={useCase.id} className="rounded-lg border bg-background p-6 sm:p-7">
              <p className="text-micro-cap uppercase text-muted-foreground">{useCase.role}</p>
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
            </div>
          ))}
        </div>
      </Section>

      <FinalCTA
        tone="quiet"
        title="Reconciliation should be explainable."
        description="If that is the standard your team is held to, Ledgerline is built for the same one."
      />
    </>
  )
}
