import { createBrowserRouter } from 'react-router-dom'
import { AppLayout } from '@app/components/layout/AppLayout'
import { NotFoundPage } from '@app/components/layout/NotFoundPage'
import { RequireAuth } from '@app/components/layout/RequireAuth'
import { PageSpinner } from '@app/components/ui'
import { isDevBuild } from '@app/config/env'
import { accountRoutes } from '@modules/account'
import { componentLibraryRoutes } from '@modules/component-library'
import { homeRoutes } from '@modules/home'
import { ssoRoutes } from '@modules/sso'

/**
 * The router only assembles: each module owns its routes (`modules/{feature}/routes`) and lazy-loads its pages. The SSO hand-off (`/sso`) is
 * outside the guard; every other page needs a session (`RequireAuth` sends a visitor without one to the SSO Login app). A page of the head-office
 * menu that is not built yet falls to `NotFoundPage`, which shows "Under Development" with the menu entry's title (phase HeadOffice 01).
 */
export const router = createBrowserRouter([
  ...ssoRoutes.map((route) => ({ ...route, HydrateFallback: PageSpinner })),
  {
    element: <RequireAuth />,
    HydrateFallback: PageSpinner,
    children: [
      {
        path: '/',
        element: <AppLayout />,
        children: [
          ...homeRoutes,
          ...accountRoutes,
          // The Component Library (`/components`) exists only in a development build (frontend-standards F-5).
          ...(isDevBuild ? componentLibraryRoutes : []),
          { path: '*', element: <NotFoundPage /> },
        ],
      },
    ],
  },
])
