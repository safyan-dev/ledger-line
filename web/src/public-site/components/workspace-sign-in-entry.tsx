import { useState, type FormEvent } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { useQueryClient } from '@tanstack/react-query'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { ArrowRight, CircleAlert, Eye, EyeOff, Loader2 } from 'lucide-react'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'
import { ApiError, errorMessage } from '@/lib/api-client'
import { loginRequest } from '@/lib/auth-api'
import { clearSession, saveSession, sessionFromAuth } from '@/lib/session'
import { getRootDomain, goToWorkspaceSignIn, workspaceDisplayHost } from '@/lib/workspace-url'

const slugSchema = /^[a-z0-9](?:[a-z0-9-]*[a-z0-9])?$/
const LAST_SLUG_KEY = 'ledgerline.lastWorkspaceSlug'

const adminSchema = z.object({
  email: z.string().trim().min(1, 'Enter your email address').email('Enter a valid email address'),
  password: z.string().min(1, 'Enter your password'),
})

type AdminFormValues = z.infer<typeof adminSchema>

function readLastSlug(): string {
  try {
    return window.localStorage.getItem(LAST_SLUG_KEY) ?? ''
  } catch {
    return ''
  }
}

function rememberSlug(slug: string): void {
  try {
    window.localStorage.setItem(LAST_SLUG_KEY, slug)
  } catch {
    // Non-fatal.
  }
}

export function WorkspaceSignInEntry({
  heading = 'Sign in to your workspace',
  description = 'The system cannot know which workspace you belong to until you choose it. Enter your workspace slug — we open your subdomain, then you sign in there.',
}: {
  heading?: string
  description?: string
}) {
  const [slug, setSlug] = useState(() => (typeof window !== 'undefined' ? readLastSlug() : ''))
  const [error, setError] = useState<string | null>(null)
  const [showAdmin, setShowAdmin] = useState(false)
  const root = typeof window !== 'undefined' ? getRootDomain() : null
  const preview = slug && slugSchema.test(slug.trim().toLowerCase()) && root ? workspaceDisplayHost(slug.trim().toLowerCase()) : null

  const onSubmit = (event: FormEvent) => {
    event.preventDefault()
    setError(null)
    const next = slug.trim().toLowerCase()
    if (next.length < 2 || next.length > 40 || !slugSchema.test(next)) {
      setError('Use a valid workspace slug (lowercase letters, numbers, hyphens).')
      return
    }
    rememberSlug(next)
    if (!goToWorkspaceSignIn(next)) {
      setError(
        root
          ? 'Could not open that workspace URL. Check the slug and try again.'
          : 'Workspace URLs are not configured for this host. Set VITE_ROOT_DOMAIN, or open the marketing site on localhost.',
      )
    }
  }

  return (
    <div className="space-y-8">
      <div className="space-y-2">
        <h1 className="text-2xl font-medium tracking-tight text-foreground">{heading}</h1>
        <p className="text-sm leading-6 text-muted-foreground">{description}</p>
      </div>

      <ol className="space-y-2 rounded-lg border bg-card px-3.5 py-3 text-caption text-muted-foreground">
        <li>
          <span className="font-medium text-foreground">1.</span> Enter the workspace slug you chose at signup
        </li>
        <li>
          <span className="font-medium text-foreground">2.</span> We take you to{' '}
          <span className="font-mono text-foreground">{`{slug || 'your-team'}.${root ?? 'your-domain'}`}</span>
        </li>
        <li>
          <span className="font-medium text-foreground">3.</span> Sign in with email and password on that host
        </li>
      </ol>

      <form className="space-y-5" onSubmit={onSubmit} noValidate>
        <div className="space-y-1.5">
          <Label htmlFor="workspace-slug">Workspace slug</Label>
          <Input
            id="workspace-slug"
            name="workspace-slug"
            autoComplete="organization"
            autoFocus
            placeholder="northwind"
            value={slug}
            onChange={(event) => setSlug(event.target.value.toLowerCase())}
            aria-invalid={Boolean(error)}
          />
          {preview ? (
            <p className="text-xs text-muted-foreground">
              Continues to <span className="font-medium text-foreground">{preview}/sign-in</span>
            </p>
          ) : root ? (
            <p className="text-xs text-muted-foreground">
              Example: <span className="font-medium text-foreground">your-team.{root}</span>
            </p>
          ) : null}
        </div>

        {error ? (
          <div
            role="alert"
            aria-live="polite"
            className="flex items-start gap-2 rounded-md border border-destructive/20 bg-destructive/10 px-3 py-2 text-xs text-destructive"
          >
            <CircleAlert className="mt-0.5 size-3.5 shrink-0" aria-hidden />
            <span>{error}</span>
          </div>
        ) : null}

        <Button className="w-full" size="lg" type="submit">
          Continue to your workspace
          <ArrowRight className="size-4" aria-hidden />
        </Button>
      </form>

      <p className="text-center text-sm text-muted-foreground">
        New to Ledgerline?{' '}
        <Link to="/sign-up" className="font-medium text-link hover:underline">
          Create a workspace
        </Link>
      </p>

      <div className="border-t border-border/70 pt-6">
        <button
          type="button"
          className="text-xs font-medium text-muted-foreground underline-offset-4 hover:text-foreground hover:underline"
          onClick={() => setShowAdmin((open) => !open)}
          aria-expanded={showAdmin}
        >
          {showAdmin ? 'Hide platform administrator sign in' : 'Platform administrator sign in'}
        </button>
        {showAdmin ? <PlatformAdminSignIn /> : null}
      </div>
    </div>
  )
}

function PlatformAdminSignIn() {
  const navigate = useNavigate()
  const queryClient = useQueryClient()
  const [formError, setFormError] = useState<string | null>(null)
  const [showPassword, setShowPassword] = useState(false)
  const form = useForm<AdminFormValues>({
    resolver: zodResolver(adminSchema),
    defaultValues: { email: '', password: '' },
  })

  const onSubmit = form.handleSubmit(async (values) => {
    setFormError(null)
    try {
      const response = await loginRequest(values.email, values.password)
      queryClient.clear()

      if (response.user.isPlatformAdmin && !response.tenant) {
        saveSession(sessionFromAuth(response, null))
        navigate('/platform', { replace: true })
        return
      }

      if (response.tenant) {
        clearSession()
        setFormError('Use Continue to your workspace above, then sign in on your subdomain.')
        return
      }

      clearSession()
      setFormError('This account is not a platform administrator.')
    } catch (error) {
      if (error instanceof ApiError && error.status === 401) {
        setFormError('Email or password is incorrect.')
        return
      }
      if (error instanceof ApiError && error.code === 'auth.tenant_required') {
        setFormError('Workspace members must sign in on their workspace subdomain. Use the slug form above.')
        return
      }
      setFormError(errorMessage(error))
    }
  })

  return (
    <form className="mt-4 space-y-4" onSubmit={onSubmit} noValidate>
      <div className="space-y-1.5">
        <Label htmlFor="platform-email">Email</Label>
        <Input
          id="platform-email"
          type="email"
          autoComplete="username"
          aria-invalid={Boolean(form.formState.errors.email)}
          {...form.register('email')}
        />
      </div>
      <div className="space-y-1.5">
        <Label htmlFor="platform-password">Password</Label>
        <div className="relative">
          <Input
            id="platform-password"
            type={showPassword ? 'text' : 'password'}
            autoComplete="current-password"
            className="pr-10"
            aria-invalid={Boolean(form.formState.errors.password)}
            {...form.register('password')}
          />
          <button
            type="button"
            onClick={() => setShowPassword((visible) => !visible)}
            className="absolute inset-y-0 right-0 flex w-10 items-center justify-center rounded-r-md text-muted-foreground transition-colors hover:text-foreground focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring/60"
            aria-label={showPassword ? 'Hide password' : 'Show password'}
          >
            {showPassword ? <EyeOff className="size-4" aria-hidden /> : <Eye className="size-4" aria-hidden />}
          </button>
        </div>
      </div>
      {formError ? (
        <div
          role="alert"
          className="flex items-start gap-2 rounded-md border border-destructive/20 bg-destructive/10 px-3 py-2 text-xs text-destructive"
        >
          <CircleAlert className="mt-0.5 size-3.5 shrink-0" aria-hidden />
          <span>{formError}</span>
        </div>
      ) : null}
      <Button className="w-full" type="submit" disabled={form.formState.isSubmitting}>
        {form.formState.isSubmitting ? (
          <>
            <Loader2 className="size-4 animate-spin motion-reduce:animate-none" aria-hidden />
            Signing in…
          </>
        ) : (
          'Sign in to platform'
        )}
      </Button>
    </form>
  )
}
