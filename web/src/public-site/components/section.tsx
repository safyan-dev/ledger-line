import type { ReactNode } from 'react'
import { PublicContainer } from '@/public-site/components/public-container'
import { cn } from '@/lib/utils'

type SectionTone = 'canvas' | 'soft' | 'card' | 'dark' | 'plain'

const toneClasses: Record<SectionTone, string> = {
  canvas: 'bg-background',
  soft: 'bg-muted',
  card: 'bg-card',
  dark: 'bg-surface-dark text-on-dark',
  plain: '',
}

export function Section({
  id,
  tone = 'canvas',
  spacing = 'default',
  bordered = false,
  children,
  className,
  containerClassName,
  labelledBy,
}: {
  id?: string
  tone?: SectionTone
  spacing?: 'default' | 'compact' | 'hero'
  bordered?: boolean
  children: ReactNode
  className?: string
  containerClassName?: string
  labelledBy?: string
}) {
  return (
    <section
      id={id}
      aria-labelledby={labelledBy}
      className={cn(
        'relative',
        toneClasses[tone],
        bordered && 'border-b border-border/70',
        spacing === 'default' && 'py-12 sm:py-16 md:py-20 lg:py-24',
        spacing === 'compact' && 'py-10 sm:py-12 md:py-16 lg:py-20',
        spacing === 'hero' && 'py-14 sm:py-20 lg:py-28',
        className,
      )}
    >
      <PublicContainer className={containerClassName}>{children}</PublicContainer>
    </section>
  )
}
