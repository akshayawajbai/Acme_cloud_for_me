import type { PortalCode } from '@app/config/sso'

/** The values of the sign-in form. */
export interface SignInFormValues {
  headOfficeCode: string
  userName: string
  password: string
}

/** The body of `Authentication/SignIn`. */
export interface SignInInput {
  headOfficeCode: string
  userName: string
  password: string
}

/** The answer of `Authentication/SignIn`: the portal the user belongs to and a short-lived, one-time code that is exchanged for the session at once. */
export interface SignInCodeAnswer {
  portal: string
  code: string
  expiresAt: string
}

/** The body of `Authentication/ExchangeSsoCode`: the one-time code of the sign-in and this portal (the API refuses a code issued for another portal). */
export interface SessionExchangeInput {
  code: string
  portal: PortalCode
}

/** How the confirmation code of a forgotten password is sent, as the Auth API names it. */
export type ResetChannel = 'Sms' | 'Email'

/** The body of `Authentication/ForgotPassword` (step 1): the user name of the account. */
export interface ForgotPasswordInput {
  userName: string
}

/** The body of `Authentication/SendResetCode` (step 2): the user name and how to receive the code. */
export interface SendResetCodeInput {
  userName: string
  channel: ResetChannel
}

/** The body of `Authentication/VerifyResetCode` (step 3): the user name and the 4-digit code received. */
export interface VerifyResetCodeInput {
  userName: string
  code: string
}

/** The body of `Authentication/ResetPassword` (step 4): the user name, the verified code and the new password typed twice. */
export interface ResetPasswordInput {
  userName: string
  code: string
  newPassword: string
  confirmPassword: string
}

/** The values of step 1 of Forgot Password. */
export interface UserNameFormValues {
  userName: string
}

/** The values of step 2 of Forgot Password as the form holds them (`''` until a choice is made). */
export interface ResetChannelFormValues {
  channel: string
}

/** The values of step 2 once checked: a channel the API knows. */
export interface ResetChannelValues {
  channel: ResetChannel
}

/** The values of step 3 of Forgot Password. */
export interface ConfirmationCodeFormValues {
  code: string
}

/** The values of step 4 of Forgot Password. */
export interface NewPasswordFormValues {
  newPassword: string
  confirmPassword: string
}

/** The steps of Forgot Password, in the legacy order; each opens only after the one before it succeeded. */
export type ForgotPasswordStep = 'userName' | 'channel' | 'code' | 'newPassword' | 'done'
