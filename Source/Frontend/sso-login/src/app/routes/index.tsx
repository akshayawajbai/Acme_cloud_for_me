import { createBrowserRouter, Navigate, useLocation } from 'react-router-dom'
import { PublicLayout } from '@app/components/layout/PublicLayout'
import { PageSpinner } from '@app/components/ui'
import { isDevBuild } from '@app/config/env'
import { authenticationRoutes } from '@modules/authentication'
import { componentLibraryRoutes } from '@modules/component-library'

/** Any other address opens the sign-in page; the query string, which may carry the `returnUrl` of a portal, is kept. */
function ToSignIn() {
  const { search } = useLocation()
  return <Navigate to={{ pathname: '/login', search }} replace />
}

/**
 * The SSO Login app has no signed-in area: it signs the user in and hands them to their portal. The development-only Component Library (`/components`,
 * frontend-standards F-5) is a public page of its own shell (`PublicLayout`), placed before the catch-all; a built bundle has no such route.
 */
export const router = createBrowserRouter([
  ...authenticationRoutes.map((route) => ({ ...route, HydrateFallback: PageSpinner })),
  ...(isDevBuild ? [{ element: <PublicLayout />, HydrateFallback: PageSpinner, children: componentLibraryRoutes }] : []),
  { path: '*', element: <ToSignIn />, HydrateFallback: PageSpinner },
])
