import type { ReactNode } from 'react'
import { cn } from '@/lib/utils'

const widths = {
  default: 'max-w-[80rem]',
  wide: 'max-w-[88rem]',
  narrow: 'max-w-[64rem]',
  full: 'max-w-none',
} as const

export function PublicContainer({
  children,
  className,
  width = 'default',
}: {
  children: ReactNode
  className?: string
  width?: keyof typeof widths
}) {
  return (
    <div className={cn('mx-auto w-full px-5 sm:px-8 lg:px-12', widths[width], className)}>
      {children}
    </div>
  )
}
