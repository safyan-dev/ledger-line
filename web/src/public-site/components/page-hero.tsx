import type { ReactNode } from 'react'
import { BrandMark } from '@/components/brand/brand-mark'
import { PublicContainer } from '@/public-site/components/public-container'
import { cn } from '@/lib/utils'

export function PageHero({
  eyebrow,
  title,
  description,
  actions,
  children,
  align = 'left',
  brand = false,
  className,
}: {
  eyebrow?: string
  title: string
  description: ReactNode
  actions?: ReactNode
  children?: ReactNode
  align?: 'left' | 'center'
  brand?: boolean
  className?: string
}) {
  return (
    <section className={cn('relative overflow-hidden border-b border-border/70 bg-background', className)}>
      <PublicContainer className="py-14 sm:py-20 lg:py-28">
        <div
          className={cn(
            children && align === 'left' && 'grid gap-10 lg:grid-cols-[minmax(0,1.05fr)_minmax(0,0.95fr)] lg:items-center lg:gap-16',
            align === 'center' && 'mx-auto max-w-4xl text-center',
          )}
        >
          <div className={cn('max-w-2xl', align === 'center' && 'mx-auto')}>
            {brand ? (
              <div className={cn('mb-6', align === 'center' && 'flex justify-center')}>
                <BrandMark subtitle={false} />
              </div>
            ) : null}
            {eyebrow ? (
              <p
                className={cn(
                  'flex items-center gap-2 text-caption font-medium text-muted-foreground',
                  align === 'center' && 'justify-center',
                )}
              >
                <span className="h-px w-5 bg-primary" aria-hidden />
                {eyebrow}
              </p>
            ) : null}
            <h1
              className={cn(
                'font-display text-display-hero text-foreground sm:text-display-xl',
                eyebrow || brand ? 'mt-5' : 'mt-0',
                align === 'center' ? 'lg:text-display-xxxl' : 'lg:text-display-xxl',
              )}
            >
              {title}
            </h1>
            <div
              className={cn(
                'mt-5 text-body-lg leading-7 text-muted-foreground',
                align === 'center' && 'mx-auto max-w-2xl',
              )}
            >
              {description}
            </div>
            {actions ? (
              <div
                className={cn(
                  'mt-8 flex flex-col gap-3 sm:flex-row',
                  align === 'center' && 'justify-center',
                )}
              >
                {actions}
              </div>
            ) : null}
          </div>
          {children ? (
            <div className={cn('min-w-0', align === 'center' && 'mt-12 text-left sm:mt-16')}>{children}</div>
          ) : null}
        </div>
      </PublicContainer>
    </section>
  )
}
