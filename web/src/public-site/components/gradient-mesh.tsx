import { useId } from 'react'
import { cn } from '@/lib/utils'

const blobs = [
  { cx: 180, cy: 70, rx: 430, ry: 250, fill: 'fill-mesh-cream' },
  { cx: 470, cy: 40, rx: 310, ry: 200, fill: 'fill-mesh-orange' },
  { cx: 820, cy: 120, rx: 350, ry: 230, fill: 'fill-mesh-lavender' },
  { cx: 1120, cy: 200, rx: 330, ry: 240, fill: 'fill-mesh-indigo', opacity: 'opacity-60' },
  { cx: 1330, cy: 60, rx: 270, ry: 200, fill: 'fill-mesh-ruby', opacity: 'opacity-50' },
  { cx: 980, cy: 20, rx: 210, ry: 140, fill: 'fill-mesh-magenta', opacity: 'opacity-40' },
]

export function GradientMesh({ className }: { className?: string }) {
  const filterId = useId()

  return (
    <div
      aria-hidden
      className={cn('pointer-events-none absolute inset-0 -z-10 overflow-hidden', className)}
    >
      <svg
        className="h-full w-full"
        viewBox="0 0 1440 560"
        preserveAspectRatio="xMidYMid slice"
        role="presentation"
      >
        <rect width="1440" height="560" className="fill-background" />
        <g filter={`url(#${filterId})`}>
          {blobs.map((blob) => (
            <ellipse
              key={`${blob.cx}-${blob.cy}`}
              cx={blob.cx}
              cy={blob.cy}
              rx={blob.rx}
              ry={blob.ry}
              className={cn(blob.fill, blob.opacity)}
            />
          ))}
        </g>
        <defs>
          <filter id={filterId} x="-40%" y="-40%" width="180%" height="180%">
            <feGaussianBlur stdDeviation="60" />
          </filter>
        </defs>
      </svg>
      <div className="absolute inset-x-0 bottom-0 h-36 bg-gradient-to-b from-transparent to-background" />
    </div>
  )
}
