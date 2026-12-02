import type { RouteObject } from 'react-router-dom'
import { routeAccess } from '@app/routes/routeAccess'

/** The home page of the portal (inside the signed-in layout). */
export const homeRoutes: RouteObject[] = [
  { index: true, handle: routeAccess('Home'), lazy: async () => ({ Component: (await import('../pages/DashboardPage')).default }) },
]
