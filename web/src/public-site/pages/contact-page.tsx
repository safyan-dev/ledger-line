import { useState, type FormEvent } from 'react'
import { LifeBuoy, Mail, ShieldCheck } from 'lucide-react'
import { Button } from '@/components/ui/button'
import { Card, CardContent } from '@/components/ui/card'
import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'
import { Textarea } from '@/components/ui/textarea'
import { PageHero } from '@/public-site/components/page-hero'
import { Section } from '@/public-site/components/section'
import { PageMeta } from '@/public-site/seo/page-meta'
import { contactChannels } from '@/public-site/content'

const channelIcons = [Mail, LifeBuoy, ShieldCheck]

export function ContactPage() {
  const [sent, setSent] = useState(false)

  const submit = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    setSent(true)
  }

  return (
    <>
      <PageMeta page="contact" />
      <PageHero
        eyebrow="Contact"
        title="Talk to the Ledgerline team."
        description="Ask about reconciliation workflows, plan limits or workspace support. If you are reporting a security concern, use the security channel below."
      />

      <Section tone="card" bordered>
        <div className="grid gap-10 lg:grid-cols-[minmax(0,0.85fr)_minmax(0,1.15fr)] lg:gap-16">
          <div>
            <h2 className="font-display text-display-md font-normal text-foreground">Where to reach us.</h2>
            <p className="mt-3 text-body-md leading-6 text-muted-foreground">
              Choose the channel that fits. Product and security messages are read by the team that works on
              the reconciliation product.
            </p>

            <div className="mt-6 space-y-3">
              {contactChannels.map((channel, index) => {
                const Icon = channelIcons[index] ?? Mail
                return (
                  <Card key={channel.title} className="gap-0 bg-background py-0">
                    <CardContent className="flex gap-4 p-5">
                      <Icon className="mt-0.5 size-5 shrink-0 text-primary" aria-hidden />
                      <div>
                        <h3 className="font-sans text-heading-sm text-foreground">{channel.title}</h3>
                        <p className="mt-1 text-body-md leading-6 text-muted-foreground">
                          {channel.description}
                        </p>
                        <p className="mt-1 text-caption text-foreground">{channel.value}</p>
                      </div>
                    </CardContent>
                  </Card>
                )
              })}
            </div>
          </div>

          <Card className="gap-0 py-0">
            <CardContent className="p-6 sm:p-8">
              <h2 className="font-display text-display-md font-normal text-foreground">Send a message.</h2>
              <p className="mt-2 text-body-md leading-6 text-muted-foreground">
                Tell us what you are trying to reconcile or what you need from the workspace.
              </p>

              <form className="mt-6 space-y-4" onSubmit={submit}>
                <div className="grid gap-4 sm:grid-cols-2">
                  <div className="space-y-2">
                    <Label htmlFor="contact-name">Name</Label>
                    <Input id="contact-name" name="name" autoComplete="name" required />
                  </div>
                  <div className="space-y-2">
                    <Label htmlFor="contact-email">Work email</Label>
                    <Input id="contact-email" name="email" type="email" autoComplete="email" required />
                  </div>
                </div>

                <div className="space-y-2">
                  <Label htmlFor="contact-message">Message</Label>
                  <Textarea id="contact-message" name="message" rows={6} required />
                </div>

                <Button type="submit" className="w-full sm:w-auto">
                  Send message
                </Button>

                {sent ? (
                  <p
                    role="status"
                    className="rounded-md border border-success/30 bg-success/10 px-3 py-2 text-caption text-success"
                  >
                    This is a preview build, so the message was not sent. Please use one of the contact
                    channels above.
                  </p>
                ) : (
                  <p className="text-caption text-muted-foreground">
                    Preview build: this form does not transmit messages yet.
                  </p>
                )}
              </form>
            </CardContent>
          </Card>
        </div>
      </Section>
    </>
  )
}
