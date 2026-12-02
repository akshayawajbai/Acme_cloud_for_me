import { createBrowserRouter } from 'react-router-dom'
import { AppLayout } from '@app/components/layout/AppLayout'
import { NotFoundPage } from '@app/components/layout/NotFoundPage'
import { RequireAuth } from '@app/components/layout/RequireAuth'
import { PageSpinner } from '@app/components/ui'
import { isDevBuild } from '@app/config/env'
import { ACCOUNT_PATHS, accountRoutes } from '@modules/account'
import { authenticationRoutes } from '@modules/authentication'
import { componentLibraryRoutes } from '@modules/component-library'
import { homeRoutes } from '@modules/home'
import { replyTicketRoutes } from '@modules/reply-ticket'
import { userRightsRoutes } from '@modules/user/user-rights'
import { userRolesRoutes } from '@modules/user/user-roles'
import { usersRoutes } from '@modules/user/users'

/**
 * The router only assembles: each module owns its routes (`modules/{feature}/routes`) and lazy-loads its pages. The portal's own Sign In and Forgot
 * Password (`/login`, `/forgot-password`) are outside the guard; every other page needs a session (`RequireAuth` sends a
 * visitor without one to Sign In, `appConfig.signInPath`, and a user who must change the password to Change Password).
 */
export const router = createBrowserRouter([
  ...authenticationRoutes.map((route) => ({ ...route, HydrateFallback: PageSpinner })),
  {
    element: <RequireAuth passwordChangePath={ACCOUNT_PATHS.changePassword} />,
    HydrateFallback: PageSpinner,
    children: [
      {
        path: '/',
        element: <AppLayout />,
        children: [
          ...homeRoutes,
          ...usersRoutes,
          ...userRolesRoutes,
          ...userRightsRoutes,
          ...replyTicketRoutes,
          ...accountRoutes,
          // The Component Library (`/components`) exists only in a development build (frontend-standards F-5).
          ...(isDevBuild ? componentLibraryRoutes : []),
          { path: '*', element: <NotFoundPage /> },
        ],
      },
    ],
  },
])
