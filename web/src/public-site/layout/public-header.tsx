import { useState } from 'react'
import { Link, NavLink } from 'react-router-dom'
import { Menu, Sun } from 'lucide-react'
import { BrandMark } from '@/components/brand/brand-mark'
import { Button } from '@/components/ui/button'
import { Sheet, SheetContent, SheetHeader, SheetTitle, SheetTrigger } from '@/components/ui/sheet'
import { ThemeToggle } from '@/components/layout/theme-toggle'
import { ClientOnly } from '@/public-site/components/client-only'
import { PublicContainer } from '@/public-site/components/public-container'
import { publicNavItems } from '@/public-site/nav'
import { signUpHref, useSession } from '@/lib/session'
import { goToWorkspace } from '@/lib/workspace-url'
import { cn } from '@/lib/utils'

function navLinkClass({ isActive }: { isActive: boolean }) {
  return cn(
    'relative rounded-md px-3 py-2 text-sm font-medium transition-colors',
    'after:absolute after:inset-x-3 after:-bottom-1 after:h-px after:bg-primary after:transition-opacity',
    'focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring/60',
    isActive
      ? 'text-foreground after:opacity-100'
      : 'text-muted-foreground after:opacity-0 hover:text-foreground',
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

  const openApp = () => {
    onNavigate?.()
    if (session?.tenantSlug && goToWorkspace(session.tenantSlug, '/dashboard', session)) return
    window.location.assign('/dashboard')
  }

  return (
    <div className="flex items-center gap-2">
      {showTheme ? <ThemeToggle /> : null}
      {session ? (
        <Button type="button" onClick={openApp}>
          Open app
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
              Start free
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
          <Sun className="size-4" aria-hidden />
        </Button>
      ) : null}
      <Button variant="ghost" asChild>
        <Link to="/sign-in">Sign in</Link>
      </Button>
      <Button asChild>
        <Link to="/sign-up">Start free</Link>
      </Button>
    </div>
  )
}

export function PublicHeader() {
  const [open, setOpen] = useState(false)

  return (
    <header className="sticky top-0 z-40 border-b border-border/80 bg-background/90 backdrop-blur">
      <PublicContainer className="flex h-16 items-center gap-3 lg:h-[4.5rem]">
        <Link
          to="/"
          className="rounded-md focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring/60"
          aria-label="Ledgerline home"
        >
          <BrandMark />
        </Link>

        <nav aria-label="Public" className="ml-8 hidden items-center gap-0.5 lg:flex">
          {publicNavItems.map((item) => (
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
              {publicNavItems.map((item) => (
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
