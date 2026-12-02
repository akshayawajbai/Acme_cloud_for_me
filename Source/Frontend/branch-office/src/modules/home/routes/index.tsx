import type { RouteObject } from 'react-router-dom'

/** The home page of the portal (inside the signed-in layout). */
export const homeRoutes: RouteObject[] = [
  { index: true, lazy: async () => ({ Component: (await import('../pages/DashboardPage')).default }) },
]
