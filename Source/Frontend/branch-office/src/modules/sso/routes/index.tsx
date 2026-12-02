import type { RouteObject } from 'react-router-dom'
import { SSO_CALLBACK_PATH } from '@app/config/sso'

/** The hand-off route of the portal (outside the signed-in layout): the SSO Login app sends the browser here with a one-time code. */
export const ssoRoutes: RouteObject[] = [
  { path: SSO_CALLBACK_PATH, lazy: async () => ({ Component: (await import('../pages/SsoCallbackPage')).default }) },
]
