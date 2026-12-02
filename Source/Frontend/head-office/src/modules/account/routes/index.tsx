import type { RouteObject } from 'react-router-dom'
import { ACCOUNT_PATHS } from '../utils/accountUtils'

/**
 * The account page of the signed-in head-office user (inside the signed-in layout): Change Password, on the head office's own database (phase
 * HeadOffice 01). My Profile is not here: its endpoints serve the admin portal only (ADR-021).
 */
export const accountRoutes: RouteObject[] = [
  { path: ACCOUNT_PATHS.changePassword, lazy: async () => ({ Component: (await import('../pages/ChangePasswordPage')).default }) },
]
