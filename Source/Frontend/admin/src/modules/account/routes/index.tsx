import type { RouteObject } from 'react-router-dom'
import { ACCOUNT_PATHS } from '../utils/accountUtils'

/** The account pages of the signed-in user (inside the signed-in layout): Change Password and My Profile. */
export const accountRoutes: RouteObject[] = [
  { path: ACCOUNT_PATHS.changePassword, lazy: async () => ({ Component: (await import('../pages/ChangePasswordPage')).default }) },
  { path: ACCOUNT_PATHS.myProfile, lazy: async () => ({ Component: (await import('../pages/MyProfilePage')).default }) },
]
