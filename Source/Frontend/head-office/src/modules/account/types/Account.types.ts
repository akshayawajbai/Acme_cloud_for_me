/** The body of `Authentication/ChangePassword` (signed in): the current password and the new password typed twice. */
export interface ChangePasswordInput {
  currentPassword: string
  newPassword: string
  confirmPassword: string
}

/** The values of the change password form. */
export interface ChangePasswordFormValues {
  currentPassword: string
  newPassword: string
  confirmPassword: string
}
