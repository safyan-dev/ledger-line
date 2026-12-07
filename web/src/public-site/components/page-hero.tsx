import type { ReactNode } from 'react'
import { PublicContainer } from '@/public-site/components/public-container'
import { cn } from '@/lib/utils'

export function PageHero({
  eyebrow,
  title,
  description,
  actions,
  children,
  className,
}: {
  eyebrow?: string
  title: string
  description: ReactNode
  actions?: ReactNode
  children?: ReactNode
  className?: string
}) {
  return (
    <section className={cn('relative overflow-hidden border-b border-border/70 bg-background', className)}>
      <PublicContainer className="py-14 sm:py-20 lg:py-28">
        <div
          className={cn(
            'grid gap-10',
            children && 'lg:grid-cols-[minmax(0,1.05fr)_minmax(0,0.95fr)] lg:items-center lg:gap-16',
          )}
        >
          <div className="max-w-2xl">
            {eyebrow ? (
              <p className="inline-flex items-center gap-2 rounded-full border border-border bg-card px-3 py-1 text-micro-cap uppercase text-muted-foreground">
                <span className="size-1.5 rounded-full bg-primary" aria-hidden />
                {eyebrow}
              </p>
            ) : null}
            <h1 className="mt-5 font-display text-[2.25rem] font-normal leading-[1.08] tracking-[-0.025em] text-foreground sm:text-display-xl lg:text-display-xxl">
              {title}
            </h1>
            <div className="mt-5 text-body-lg leading-7 text-muted-foreground">{description}</div>
            {actions ? <div className="mt-8 flex flex-col gap-3 sm:flex-row">{actions}</div> : null}
          </div>
          {children ? <div className="min-w-0">{children}</div> : null}
        </div>
      </PublicContainer>
    </section>
  )
}
