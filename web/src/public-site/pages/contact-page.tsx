import { LifeBuoy, Mail, ShieldCheck } from 'lucide-react'
import { Card, CardContent } from '@/components/ui/card'
import { PageHero } from '@/public-site/components/page-hero'
import { Section } from '@/public-site/components/section'
import { PageMeta } from '@/public-site/seo/page-meta'
import { contactChannels } from '@/public-site/content'

const channelIcons = [Mail, LifeBuoy, ShieldCheck]

export function ContactPage() {
  return (
    <>
      <PageMeta page="contact" />
      <PageHero
        eyebrow="Contact"
        title="Talk to the Ledgerline team."
        description="Ask about reconciliation workflows, plan limits or workspace support. If you are reporting a security concern, use the security channel below."
      />

      <Section tone="card" bordered>
        <div className="mx-auto max-w-3xl">
          <h2 className="font-display text-display-md font-normal text-foreground">Where to reach us.</h2>
          <p className="mt-3 text-body-md leading-6 text-muted-foreground">
            Choose the channel that fits. Product and security messages are read by the team that works on the
            reconciliation product.
          </p>

          <div className="mt-8 space-y-3">
            {contactChannels.map((channel, index) => {
              const Icon = channelIcons[index] ?? Mail
              const mailto = channel.value.includes('@') ? `mailto:${channel.value}` : null
              return (
                <Card key={channel.title} className="gap-0 bg-background py-0">
                  <CardContent className="flex gap-4 p-5">
                    <Icon className="mt-0.5 size-5 shrink-0 text-primary" aria-hidden />
                    <div>
                      <h3 className="font-sans text-heading-sm text-foreground">{channel.title}</h3>
                      <p className="mt-1 text-body-md leading-6 text-muted-foreground">{channel.description}</p>
                      {mailto ? (
                        <a
                          href={mailto}
                          className="mt-1 inline-block text-caption font-medium text-link hover:underline"
                        >
                          {channel.value}
                        </a>
                      ) : (
                        <p className="mt-1 text-caption text-foreground">{channel.value}</p>
                      )}
                    </div>
                  </CardContent>
                </Card>
              )
            })}
          </div>
        </div>
      </Section>
    </>
  )
}
