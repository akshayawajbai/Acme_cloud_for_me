import type { ChangePasswordFormValues, ChangePasswordInput } from '../types/Account.types'

/** The route of the module: `changePassword` is the `passwordPath` of `app.config.ts` (the Change Password entry of the account menu). */
export const ACCOUNT_PATHS = Object.freeze({
  changePassword: '/change-password',
} as const)

/** A new change password form. */
export const emptyChangePassword = (): ChangePasswordFormValues => ({ currentPassword: '', newPassword: '', confirmPassword: '' })

/** The body of a change: the three passwords exactly as typed (a password is never trimmed). */
export const toChangePasswordInput = (values: ChangePasswordFormValues): ChangePasswordInput => ({
  currentPassword: values.currentPassword,
  newPassword: values.newPassword,
  confirmPassword: values.confirmPassword,
})
