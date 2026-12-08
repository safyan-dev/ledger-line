import { useEffect } from 'react'
import { Outlet, useLocation } from 'react-router-dom'
import { ApexOnly } from '@/public-site/components/apex-only'
import { PublicFooter } from '@/public-site/layout/public-footer'
import { PublicHeader } from '@/public-site/layout/public-header'

export function PublicLayout() {
  const { pathname, hash } = useLocation()

  useEffect(() => {
    if (hash) {
      const frame = window.requestAnimationFrame(() => {
        const target = document.getElementById(hash.slice(1))
        target?.scrollIntoView({ behavior: 'smooth', block: 'start' })
      })
      return () => window.cancelAnimationFrame(frame)
    }

    window.scrollTo({ top: 0, left: 0, behavior: 'auto' })
  }, [pathname, hash])

  return (
    <ApexOnly>
      <div className="flex min-h-dvh flex-col bg-background">
        <a
          href="#public-main"
          className="sr-only focus:not-sr-only focus:absolute focus:left-4 focus:top-4 focus:z-50 focus:rounded-md focus:bg-primary focus:px-4 focus:py-2 focus:text-sm focus:font-medium focus:text-primary-foreground"
        >
          Skip to content
        </a>
        <PublicHeader />
        <main id="public-main" className="flex-1">
          <Outlet />
        </main>
        <PublicFooter />
      </div>
    </ApexOnly>
  )
}
