import { Link } from 'react-router-dom'
import { BrandMark } from '@/components/brand/brand-mark'

export function PublicFooter() {
  return (
    <footer className="border-t border-white/10 bg-surface-dark text-on-dark-soft">
      <div className="mx-auto grid w-full max-w-6xl gap-10 px-4 py-16 sm:px-6 md:grid-cols-[1.4fr_1fr_1fr]">
        <div className="space-y-4">
          <BrandMark inverted />
          <p className="max-w-sm text-body-md text-on-dark-soft">
            A payment reconciliation workspace for teams that need to know which orders are actually paid,
            which payments are still waiting, and why.
          </p>
        </div>

        <div>
          <p className="text-micro-cap uppercase text-on-dark">Product</p>
          <ul className="mt-3 space-y-2 text-caption">
            <li>
              <Link to="/product" className="text-on-dark-soft transition-colors hover:text-on-dark">
                Product overview
              </Link>
            </li>
            <li>
              <Link to="/how-it-works" className="text-on-dark-soft transition-colors hover:text-on-dark">
                How it works
              </Link>
            </li>
            <li>
              <Link to="/pricing" className="text-on-dark-soft transition-colors hover:text-on-dark">
                Pricing
              </Link>
            </li>
            <li>
              <Link to="/demo" className="text-on-dark-soft transition-colors hover:text-on-dark">
                Interactive demo
              </Link>
            </li>
          </ul>
        </div>

        <div>
          <p className="text-micro-cap uppercase text-on-dark">Account</p>
          <ul className="mt-3 space-y-2 text-caption">
            <li>
              <Link to="/about" className="text-on-dark-soft transition-colors hover:text-on-dark">
                About
              </Link>
            </li>
            <li>
              <Link to="/sign-in" className="text-on-dark-soft transition-colors hover:text-on-dark">
                Sign in
              </Link>
            </li>
            <li>
              <Link to="/sign-up" className="text-on-dark-soft transition-colors hover:text-on-dark">
                Get started
              </Link>
            </li>
          </ul>
        </div>
      </div>

      <div className="border-t border-white/10">
        <div className="mx-auto flex w-full max-w-6xl flex-col gap-2 px-4 py-5 text-caption text-on-dark-soft sm:flex-row sm:items-center sm:justify-between sm:px-6">
          <p>Ledgerline · Payment reconciliation</p>
          <p>Support: contact your workspace administrator.</p>
        </div>
      </div>
    </footer>
  )
}
