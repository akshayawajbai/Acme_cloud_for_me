import type { RouteObject } from 'react-router-dom'
import { routeAccess } from '@app/routes/routeAccess'
import { USER_ROLE_MENU_CODE, USER_ROLE_PATHS } from '../utils/userRoleUtils'

/** The User Role page (inside the signed-in layout); add and rename are a dialog on it. */
export const userRolesRoutes: RouteObject[] = [
  { path: USER_ROLE_PATHS.list, handle: routeAccess(USER_ROLE_MENU_CODE), lazy: async () => ({ Component: (await import('../pages/UserRoleListPage')).default }) },
]
