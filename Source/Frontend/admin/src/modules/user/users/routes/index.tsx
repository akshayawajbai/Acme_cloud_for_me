import type { RouteObject } from 'react-router-dom'
import { routeAccess } from '@app/routes/routeAccess'
import { USER_MENU_CODE, USER_PATHS } from '../utils/userUtils'

/** The user pages (inside the signed-in layout): the list (User.Users View), and the add / edit form (Add / Edit; the edited user's id travels in the router state). */
export const usersRoutes: RouteObject[] = [
  { path: USER_PATHS.list, handle: routeAccess(USER_MENU_CODE), lazy: async () => ({ Component: (await import('../pages/UserListPage')).default }) },
  { path: USER_PATHS.add, handle: routeAccess(USER_MENU_CODE, 'Add'), lazy: async () => ({ Component: (await import('../pages/UserFormPage')).default }) },
  { path: USER_PATHS.edit, handle: routeAccess(USER_MENU_CODE, 'Edit'), lazy: async () => ({ Component: (await import('../pages/UserFormPage')).default }) },
]
