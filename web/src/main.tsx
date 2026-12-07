import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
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

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <AppProviders>
      <AppRouter />
    </AppProviders>
  </StrictMode>,
)
