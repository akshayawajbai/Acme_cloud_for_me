import type { RouteObject } from 'react-router-dom'
import { AUTHENTICATION_PATHS } from '../utils/authenticationUtils'

/** The screen of the SSO Login app: Sign In with the head office code (phase HeadOffice 01). Forgot Password for head-office users is a later phase. */
export const authenticationRoutes: RouteObject[] = [
  { path: AUTHENTICATION_PATHS.login, lazy: async () => ({ Component: (await import('../pages/LoginPage')).default }) },
]
