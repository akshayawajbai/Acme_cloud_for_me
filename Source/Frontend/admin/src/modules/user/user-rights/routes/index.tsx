import type { RouteObject } from 'react-router-dom'
import { routeAccess } from '@app/routes/routeAccess'
import { USER_RIGHTS_PATHS } from '../utils/userRightsUtils'

/** The User Rights page (inside the signed-in layout). */
export const userRightsRoutes: RouteObject[] = [
  { path: USER_RIGHTS_PATHS.page, handle: routeAccess('User.UserRights'), lazy: async () => ({ Component: (await import('../pages/UserRightsPage')).default }) },
]
