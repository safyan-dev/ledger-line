import type { ReactNode } from 'react'
import { cn } from '@/lib/utils'

export function SectionHeading({
  eyebrow,
  title,
  description,
  align = 'left',
  action,
  className,
}: {
  eyebrow?: string
  title: string
  description?: string
  align?: 'left' | 'center'
  action?: ReactNode
  className?: string
}) {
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
          <p className="inline-flex items-center rounded-full bg-primary-subdued px-2.5 py-1 text-micro-cap uppercase text-primary-press">
            {eyebrow}
          </p>
        ) : null}
        <h2 className="mt-3 text-display-md font-light text-foreground sm:text-display-lg">{title}</h2>
        {description ? <p className="mt-3 text-body-md text-muted-foreground">{description}</p> : null}
      </div>
      {action ? <div className="shrink-0">{action}</div> : null}
    </div>
  )
}
