import { Check } from 'lucide-react'
import { ProductShot } from '@/public-site/components/product-shot'
import type { ProductModule } from '@/public-site/content'
import { cn } from '@/lib/utils'

export function ModuleShowcase({ module, reversed = false }: { module: ProductModule; reversed?: boolean }) {
  return (
    <div
      className={cn(
        'grid items-center gap-10 lg:grid-cols-[minmax(0,0.78fr)_minmax(0,1.22fr)] lg:gap-16',
        reversed && 'lg:grid-cols-[minmax(0,1.22fr)_minmax(0,0.78fr)]',
      )}
    >
      <div className={cn('max-w-lg', reversed && 'lg:order-2 lg:justify-self-end')}>
        <div className="flex items-center gap-3">
          <span className="font-display text-display-md leading-none text-primary/70">{module.index}</span>
          <span className="h-px w-8 bg-border" aria-hidden />
          <p className="text-micro-cap uppercase text-muted-foreground">{module.eyebrow}</p>
        </div>
        <h3 className="mt-6 font-display text-display-md text-foreground sm:text-display-lg">{module.title}</h3>
        <p className="mt-4 text-body-lg leading-7 text-muted-foreground">{module.description}</p>
        <ul className="mt-7 space-y-3 border-t border-border/70 pt-5">
          {module.points.map((point) => (
            <li key={point} className="flex gap-3 text-body-md leading-6 text-foreground">
              <Check className="mt-1 size-4 shrink-0 text-success" aria-hidden />
              {point}
            </li>
          ))}
        </ul>
      </div>
      <div className={cn('min-w-0', reversed && 'lg:order-1')}>
        <ProductShot shot={module.shot} alt={module.shotAlt} />
      </div>
    </div>
  )
}
