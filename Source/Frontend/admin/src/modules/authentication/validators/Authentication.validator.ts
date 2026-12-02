import { z } from 'zod'
import type { ResetChannel } from '../types/Authentication.types'

/** The limits of the Auth API (`AuthenticationLimits`: head office code 6, user name 50, password 100, a 4-digit code); its validators are authoritative. */
export const AUTHENTICATION_FIELD_LIMITS = Object.freeze({ headOfficeCode: 6, userName: 50, password: 100, code: 4 } as const)

/** The texts of the forms: the same texts as the Auth API validators. */
export const AUTHENTICATION_MESSAGES = Object.freeze({
  headOfficeCodeRequired: 'Head Office Code Is Required.',
  headOfficeCodeTooLong: 'Head Office Code Is Too Long.',
  userNameRequired: 'User Name Is Required.',
  userNameTooLong: 'User Name Is Too Long.',
  passwordRequired: 'Password Is Required.',
  passwordTooLong: 'Password Is Too Long.',
  newPasswordRequired: 'New Password Is Required.',
  newPasswordPolicy: 'Password Must Be 8-10 Characters Long With At Least One Numeric, 1 Alphabet And 1 Special Character.',
  confirmPasswordRequired: 'Confirm New Password Is Required.',
  confirmPasswordMismatch: 'The Confirm New Password Must Match The New Password Entry.',
  channelRequired: 'Choose SMS Or Email.',
  codeRequired: 'Confirmation Code Is Required.',
  codeFormat: 'Confirmation Code Must Be 4 Digits.',
} as const)

/** The hint of the new password. */
export const AUTHENTICATION_PASSWORD_HINT = 'At least 8 characters with a letter, a digit and one of $ @ ! % ^ ( ) * # ? &.'

/** The channels the Auth API accepts for the confirmation code. */
const RESET_CHANNELS = ['Sms', 'Email'] as const satisfies readonly ResetChannel[]

/**
 * The legacy password rule (`ForgotPassword.aspx`): at least 8 characters with a letter, a digit and a special character, only those characters. The
 * legacy class `[$@$!%^()-*#?&]` holds the range `)-*`, so the specials are `$ @ ! % ^ ( ) * # ? &` and a hyphen is not allowed.
 */
const PASSWORD_PATTERN = /^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@!%^()*#?&])[A-Za-z\d$@!%^()*#?&]{8,}$/

/** The confirmation code: exactly 4 digits. */
const CODE_PATTERN = /^\d{4}$/

const userNameRule = z.string().trim().min(1, AUTHENTICATION_MESSAGES.userNameRequired).max(AUTHENTICATION_FIELD_LIMITS.userName, AUTHENTICATION_MESSAGES.userNameTooLong)

/** The sign-in form: the password rule applies when a password is set, not at sign-in. */
export const signInSchema = z.object({
  headOfficeCode: z.string().trim().min(1, AUTHENTICATION_MESSAGES.headOfficeCodeRequired).max(AUTHENTICATION_FIELD_LIMITS.headOfficeCode, AUTHENTICATION_MESSAGES.headOfficeCodeTooLong),
  userName: userNameRule,
  password: z.string().min(1, AUTHENTICATION_MESSAGES.passwordRequired).max(AUTHENTICATION_FIELD_LIMITS.password, AUTHENTICATION_MESSAGES.passwordTooLong),
})

/** Forgot Password, step 1: the user name. */
export const userNameSchema = z.object({ userName: userNameRule })

/** Forgot Password, step 2: SMS or Email. */
export const resetChannelSchema = z.object({
  channel: z.string().min(1, AUTHENTICATION_MESSAGES.channelRequired).pipe(z.enum(RESET_CHANNELS, { error: AUTHENTICATION_MESSAGES.channelRequired })),
})

/** Forgot Password, step 3: the 4-digit confirmation code. */
export const confirmationCodeSchema = z.object({
  code: z.string().trim().min(1, AUTHENTICATION_MESSAGES.codeRequired).regex(CODE_PATTERN, AUTHENTICATION_MESSAGES.codeFormat),
})

/** Forgot Password, step 4: the new password with the legacy rule, and the new password again. */
export const newPasswordSchema = z
  .object({
    newPassword: z
      .string()
      .min(1, AUTHENTICATION_MESSAGES.newPasswordRequired)
      .max(AUTHENTICATION_FIELD_LIMITS.password, AUTHENTICATION_MESSAGES.passwordTooLong)
      .regex(PASSWORD_PATTERN, AUTHENTICATION_MESSAGES.newPasswordPolicy),
    confirmPassword: z.string().min(1, AUTHENTICATION_MESSAGES.confirmPasswordRequired),
  })
  .superRefine((values, ctx) => {
    if (values.confirmPassword !== '' && values.confirmPassword !== values.newPassword) ctx.addIssue({ code: 'custom', path: ['confirmPassword'], message: AUTHENTICATION_MESSAGES.confirmPasswordMismatch })
  })
