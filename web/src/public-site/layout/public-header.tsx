import { useState } from 'react'
import { Link, NavLink } from 'react-router-dom'
import { Menu, Monitor } from 'lucide-react'
import { BrandMark } from '@/components/brand/brand-mark'
import { Button } from '@/components/ui/button'
import { Sheet, SheetContent, SheetHeader, SheetTitle, SheetTrigger } from '@/components/ui/sheet'
import { ThemeToggle } from '@/components/layout/theme-toggle'
import { ClientOnly } from '@/public-site/components/client-only'
import { PublicContainer } from '@/public-site/components/public-container'
import { signUpHref, useSession } from '@/lib/session'
import { cn } from '@/lib/utils'

const navItems = [
  { to: '/product', label: 'Product' },
  { to: '/how-it-works', label: 'How it works' },
  { to: '/use-cases', label: 'Use cases' },
  { to: '/pricing', label: 'Pricing' },
  { to: '/about', label: 'About' },
] as const

function navLinkClass({ isActive }: { isActive: boolean }) {
  return cn(
    'rounded-md px-3 py-2 text-sm font-medium transition-colors',
    'focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring/60',
    isActive ? 'bg-muted text-foreground' : 'text-muted-foreground hover:text-foreground',
  )
}

function HeaderActions({
  onNavigate,
  showTheme = true,
}: {
  onNavigate?: () => void
  showTheme?: boolean
}) {
  const session = useSession()

  return (
    <div className="flex items-center gap-2">
      {showTheme ? <ThemeToggle /> : null}
      {session ? (
        <Button asChild>
          <Link to="/dashboard" onClick={onNavigate}>
            Open app
          </Link>
        </Button>
      ) : (
        <>
          <Button variant="ghost" asChild>
            <Link to="/sign-in" onClick={onNavigate}>
              Sign in
            </Link>
          </Button>
          <Button asChild>
            <Link to={signUpHref()} onClick={onNavigate}>
              Get started
            </Link>
          </Button>
        </>
      )}
    </div>
  )
}

function HeaderActionsFallback({ showTheme = true }: { showTheme?: boolean }) {
  return (
    <div className="flex items-center gap-2">
      {showTheme ? (
        <Button variant="ghost" size="icon" aria-label="Theme" disabled>
          <Monitor className="size-4" aria-hidden />
        </Button>
      ) : null}
      <Button variant="ghost" asChild>
        <Link to="/sign-in">Sign in</Link>
      </Button>
      <Button asChild>
        <Link to="/sign-up">Get started</Link>
      </Button>
    </div>
  )
}

export function PublicHeader() {
  const [open, setOpen] = useState(false)

  return (
    <header className="sticky top-0 z-40 border-b border-border/80 bg-background/90 backdrop-blur">
      <PublicContainer className="flex h-18 items-center gap-3 lg:h-20">
        <Link
          to="/"
          className="rounded-md focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring/60"
          aria-label="Ledgerline home"
        >
          <BrandMark />
        </Link>

        <nav aria-label="Public" className="ml-6 hidden items-center gap-1 lg:flex">
          {navItems.map((item) => (
            <NavLink key={item.to} to={item.to} className={navLinkClass}>
              {item.label}
            </NavLink>
          ))}
        </nav>

        <div className="ml-auto hidden lg:block">
          <ClientOnly fallback={<HeaderActionsFallback />}>
            <HeaderActions />
          </ClientOnly>
        </div>

        <Sheet open={open} onOpenChange={setOpen}>
          <SheetTrigger asChild>
            <Button variant="ghost" size="icon" className="ml-auto lg:hidden" aria-label="Open menu">
              <Menu className="size-5" aria-hidden />
            </Button>
          </SheetTrigger>
          <SheetContent side="right" className="w-80">
            <SheetHeader>
              <SheetTitle asChild>
                <div>
                  <BrandMark />
                </div>
              </SheetTitle>
            </SheetHeader>

            <nav aria-label="Public mobile" className="flex flex-col gap-1 px-4">
              {navItems.map((item) => (
                <NavLink
                  key={item.to}
                  to={item.to}
                  onClick={() => setOpen(false)}
                  className={navLinkClass}
                >
                  {item.label}
                </NavLink>
              ))}
            </nav>

            <div className="mt-auto flex flex-col gap-2 border-t p-4">
              <div className="flex items-center justify-between pb-1">
                <span className="text-xs font-medium text-muted-foreground">Appearance</span>
                <ThemeToggle />
              </div>
              <ClientOnly fallback={<HeaderActionsFallback showTheme={false} />}>
                <HeaderActions onNavigate={() => setOpen(false)} showTheme={false} />
              </ClientOnly>
            </div>
          </SheetContent>
        </Sheet>
      </PublicContainer>
    </header>
  )
}
