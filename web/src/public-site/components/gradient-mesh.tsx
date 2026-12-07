import { cn } from '@/lib/utils'

export function GradientMesh({ className }: { className?: string }) {
  return (
    <div
      aria-hidden
      className={cn('pointer-events-none absolute inset-0 -z-10 bg-background', className)}
    />
  )
}
