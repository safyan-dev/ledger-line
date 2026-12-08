import { Link } from 'react-router-dom'
import { ArrowRight } from 'lucide-react'
import { Button } from '@/components/ui/button'
import { PublicContainer } from '@/public-site/components/public-container'
import { cn } from '@/lib/utils'

export function FinalCTA({
  title = 'Know where every payment stands.',
  description = 'Create a workspace, record your first orders and payments, and let reconciliation show you what needs attention.',
  tone = 'quiet',
}: {
  title?: string
  description?: string
  tone?: 'quiet' | 'brand'
}) {
  const quiet = tone === 'quiet'

  return (
    <section className={cn('border-b border-border/70', quiet ? 'bg-surface-dark' : 'bg-background')}>
      <PublicContainer className="py-12 sm:py-16 md:py-20 lg:py-24">
        <div
          className={cn(
            'px-6 py-12 text-center sm:px-12 sm:py-16',
            quiet
              ? 'border border-white/10 bg-surface-dark-elevated/40'
              : 'rounded-lg bg-primary text-primary-foreground',
          )}
        >
          <h2
            className={cn(
              'font-display text-display-md font-normal sm:text-display-lg',
              quiet ? 'text-on-dark' : 'text-primary-foreground',
            )}
          >
            {title}
          </h2>
          <p
            className={cn(
              'mx-auto mt-4 max-w-xl text-body-md leading-7',
              quiet ? 'text-on-dark-soft' : 'text-primary-foreground/85',
            )}
          >
            {description}
          </p>
          <div className="mt-8 flex flex-col justify-center gap-3 sm:flex-row">
            <Button
              size="lg"
              variant={quiet ? 'default' : 'secondary'}
              className={
                quiet
                  ? undefined
                  : 'border border-transparent bg-canvas text-ink hover:bg-surface-soft'
              }
              asChild
            >
              <Link to="/sign-up">
                Start free
                <ArrowRight className="size-4" aria-hidden />
              </Link>
            </Button>
            <Button
              size="lg"
              variant="outline"
              className={
                quiet
                  ? 'border-white/20 bg-transparent text-on-dark hover:bg-white/5 hover:text-on-dark'
                  : 'border-primary-foreground/30 bg-transparent text-primary-foreground hover:bg-primary-foreground/10 hover:text-primary-foreground'
              }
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
