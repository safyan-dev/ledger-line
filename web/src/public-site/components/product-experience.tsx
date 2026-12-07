import { ProductPreview } from '@/public-site/components/product-preview'
import { productViews } from '@/public-site/content'
import { cn } from '@/lib/utils'

const views = ['dashboard', 'payments', 'reconciliation', 'review'] as const

export function ProductExperience({ limit = 4 }: { limit?: number }) {
  return (
    <div className="space-y-10">
      {productViews.slice(0, limit).map((view, index) => {
        const reversed = index % 2 === 1
        return (
          <div
            key={view.key}
            className={cn(
              'grid items-center gap-8 lg:grid-cols-[minmax(0,0.85fr)_minmax(0,1.15fr)] lg:gap-14',
              reversed && 'lg:grid-cols-[minmax(0,1.15fr)_minmax(0,0.85fr)]',
            )}
          >
            <div className={cn(reversed && 'lg:order-2')}>
              <p className="text-micro-cap uppercase text-muted-foreground">Product view {index + 1}</p>
              <h3 className="mt-3 font-display text-display-md text-foreground">{view.title}</h3>
              <p className="mt-3 text-body-md leading-7 text-muted-foreground">{view.description}</p>
            </div>
            <div className={cn(reversed && 'lg:order-1')}>
              <ProductPreview view={views[index] ?? 'dashboard'} />
            </div>
          </div>
        )
      })}
    </div>
  )
}
