import { useEffect } from 'react'
import {
  OG_IMAGE_PATH,
  SITE_NAME,
  absoluteUrl,
  publicPageMeta,
  structuredDataFor,
  type PublicPageKey,
} from '@/public-site/seo/site'

const MANAGED = 'data-public-seo'

function upsertMeta(attribute: 'name' | 'property', key: string, content: string) {
  let element = document.head.querySelector<HTMLMetaElement>(`meta[${attribute}="${key}"]`)
  if (!element) {
    element = document.createElement('meta')
    element.setAttribute(attribute, key)
    document.head.appendChild(element)
  }
  element.setAttribute('content', content)
  element.setAttribute(MANAGED, '')
}

function upsertLink(rel: string, href: string) {
  let element = document.head.querySelector<HTMLLinkElement>(`link[rel="${rel}"]`)
  if (!element) {
    element = document.createElement('link')
    element.setAttribute('rel', rel)
    document.head.appendChild(element)
  }
  element.setAttribute('href', href)
  element.setAttribute(MANAGED, '')
}

function removeManaged() {
  document.head.querySelectorAll(`[${MANAGED}]`).forEach((element) => element.remove())
}

export function usePublicPageMeta(page: PublicPageKey) {
  useEffect(() => {
    const meta = publicPageMeta[page]
    const canonical = absoluteUrl(meta.path)
    const image = absoluteUrl(OG_IMAGE_PATH)

    removeManaged()

    document.title = meta.title
    upsertMeta('name', 'description', meta.description)
    upsertMeta('name', 'robots', meta.noindex ? 'noindex,nofollow' : 'index,follow')
    upsertMeta('property', 'og:site_name', SITE_NAME)
    upsertMeta('property', 'og:type', 'website')
    upsertMeta('property', 'og:title', meta.ogTitle ?? meta.title)
    upsertMeta('property', 'og:description', meta.description)
    upsertMeta('property', 'og:url', canonical)
    upsertMeta('property', 'og:image', image)
    upsertMeta('property', 'og:image:alt', `${SITE_NAME} payment reconciliation`)
    upsertMeta('property', 'og:image:width', '1200')
    upsertMeta('property', 'og:image:height', '630')
    upsertMeta('name', 'twitter:card', 'summary_large_image')
    upsertMeta('name', 'twitter:title', meta.ogTitle ?? meta.title)
    upsertMeta('name', 'twitter:description', meta.description)
    upsertMeta('name', 'twitter:image', image)
    upsertLink('canonical', canonical)

    structuredDataFor(page).forEach((schema) => {
      const script = document.createElement('script')
      script.type = 'application/ld+json'
      script.setAttribute(MANAGED, '')
      script.textContent = JSON.stringify(schema)
      document.head.appendChild(script)
    })

    return removeManaged
  }, [page])
}

export function useNoIndex() {
  useEffect(() => {
    removeManaged()
    let robots = document.head.querySelector<HTMLMetaElement>('meta[name="robots"]')
    if (!robots) {
      robots = document.createElement('meta')
      robots.setAttribute('name', 'robots')
      document.head.appendChild(robots)
    }
    robots.setAttribute('content', 'noindex,nofollow')

    return () => {
      robots?.setAttribute('content', 'index,follow')
    }
  }, [])
}

export function PageMeta({ page }: { page: PublicPageKey }) {
  usePublicPageMeta(page)
  return null
}
