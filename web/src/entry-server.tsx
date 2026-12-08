import { renderToString } from 'react-dom/server'
import { createMemoryRouter, RouterProvider } from 'react-router-dom'
import { AppProviders } from '@/app/providers'
import { publicSiteRoutes } from '@/public-site/routes'
import {
  OG_IMAGE_PATH,
  SITE_DESCRIPTION,
  SITE_NAME,
  SITE_URL,
  absoluteUrl,
  publicPageMeta,
  publicPages,
  structuredDataFor,
} from '@/public-site/seo/site'

export {
  OG_IMAGE_PATH,
  SITE_DESCRIPTION,
  SITE_NAME,
  SITE_URL,
  absoluteUrl,
  publicPageMeta,
  publicPages,
  structuredDataFor,
}

export function render(path: string) {
  const router = createMemoryRouter(publicSiteRoutes, { initialEntries: [path] })
  return renderToString(
    <AppProviders>
      <RouterProvider router={router} />
    </AppProviders>,
  )
}
