import { useSyncExternalStore } from 'react'

// Theme lives in three places, in priority order:
//   1. the user's explicit choice (localStorage)
//   2. the OS preference (`prefers-color-scheme`)
//   3. light, so a fresh install is predictable
//
// The choice is applied by toggling `.dark` on <html>. The token block in
// index.css keys off that class (`@custom-variant dark`), so every colour
// utility follows automatically.

export type ThemeChoice = 'light' | 'dark' | 'system'
export type ResolvedTheme = 'light' | 'dark'

const STORAGE_KEY = 'ledgerline.theme'

const listeners = new Set<() => void>()
let cachedChoice: ThemeChoice | undefined

function readChoice(): ThemeChoice {
  try {
    const raw = window.localStorage.getItem(STORAGE_KEY)
    if (raw === 'light' || raw === 'dark' || raw === 'system') return raw
  } catch {
    // Storage can be unavailable (private mode, blocked cookies): fall through.
  }
  return 'system'
}

export function getThemeChoice(): ThemeChoice {
  if (cachedChoice === undefined) cachedChoice = readChoice()
  return cachedChoice
}

function systemTheme(): ResolvedTheme {
  if (typeof window === 'undefined' || !window.matchMedia) return 'light'
  return window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light'
}

export function resolveTheme(choice: ThemeChoice = getThemeChoice()): ResolvedTheme {
  return choice === 'system' ? systemTheme() : choice
}

// Applied before first paint by the inline script in index.html, and again here
// for the SPA lifetime. Kept idempotent so either path can run first.
export function applyTheme(theme: ResolvedTheme): void {
  const root = document.documentElement
  root.classList.toggle('dark', theme === 'dark')

  // Keep the browser chrome (mobile address bar, PWA title bar) in step with
  // the page, otherwise it stays brand-coloured while the app is dark.
  const meta = document.querySelector<HTMLMetaElement>('meta[name="theme-color"]')
  if (meta) meta.content = theme === 'dark' ? '#181715' : '#faf9f5'

  root.style.colorScheme = theme
}

function emit(): void {
  cachedChoice = readChoice()
  applyTheme(resolveTheme(cachedChoice))
  for (const listener of listeners) listener()
}

export function setThemeChoice(choice: ThemeChoice): void {
  try {
    if (choice === 'system') window.localStorage.removeItem(STORAGE_KEY)
    else window.localStorage.setItem(STORAGE_KEY, choice)
  } catch {
    // Non-fatal: the theme still applies for this session.
  }
  emit()
}

export function toggleTheme(): ResolvedTheme {
  const next: ResolvedTheme = resolveTheme() === 'dark' ? 'light' : 'dark'
  setThemeChoice(next)
  return next
}

export function subscribeTheme(listener: () => void): () => void {
  listeners.add(listener)
  return () => listeners.delete(listener)
}

export function useThemeChoice(): ThemeChoice {
  return useSyncExternalStore(subscribeTheme, getThemeChoice, () => 'system')
}

export function useResolvedTheme(): ResolvedTheme {
  const choice = useThemeChoice()
  return resolveTheme(choice)
}

// Follow the OS while the choice is `system`, so the app changes with the
// desktop setting instead of freezing at whatever it was when the tab opened.
export function watchSystemTheme(): void {
  if (typeof window === 'undefined' || !window.matchMedia) return

  window.matchMedia('(prefers-color-scheme: dark)').addEventListener('change', () => {
    if (getThemeChoice() === 'system') applyTheme(systemTheme())
  })
}
