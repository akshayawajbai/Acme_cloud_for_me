import type { PortalCode } from '@app/config/sso'

/** The values of the sign-in form: the legacy fields of the portal sign-in (head office code, user name, password). */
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

/** The answer of `Authentication/SignIn` as the Auth API sends it: the portal the user belongs to and a short-lived, one-time code for it. */
export interface SignInAnswer {
  portal: string
  code: string
  expiresAt: string
}

/** A checked sign-in answer: the portal is one the apps know. */
export interface SignInResult {
  portal: PortalCode
  code: string
}
