import { cn } from '@/lib/utils'

type ShotKind = 'dashboard' | 'payments' | 'reconciliation'
type ShotVariant = 'hero' | 'module'

const shots: Record<
  ShotKind,
  { desktop: string; desktopFallback: string; mobile?: string; mobileFallback?: string }
> = {
  dashboard: {
    desktop: '/product/dashboard.avif',
    desktopFallback: '/product/dashboard.jpg',
    mobile: '/product/dashboard-mobile.avif',
    mobileFallback: '/product/dashboard-mobile.jpg',
  },
  payments: {
    desktop: '/product/payments.avif',
    desktopFallback: '/product/payments.jpg',
  },
  reconciliation: {
    desktop: '/product/reconciliation.avif',
    desktopFallback: '/product/reconciliation.jpg',
    mobile: '/product/reconciliation-mobile.avif',
    mobileFallback: '/product/reconciliation-mobile.jpg',
  },
}

export function ProductShot({
  shot,
  alt,
  caption,
  priority = false,
  mobile = false,
  variant = 'module',
  className,
  imageClassName,
}: {
  shot: ShotKind
  alt: string
  caption?: string
  priority?: boolean
  mobile?: boolean
  variant?: ShotVariant
  className?: string
  imageClassName?: string
}) {
  const asset = shots[shot]
  const mobileAsset = mobile ? asset.mobile : undefined
  const mobileFallback = mobile ? asset.mobileFallback : undefined

  return (
    <figure className={cn('min-w-0', className)}>
      <picture>
        {mobileAsset && mobileFallback ? (
          <>
            <source media="(max-width: 639px)" type="image/avif" srcSet={mobileAsset} />
            <source media="(max-width: 639px)" type="image/jpeg" srcSet={mobileFallback} />
          </>
        ) : null}
        <source type="image/avif" srcSet={asset.desktop} />
        <img
          src={asset.desktopFallback}
          alt={alt}
          width={2400}
          height={1500}
          loading={priority ? 'eager' : 'lazy'}
          fetchPriority={priority ? 'high' : 'auto'}
          decoding={priority ? 'sync' : 'async'}
          className={cn(
            'block h-auto w-full border border-border/70 bg-surface-soft',
            variant === 'hero'
              ? 'rounded-lg shadow-[0_18px_60px_-40px_rgba(29,27,24,0.45)]'
              : 'rounded-xl shadow-[0_30px_90px_-45px_rgba(29,27,24,0.5)]',
            mobileAsset && 'max-sm:mx-auto max-sm:max-w-[19rem]',
            imageClassName,
          )}
        />
      </picture>
      {caption ? (
        <figcaption className="mt-4 text-center text-caption text-muted-foreground">{caption}</figcaption>
      ) : null}
    </figure>
  )
}
