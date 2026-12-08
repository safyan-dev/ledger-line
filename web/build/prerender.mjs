import { mkdir, readFile, writeFile } from 'node:fs/promises'
import path from 'node:path'
import { fileURLToPath } from 'node:url'
import {
  OG_IMAGE_PATH,
  SITE_NAME,
  SITE_URL,
  absoluteUrl,
  publicPages,
  render,
  structuredDataFor,
} from '../dist-ssr/entry-server.js'

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..')
const dist = path.join(root, 'dist')
const template = await readFile(path.join(dist, 'index.html'), 'utf8')

const escapeHtml = (value) =>
  value
    .replaceAll('&', '&amp;')
    .replaceAll('<', '&lt;')
    .replaceAll('>', '&gt;')
    .replaceAll('"', '&quot;')

const escapeAttribute = (value) => escapeHtml(value).replaceAll("'", '&#39;')

function headTags(page) {
  const canonical = absoluteUrl(page.path)
  const image = absoluteUrl(OG_IMAGE_PATH)
  const description = escapeAttribute(page.description)
  const robots = page.noindex ? 'noindex,nofollow' : 'index,follow'
  const jsonLd = structuredDataFor(page.key)
    .map(
      (schema) =>
        `<script type="application/ld+json" data-public-seo>${JSON.stringify(schema).replaceAll('<', '\\u003c')}</script>`,
    )
    .join('\n    ')

  return `
    <meta name="prerendered-path" content="${escapeAttribute(page.path)}" />
    <meta name="robots" content="${robots}" data-public-seo />
    <meta name="description" content="${description}" data-public-seo />
    <link rel="canonical" href="${canonical}" data-public-seo />
    <meta property="og:site_name" content="${SITE_NAME}" data-public-seo />
    <meta property="og:type" content="website" data-public-seo />
    <meta property="og:title" content="${escapeAttribute(page.ogTitle ?? page.title)}" data-public-seo />
    <meta property="og:description" content="${description}" data-public-seo />
    <meta property="og:url" content="${canonical}" data-public-seo />
    <meta property="og:image" content="${image}" data-public-seo />
    <meta property="og:image:alt" content="${SITE_NAME} payment reconciliation" data-public-seo />
    <meta property="og:image:width" content="1200" data-public-seo />
    <meta property="og:image:height" content="630" data-public-seo />
    <meta name="twitter:card" content="summary_large_image" data-public-seo />
    <meta name="twitter:title" content="${escapeAttribute(page.ogTitle ?? page.title)}" data-public-seo />
    <meta name="twitter:description" content="${description}" data-public-seo />
    <meta name="twitter:image" content="${image}" data-public-seo />
    ${jsonLd}`.trimEnd()
}

function pageHtml(page) {
  const appHtml = render(page.path)
  let html = template

  html = html.replace('<div id="root"><!--app-html-->', `<div id="root">${appHtml}`)
  html = html.replace(/<!--boot-start-->[\s\S]*?<!--boot-end-->/, '')
  html = html.replace(/<title>[\s\S]*?<\/title>/, `<title>${escapeHtml(page.title)}</title>`)
  html = html.replace(/<meta[^>]*name="description"[^>]*>/, '')
  html = html.replace('</head>', `${headTags(page)}\n  </head>`)

  return html
}

for (const page of publicPages) {
  const html = pageHtml(page)
  const target = page.path === '/' ? path.join(dist, 'index.html') : path.join(dist, page.path, 'index.html')
  await mkdir(path.dirname(target), { recursive: true })
  await writeFile(target, html)
}

const sitemap = `<?xml version="1.0" encoding="UTF-8"?>
<urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9">
${publicPages
  .map(
    (page) => `  <url>
    <loc>${absoluteUrl(page.path)}</loc>
    <changefreq>monthly</changefreq>
    <priority>${page.key === 'home' ? '1.0' : '0.8'}</priority>
  </url>`,
  )
  .join('\n')}
</urlset>
`

const robots = `User-agent: *
Allow: /
Disallow: /sign-in
Disallow: /sign-up
Disallow: /forgot-password
Disallow: /reset-password
Disallow: /confirm-email
Disallow: /accept-invitation
Disallow: /dashboard
Disallow: /orders
Disallow: /payments
Disallow: /webhooks
Disallow: /reconciliation
Disallow: /audit
Disallow: /reports
Disallow: /settings
Disallow: /account
Disallow: /team
Disallow: /subscription
Disallow: /support
Disallow: /platform

Sitemap: ${SITE_URL}/sitemap.xml
`

await writeFile(path.join(dist, 'sitemap.xml'), sitemap)
await writeFile(path.join(dist, 'robots.txt'), robots)

console.log(`Prerendered ${publicPages.length} public pages for ${SITE_URL}.`)
