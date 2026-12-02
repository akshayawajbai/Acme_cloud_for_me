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

/** The limits of the Auth API `UpdateMyProfile` validator (API.md, phase Admin 02: the legacy profile rules, which differ from the user form). */
export const PROFILE_FIELD_LIMITS = Object.freeze({ firstName: 50, lastName: 50, countryCode: 3, contactNo: 10, emailId: 40, address: 250, notes: 250 } as const)

/** The texts of the profile form: the same texts as the Auth API validator. */
export const PROFILE_MESSAGES = Object.freeze({
  firstNameRequired: 'First Name Is Required.',
  firstNameTooLong: 'First Name Must Be At Most 50 Characters.',
  lastNameTooLong: 'Last Name Must Be At Most 50 Characters.',
  countryCodeTooLong: 'Country Code Must Be At Most 3 Characters.',
  contactNoRequired: 'Mobile Number Is Required.',
  contactNoTooLong: 'Mobile Number Must Be At Most 10 Characters.',
  emailRequired: 'E-Mail Is Required.',
  emailTooLong: 'E-Mail Must Be At Most 40 Characters.',
  emailInvalid: 'Invalid E-Mail.',
  addressTooLong: 'Address Must Be At Most 250 Characters.',
  notesTooLong: 'Notes Must Be At Most 250 Characters.',
} as const)

/** The legacy profile e-mail rule: one address. */
const PROFILE_EMAIL_PATTERN = /^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$/

/** The profile form. */
export const myProfileSchema = z.object({
  firstName: z.string().trim().min(1, PROFILE_MESSAGES.firstNameRequired).max(PROFILE_FIELD_LIMITS.firstName, PROFILE_MESSAGES.firstNameTooLong),
  lastName: z.string().trim().max(PROFILE_FIELD_LIMITS.lastName, PROFILE_MESSAGES.lastNameTooLong),
  address: z.string().trim().max(PROFILE_FIELD_LIMITS.address, PROFILE_MESSAGES.addressTooLong),
  countryCode: z.string().trim().max(PROFILE_FIELD_LIMITS.countryCode, PROFILE_MESSAGES.countryCodeTooLong),
  contactNo: z.string().trim().min(1, PROFILE_MESSAGES.contactNoRequired).max(PROFILE_FIELD_LIMITS.contactNo, PROFILE_MESSAGES.contactNoTooLong),
  emailId: z
    .string()
    .trim()
    .min(1, PROFILE_MESSAGES.emailRequired)
    .max(PROFILE_FIELD_LIMITS.emailId, PROFILE_MESSAGES.emailTooLong)
    .regex(PROFILE_EMAIL_PATTERN, PROFILE_MESSAGES.emailInvalid),
  notes: z.string().trim().max(PROFILE_FIELD_LIMITS.notes, PROFILE_MESSAGES.notesTooLong),
})
