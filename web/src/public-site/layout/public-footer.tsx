import { Link } from 'react-router-dom'
import { BrandMark } from '@/components/brand/brand-mark'
import { PublicContainer } from '@/public-site/components/public-container'
import { publicFooterGroups } from '@/public-site/nav'
import { signUpHref } from '@/lib/session'

export function PublicFooter() {
  return (
    <footer className="relative overflow-hidden border-t border-white/10 bg-surface-dark text-on-dark-soft">
      <PublicContainer className="relative z-10 grid max-w-5xl grid-cols-2 gap-x-6 gap-y-10 py-16 md:grid-cols-4 lg:grid-cols-[2.2fr_repeat(4,minmax(0,1fr))] lg:gap-x-6 lg:py-20">
        <div className="col-span-2 space-y-4 md:col-span-4 lg:col-span-1">
          <BrandMark inverted subtitle={false} />
          <p className="max-w-[17rem] text-caption leading-5 text-on-dark-soft">
            A payment reconciliation workspace for teams that need to know which orders are actually paid,
            which payments are still waiting, and why.
          </p>
          <div className="flex flex-wrap gap-x-4 gap-y-2 text-caption">
            <Link to="/sign-in" className="text-on-dark transition-colors hover:text-primary-soft">
              Sign in
            </Link>
            <Link to={signUpHref()} className="text-on-dark transition-colors hover:text-primary-soft">
              Start free
            </Link>
          </div>
          <p className="text-caption text-on-dark-soft">© 2026 Ledgerline, Inc.</p>
          <p className="text-caption text-on-dark-soft">
            Provider integrations in this build are simulated.
          </p>
        </div>

        {publicFooterGroups.map((group) => (
          <div key={group.title}>
            <p className="text-caption font-medium text-on-dark">{group.title}</p>
            <ul className="mt-3 space-y-2.5 text-caption">
              {group.links.map((link) => (
                <li key={link.to}>
                  <Link to={link.to} className="text-on-dark-soft transition-colors hover:text-on-dark">
                    {link.label}
                  </Link>
                </li>
              ))}
            </ul>
          </div>
        ))}
      </PublicContainer>

      <div
        aria-hidden
        className="pointer-events-none relative z-0 flex select-none justify-center overflow-hidden"
      >
        <p className="-mb-[0.06em] bg-gradient-to-b from-primary/35 via-primary/16 to-primary/6 bg-clip-text font-display text-[clamp(5.5rem,16vw,18rem)] font-medium leading-[0.68] tracking-[-0.045em] text-transparent">
          ledgerline
        </p>
      </div>
    </footer>
  )
}
