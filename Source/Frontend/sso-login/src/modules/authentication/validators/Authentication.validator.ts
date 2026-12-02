import { z } from 'zod'

/** The limits of the Auth API (`AuthenticationLimits`: head office code 6, user name 50, password 100); its `SignInDTOValidator` is authoritative. */
export const AUTHENTICATION_FIELD_LIMITS = Object.freeze({ headOfficeCode: 6, userName: 50, password: 100 } as const)

/** The texts of the form: the same texts as the Auth API validator. */
export const AUTHENTICATION_MESSAGES = Object.freeze({
  headOfficeCodeRequired: 'Head Office Code Is Required.',
  headOfficeCodeTooLong: 'Head Office Code Is Too Long.',
  userNameRequired: 'User Name Is Required.',
  userNameTooLong: 'User Name Is Too Long.',
  passwordRequired: 'Password Is Required.',
  passwordTooLong: 'Password Is Too Long.',
} as const)

/** The sign-in form: the password rule applies when a password is set, not at sign-in. */
export const signInSchema = z.object({
  headOfficeCode: z.string().trim().min(1, AUTHENTICATION_MESSAGES.headOfficeCodeRequired).max(AUTHENTICATION_FIELD_LIMITS.headOfficeCode, AUTHENTICATION_MESSAGES.headOfficeCodeTooLong),
  userName: z.string().trim().min(1, AUTHENTICATION_MESSAGES.userNameRequired).max(AUTHENTICATION_FIELD_LIMITS.userName, AUTHENTICATION_MESSAGES.userNameTooLong),
  password: z.string().min(1, AUTHENTICATION_MESSAGES.passwordRequired).max(AUTHENTICATION_FIELD_LIMITS.password, AUTHENTICATION_MESSAGES.passwordTooLong),
})
