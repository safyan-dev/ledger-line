import { faqs } from '@/public-site/content'

export const SITE_URL = (import.meta.env.VITE_PUBLIC_SITE_URL ?? 'http://localhost:5173').replace(/\/$/, '')
export const SITE_NAME = 'Ledgerline'
export const SITE_DESCRIPTION =
  'Ledgerline reconciles provider payment events against orders, surfaces exceptions and keeps every decision auditable.'
export const OG_IMAGE_PATH = '/og/ledgerline-og.png'

export type PublicPageKey =
  | 'home'
  | 'product'
  | 'howItWorks'
  | 'useCases'
  | 'pricing'
  | 'about'
  | 'contact'
  | 'privacy'
  | 'terms'

export type PublicPageMeta = {
  key: PublicPageKey
  path: string
  title: string
  description: string
  ogTitle?: string
  noindex?: boolean
}

export const publicPageMeta: Record<PublicPageKey, PublicPageMeta> = {
  home: {
    key: 'home',
    path: '/',
    title: 'Ledgerline — Payment reconciliation for finance and operations',
    description:
      'Match provider payment events to orders, surface duplicates and discrepancies, and give finance one auditable review queue.',
  },
  product: {
    key: 'product',
    path: '/product',
    title: 'Product — Payments, orders, webhooks and reconciliation',
    description:
      'See how Ledgerline tracks payments and orders, processes signed webhook events, reconciles transactions and identifies exceptions.',
  },
  howItWorks: {
    key: 'howItWorks',
    path: '/how-it-works',
    title: 'How Ledgerline reconciles payments against orders',
    description:
      'Follow the reconciliation pipeline from order capture and webhook ingestion through matching, classification and review.',
  },
  useCases: {
    key: 'useCases',
    path: '/use-cases',
    title: 'Use cases for payment reconciliation',
    description:
      'Practical reconciliation workflows for finance, operations and analysts who need to know which orders are actually paid.',
  },
  pricing: {
    key: 'pricing',
    path: '/pricing',
    title: 'Pricing — Ledgerline plans and usage limits',
    description:
      'Compare live Ledgerline plans, usage limits and reconciliation capabilities. Start free and move up as payment volume grows.',
  },
  about: {
    key: 'about',
    path: '/about',
    title: 'About Ledgerline — Payment reconciliation built for auditability',
    description:
      'Why Ledgerline exists, who it is for and the product principles behind a reconciliation workspace finance teams can defend.',
  },
  contact: {
    key: 'contact',
    path: '/contact',
    title: 'Contact Ledgerline',
    description: 'Contact the Ledgerline team about product questions, workspace support or security concerns.',
  },
  privacy: {
    key: 'privacy',
    path: '/privacy',
    title: 'Privacy Policy — Ledgerline',
    description: 'How Ledgerline handles information in the current workspace and public website.',
  },
  terms: {
    key: 'terms',
    path: '/terms',
    title: 'Terms of Service — Ledgerline',
    description: 'The terms that apply to the Ledgerline public website and workspace.',
  },
}

export const publicPages = Object.values(publicPageMeta)

export function absoluteUrl(path: string): string {
  if (path === '/') return `${SITE_URL}/`
  return `${SITE_URL}${path.startsWith('/') ? path : `/${path}`}`
}

export function ogImageUrl(): string {
  return absoluteUrl(OG_IMAGE_PATH)
}

export function organizationSchema() {
  return {
    '@context': 'https://schema.org',
    '@type': 'Organization',
    name: SITE_NAME,
    url: absoluteUrl('/'),
    logo: absoluteUrl('/brand/logo.svg'),
    description: SITE_DESCRIPTION,
  }
}

export function softwareApplicationSchema() {
  return {
    '@context': 'https://schema.org',
    '@type': 'SoftwareApplication',
    name: SITE_NAME,
    applicationCategory: 'FinanceApplication',
    operatingSystem: 'Web',
    url: absoluteUrl('/'),
    description: SITE_DESCRIPTION,
  }
}

export function faqPageSchema() {
  return {
    '@context': 'https://schema.org',
    '@type': 'FAQPage',
    mainEntity: faqs.map((faq) => ({
      '@type': 'Question',
      name: faq.question,
      acceptedAnswer: {
        '@type': 'Answer',
        text: faq.answer,
      },
    })),
  }
}

export function breadcrumbSchema(page: PublicPageMeta) {
  return {
    '@context': 'https://schema.org',
    '@type': 'BreadcrumbList',
    itemListElement: [
      {
        '@type': 'ListItem',
        position: 1,
        name: 'Home',
        item: absoluteUrl('/'),
      },
      {
        '@type': 'ListItem',
        position: 2,
        name: page.title,
        item: absoluteUrl(page.path),
      },
    ],
  }
}

export function structuredDataFor(page: PublicPageKey) {
  const data: object[] = [organizationSchema(), softwareApplicationSchema()]
  if (page === 'home') data.push(faqPageSchema())
  if (!['home', 'contact', 'privacy', 'terms'].includes(page)) {
    data.push(breadcrumbSchema(publicPageMeta[page]))
  }
  return data
}
