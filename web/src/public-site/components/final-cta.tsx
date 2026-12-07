import { Link } from 'react-router-dom'
import { ArrowRight } from 'lucide-react'
import { Button } from '@/components/ui/button'
import { PublicContainer } from '@/public-site/components/public-container'

export function FinalCTA({
  title = 'Know where every payment stands.',
  description = 'Create a workspace, record your first orders and payments, and let reconciliation show you what needs attention.',
}: {
  title?: string
  description?: string
}) {
  return (
    <section className="border-b border-border/70 bg-background">
      <PublicContainer className="py-12 sm:py-16 md:py-20 lg:py-24">
        <div className="rounded-xl bg-primary px-6 py-12 text-center text-primary-foreground sm:px-12 sm:py-16">
          <h2 className="font-display text-display-md font-normal text-primary-foreground sm:text-display-lg">
            {title}
          </h2>
          <p className="mx-auto mt-4 max-w-xl text-body-md leading-7 text-primary-foreground/85">
            {description}
          </p>
          <div className="mt-8 flex flex-col justify-center gap-3 sm:flex-row">
            <Button
              size="lg"
              variant="secondary"
              className="border border-transparent bg-canvas text-ink hover:bg-surface-soft"
              asChild
            >
              <Link to="/sign-up">
                Get started free
                <ArrowRight className="size-4" aria-hidden />
              </Link>
            </Button>
            <Button
              size="lg"
              variant="outline"
              className="border-primary-foreground/30 bg-transparent text-primary-foreground hover:bg-primary-foreground/10 hover:text-primary-foreground"
              asChild
            >
              <Link to="/contact">Talk to us</Link>
            </Button>
          </div>
        </div>
      </PublicContainer>
    </section>
  )
}
