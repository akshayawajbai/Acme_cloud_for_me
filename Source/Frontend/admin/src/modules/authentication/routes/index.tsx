import type { RouteObject } from 'react-router-dom'
import { AUTHENTICATION_PATHS } from '../utils/authenticationUtils'

/**
 * The sign-in screens of the Admin portal (outside the signed-in layout): Sign In and Forgot Password (the four legacy steps on one page).
 * `AUTHENTICATION_PATHS.login` is the `signInPath` of `app.config.ts`.
 */
export const authenticationRoutes: RouteObject[] = [
  { path: AUTHENTICATION_PATHS.login, lazy: async () => ({ Component: (await import('../pages/LoginPage')).default }) },
  { path: AUTHENTICATION_PATHS.forgot, lazy: async () => ({ Component: (await import('../pages/ForgotPasswordPage')).default }) },
]
