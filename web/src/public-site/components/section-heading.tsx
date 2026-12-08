import type { ReactNode } from 'react'
import { cn } from '@/lib/utils'

export function SectionHeading({
  eyebrow,
  title,
  description,
  align = 'left',
  action,
  level = 2,
  className,
}: {
  eyebrow?: string
  title: string
  description?: string
  align?: 'left' | 'center'
  action?: ReactNode
  level?: 1 | 2
  className?: string
}) {
  const Heading = level === 1 ? 'h1' : 'h2'

  return (
    <div
      className={cn(
        'flex flex-col gap-4 sm:flex-row sm:items-end sm:justify-between',
        align === 'center' && 'sm:flex-col sm:items-center',
        className,
      )}
    >
      <div className={cn('max-w-2xl', align === 'center' && 'text-center')}>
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
        <Heading className="mt-3 font-display text-display-md font-normal text-foreground sm:text-display-lg">
          {title}
        </Heading>
        {description ? <p className="mt-3 text-body-md text-muted-foreground">{description}</p> : null}
      </div>
      {action ? <div className="shrink-0">{action}</div> : null}
    </div>
  )
}
