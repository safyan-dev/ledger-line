import { Link } from 'react-router-dom'
import { ArrowRight, type LucideIcon } from 'lucide-react'
import { Button } from '@/components/ui/button'

export type TrustPoint = {
  title: string
  description: string
  icon: LucideIcon
}

export function TrustPanel({
  eyebrow,
  title,
  description,
  points,
  ctaTo = '/product',
  ctaLabel = 'See the product details',
}: {
  eyebrow: string
  title: string
  description: string
  points: TrustPoint[]
  ctaTo?: string
  ctaLabel?: string
}) {
  return (
    <div className="grid gap-12 lg:grid-cols-[minmax(0,0.78fr)_minmax(0,1.22fr)] lg:gap-20">
      <div>
        <p className="flex items-center gap-2 text-caption font-medium text-primary-soft">
          <span className="h-px w-5 bg-primary-soft" aria-hidden />
          {eyebrow}
        </p>
        <h2 className="mt-4 max-w-md font-display text-display-lg text-on-dark sm:text-display-xl">
          {title}
        </h2>
        <p className="mt-4 max-w-md text-body-lg leading-7 text-on-dark-soft">{description}</p>
        <Button className="mt-7" variant="secondary" asChild>
          <Link to={ctaTo}>
            {ctaLabel}
            <ArrowRight className="size-4" aria-hidden />
          </Link>
        </Button>
      </div>

      <div className="grid gap-8">
        {points.slice(0, 3).map((point) => {
          const Icon = point.icon
          return (
            <div key={point.title} className="border-t border-white/15 pt-5">
              <Icon className="size-4 text-primary-soft" aria-hidden />
              <h3 className="mt-4 font-sans text-heading-md text-on-dark">{point.title}</h3>
              <p className="mt-2 text-body-md leading-6 text-on-dark-soft">{point.description}</p>
            </div>
          )
        })}
      </div>
    </div>
  )
}
