import { StrictMode } from 'react'
import { createRoot, hydrateRoot } from 'react-dom/client'
import '@fontsource-variable/inter'
import '@fontsource-variable/cormorant-garamond'
import './index.css'
import { AppProviders } from '@/app/providers'
import { AppRouter } from '@/app/router'
import { consumeHandoff } from '@/lib/session-handoff'
import { applyTheme, resolveTheme, watchSystemTheme } from '@/lib/theme'

// Restore a session handed over from another workspace origin before React
// mounts, so the first render already sees it.
consumeHandoff()

// index.html applied the theme pre-paint; re-apply so the in-page state (meta
// colour, colorScheme) matches, then keep following the OS while on `system`.
applyTheme(resolveTheme())
watchSystemTheme()

document.getElementById('boot')?.remove()

const container = document.getElementById('root')!
const prerenderedPath = document
  .querySelector<HTMLMetaElement>('meta[name="prerendered-path"]')
  ?.getAttribute('content')
const currentPath = window.location.pathname.replace(/\/+$/, '') || '/'
const app = (
  <StrictMode>
    <AppProviders>
      <AppRouter />
    </AppProviders>
  </StrictMode>
)

if (prerenderedPath === currentPath) {
  hydrateRoot(container, app)
} else {
  createRoot(container).render(app)
}
