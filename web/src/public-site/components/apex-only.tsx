import type { ReactNode } from 'react'
import { Navigate } from 'react-router-dom'
import { useSession } from '@/lib/session'
import { apexOrigin, isApexHost, tenantSlugFromHostname } from '@/lib/workspace-url'

// Marketing pages belong on the apex host only (Slack / Notion-style subdomain
// tenancy). On a tenant subdomain, send the user into the workspace surface
// instead of rendering the public site — including after logout + browser Back.
export function ApexOnly({ children }: { children: ReactNode }) {
  const session = useSession()
  const onApex = typeof window === 'undefined' ? true : isApexHost()
  const slug =
    typeof window === 'undefined' ? null : tenantSlugFromHostname(window.location.hostname)

  if (onApex || !slug) {
    return <>{children}</>
  }

  if (session?.tenantSlug) {
    return <Navigate to="/dashboard" replace />
  }

  return <Navigate to="/sign-in" replace />
}

export function ApexSignupOnly({ children }: { children: ReactNode }) {
  const onApex = typeof window === 'undefined' ? true : isApexHost()

  if (onApex) {
    return <>{children}</>
  }

  const origin = typeof window !== 'undefined' ? apexOrigin() : null
  if (origin && typeof window !== 'undefined') {
    window.location.replace(`${origin}/sign-up`)
    return null
  }

  return <Navigate to="/sign-in" replace />
}
