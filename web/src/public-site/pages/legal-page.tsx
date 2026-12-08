import { Link } from 'react-router-dom'
import { PageHero } from '@/public-site/components/page-hero'
import { Section } from '@/public-site/components/section'
import { PageMeta } from '@/public-site/seo/page-meta'
import type { PublicPageKey } from '@/public-site/seo/site'

export type LegalSection = {
  title: string
  paragraphs: string[]
}

export function LegalPage({
  page,
  eyebrow,
  title,
  updated,
  sections,
}: {
  page: Extract<PublicPageKey, 'privacy' | 'terms'>
  eyebrow: string
  title: string
  updated: string
  sections: LegalSection[]
}) {
  return (
    <>
      <PageMeta page={page} />
      <PageHero
        eyebrow={eyebrow}
        title={title}
        description={`Last updated ${updated}. This is placeholder copy for the current build and is not final legal advice.`}
      />

      <Section tone="card" bordered>
        <div className="grid gap-10 lg:grid-cols-[minmax(0,0.35fr)_minmax(0,0.65fr)] lg:gap-16">
          <nav aria-label="On this page" className="hidden lg:block">
            <p className="text-micro-cap uppercase text-muted-foreground">On this page</p>
            <ol className="mt-4 space-y-2 text-caption">
              {sections.map((section, index) => (
                <li key={section.title}>
                  <a
                    href={`#legal-${index + 1}`}
                    className="text-muted-foreground transition-colors hover:text-foreground"
                  >
                    {section.title}
                  </a>
                </li>
              ))}
            </ol>
          </nav>

          <div className="max-w-3xl space-y-10">
            <div className="rounded-lg border bg-muted p-4 text-body-md leading-6 text-muted-foreground">
              This page is a placeholder. It describes the product in general terms but is not a substitute
              for a reviewed privacy policy or terms of service.
            </div>

            {sections.map((section, index) => (
              <section key={section.title} id={`legal-${index + 1}`} aria-labelledby={`legal-heading-${index + 1}`}>
                <h2
                  id={`legal-heading-${index + 1}`}
                  className="font-sans text-heading-lg text-foreground"
                >
                  {section.title}
                </h2>
                <div className="mt-3 space-y-3 text-body-md leading-7 text-muted-foreground">
                  {section.paragraphs.map((paragraph) => (
                    <p key={paragraph}>{paragraph}</p>
                  ))}
                </div>
              </section>
            ))}

            <p className="border-t pt-6 text-body-md text-muted-foreground">
              Questions about this page? <Link to="/contact" className="text-link underline underline-offset-4">Contact the team</Link>.
            </p>
          </div>
        </div>
      </Section>
    </>
  )
}
