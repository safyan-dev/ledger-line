import { Link, Outlet } from 'react-router-dom'
import { ArrowLeft, Check } from 'lucide-react'
import { BrandMark } from '@/components/brand/brand-mark'
import { ThemeToggle } from '@/components/layout/theme-toggle'
import { GradientMesh } from '@/public-site/components/gradient-mesh'
import { useNoIndex } from '@/public-site/seo/page-meta'
import { apexOrigin, isApexHost } from '@/lib/workspace-url'

const proofPoints = [
  'Match orders to payments automatically',
  'Work every exception from one review queue',
  'Keep an auditable trail of each decision',
]

export function AuthLayout() {
  useNoIndex()
  const onApex = typeof window !== 'undefined' ? isApexHost() : true
  const siteHref = onApex ? '/' : (apexOrigin() ?? '/')

  return (
    <div className="min-h-dvh bg-background lg:grid lg:grid-cols-[minmax(0,1fr)_minmax(0,560px)]">
      <aside className="relative hidden flex-col justify-between overflow-hidden border-r border-border/70 bg-muted px-10 py-10 lg:flex">
        <GradientMesh />

        <div className="relative">
          <BrandMark />
        </div>

        <div className="relative max-w-md">
          <p className="flex items-center gap-2 text-caption font-medium text-muted-foreground">
            <span className="h-px w-5 bg-primary" aria-hidden />
            Payment operations
          </p>
          <h2 className="mt-4 text-display-lg leading-tight text-foreground">
            Close the gap between orders and payments.
          </h2>
          <p className="mt-4 text-body-md leading-6 text-muted-foreground">
            Ledgerline reconciles provider payments against your orders, surfaces exceptions, and keeps every
            decision auditable.
          </p>

          <ul className="mt-8 space-y-3">
            {proofPoints.map((point) => (
              <li key={point} className="flex items-start gap-2.5 text-body-md text-muted-foreground">
                <span className="mt-0.5 flex size-4 shrink-0 items-center justify-center rounded-full bg-success/10 text-success">
                  <Check className="size-3" aria-hidden />
                </span>
                {point}
              </li>
            ))}
          </ul>
        </div>

        <p className="relative text-caption text-muted-foreground">Built for finance and operations teams.</p>
      </aside>

      <div className="flex min-h-dvh flex-col bg-background">
        <header className="flex h-16 items-center justify-between px-4 sm:px-6 lg:justify-end">
          {onApex ? (
            <Link
              to="/"
              aria-label="Ledgerline home"
              className="rounded-md focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring/60 lg:hidden"
            >
              <BrandMark subtitle={false} />
            </Link>
          ) : (
            <a
              href={siteHref}
              aria-label="Ledgerline home"
              className="rounded-md focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring/60 lg:hidden"
            >
              <BrandMark subtitle={false} />
            </a>
          )}
          <div className="flex items-center gap-2">
            <ThemeToggle />
            {onApex ? (
              <Link
                to="/"
                className="inline-flex items-center gap-1.5 rounded-md text-sm font-medium text-muted-foreground transition-colors hover:text-foreground focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring/60"
              >
                <ArrowLeft className="size-4" aria-hidden />
                Back to site
              </Link>
            ) : (
              <a
                href={siteHref}
                className="inline-flex items-center gap-1.5 rounded-md text-sm font-medium text-muted-foreground transition-colors hover:text-foreground focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring/60"
              >
                <ArrowLeft className="size-4" aria-hidden />
                Back to site
              </a>
            )}
          </div>
        </header>

        <main className="flex flex-1 justify-center px-4 py-8 sm:px-6 lg:px-12">
          <div className="my-auto w-full max-w-md">
            <Outlet />
          </div>
        </main>

        <footer className="px-4 pb-6 text-center text-xs text-muted-foreground sm:px-6">
          Ledgerline · Payment reconciliation
        </footer>
      </div>
    </div>
  )
}
