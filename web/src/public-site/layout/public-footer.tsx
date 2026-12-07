import { Link } from 'react-router-dom'
import { BrandMark } from '@/components/brand/brand-mark'
import { PublicContainer } from '@/public-site/components/public-container'

const footerGroups = [
  {
    title: 'Product',
    links: [
      { to: '/product', label: 'Product overview' },
      { to: '/how-it-works', label: 'How it works' },
      { to: '/use-cases', label: 'Use cases' },
      { to: '/pricing', label: 'Pricing' },
    ],
  },
  {
    title: 'Resources',
    links: [
      { to: '/#faq', label: 'FAQ' },
      { to: '/contact', label: 'Contact' },
    ],
  },
  {
    title: 'Company',
    links: [{ to: '/about', label: 'About' }],
  },
  {
    title: 'Legal',
    links: [
      { to: '/privacy', label: 'Privacy Policy' },
      { to: '/terms', label: 'Terms of Service' },
    ],
  },
] as const

export function PublicFooter() {
  return (
    <footer className="border-t border-white/10 bg-surface-dark text-on-dark-soft">
      <PublicContainer className="grid gap-10 py-14 md:grid-cols-2 lg:grid-cols-[1.5fr_repeat(4,minmax(0,1fr))] lg:gap-8">
        <div className="space-y-4">
          <BrandMark inverted />
          <p className="max-w-sm text-body-md leading-6 text-on-dark-soft">
            A payment reconciliation workspace for teams that need to know which orders are actually paid,
            which payments are still waiting, and why.
          </p>
          <div className="flex flex-wrap gap-x-4 gap-y-2 text-caption">
            <Link to="/sign-in" className="text-on-dark transition-colors hover:text-primary-soft">
              Sign in
            </Link>
            <Link to="/sign-up" className="text-on-dark transition-colors hover:text-primary-soft">
              Get started
            </Link>
          </div>
        </div>

        {footerGroups.map((group) => (
          <div key={group.title}>
            <p className="text-micro-cap uppercase text-on-dark">{group.title}</p>
            <ul className="mt-3 space-y-2 text-caption">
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

      <div className="border-t border-white/10">
        <PublicContainer className="flex flex-col gap-2 py-5 text-caption text-on-dark-soft sm:flex-row sm:items-center sm:justify-between">
          <p>© 2026 Ledgerline. Payment reconciliation for finance and operations teams.</p>
          <p>Provider integrations in this build are simulated.</p>
        </PublicContainer>
      </div>
    </footer>
  )
}
