import { z } from 'zod'

/** The password limit of the Auth API (`AuthenticationLimits.PasswordMaxLength`); the API validator of `ChangePassword` is authoritative. */
export const ACCOUNT_FIELD_LIMITS = Object.freeze({ password: 100 } as const)

/** The texts of the form: the same texts as the Auth API validator. */
export const ACCOUNT_MESSAGES = Object.freeze({
  passwordRequired: 'Password Is Required.',
  passwordTooLong: 'Password Is Too Long.',
  newPasswordRequired: 'New Password Is Required.',
  newPasswordPolicy: 'Password Must Be 8-10 Characters Long With At Least One Numeric, 1 Alphabet And 1 Special Character.',
  confirmPasswordRequired: 'Confirm New Password Is Required.',
  confirmPasswordMismatch: 'The Confirm New Password Must Match The New Password Entry.',
} as const)

/** The hint of the new password. */
export const ACCOUNT_PASSWORD_HINT = 'At least 8 characters with a letter, a digit and one of $ @ ! % ^ ( ) * # ? &.'

/**
 * The legacy password rule (`ChangePassword.aspx`): at least 8 characters with a letter, a digit and a special character, only those characters. The
 * legacy class `[$@$!%^()-*#?&]` holds the range `)-*`, so the specials are `$ @ ! % ^ ( ) * # ? &` and a hyphen is not allowed.
 */
const PASSWORD_PATTERN = /^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@!%^()*#?&])[A-Za-z\d$@!%^()*#?&]{8,}$/

/** The change password form: the current password, the new password with the legacy rule, and the new password again. */
export const changePasswordSchema = z
  .object({
    currentPassword: z.string().min(1, ACCOUNT_MESSAGES.passwordRequired).max(ACCOUNT_FIELD_LIMITS.password, ACCOUNT_MESSAGES.passwordTooLong),
    newPassword: z
      .string()
      .min(1, ACCOUNT_MESSAGES.newPasswordRequired)
      .max(ACCOUNT_FIELD_LIMITS.password, ACCOUNT_MESSAGES.passwordTooLong)
      .regex(PASSWORD_PATTERN, ACCOUNT_MESSAGES.newPasswordPolicy),
    confirmPassword: z.string().min(1, ACCOUNT_MESSAGES.confirmPasswordRequired),
  })
  .superRefine((values, ctx) => {
    if (values.confirmPassword !== '' && values.confirmPassword !== values.newPassword) ctx.addIssue({ code: 'custom', path: ['confirmPassword'], message: ACCOUNT_MESSAGES.confirmPasswordMismatch })
  })
