import { Navigate, type RouteObject } from 'react-router-dom'
import { ApexSignupOnly } from '@/public-site/components/apex-only'
import { AuthLayout } from '@/public-site/layout/auth-layout'
import { PublicLayout } from '@/public-site/layout/public-layout'
import { AboutPage } from '@/public-site/pages/about-page'
import { AcceptInvitationPage } from '@/public-site/pages/accept-invitation-page'
import { ConfirmEmailPage } from '@/public-site/pages/confirm-email-page'
import { ContactPage } from '@/public-site/pages/contact-page'
import { ForgotPasswordPage } from '@/public-site/pages/forgot-password-page'
import { HomePage } from '@/public-site/pages/home-page'
import { HowItWorksPage } from '@/public-site/pages/how-it-works-page'
import { PricingPage } from '@/public-site/pages/pricing-page'
import { PrivacyPage } from '@/public-site/pages/privacy-page'
import { ProductPage } from '@/public-site/pages/product-page'
import { ResetPasswordPage } from '@/public-site/pages/reset-password-page'
import { SignInPage } from '@/public-site/pages/sign-in-page'
import { SignUpPage } from '@/public-site/pages/sign-up-page'
import { TermsPage } from '@/public-site/pages/terms-page'
import { UseCasesPage } from '@/public-site/pages/use-cases-page'

export const publicSiteRoutes: RouteObject[] = [
  {
    path: '/',
    element: <PublicLayout />,
    children: [
      { index: true, element: <HomePage /> },
      { path: 'product', element: <ProductPage /> },
      { path: 'how-it-works', element: <HowItWorksPage /> },
      { path: 'use-cases', element: <UseCasesPage /> },
      { path: 'pricing', element: <PricingPage /> },
      { path: 'about', element: <AboutPage /> },
      { path: 'contact', element: <ContactPage /> },
      { path: 'privacy', element: <PrivacyPage /> },
      { path: 'terms', element: <TermsPage /> },
      { path: 'demo', element: <Navigate to="/product#product-experience" replace /> },
    ],
  },
  {
    element: <AuthLayout />,
    children: [
      { path: '/sign-in', element: <SignInPage /> },
      {
        path: '/sign-up',
        element: (
          <ApexSignupOnly>
            <SignUpPage />
          </ApexSignupOnly>
        ),
      },
      { path: '/forgot-password', element: <ForgotPasswordPage /> },
      { path: '/reset-password', element: <ResetPasswordPage /> },
      { path: '/confirm-email', element: <ConfirmEmailPage /> },
      { path: '/accept-invitation', element: <AcceptInvitationPage /> },
    ],
  },
]
