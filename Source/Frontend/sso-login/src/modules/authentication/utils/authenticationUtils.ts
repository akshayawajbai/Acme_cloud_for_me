import { portalCallbackUrl, returnPathForPortal, SSO_PARAMS } from '@app/config/sso'
import type { SignInFormValues, SignInInput, SignInResult } from '../types/Authentication.types'

/** The route of the module. */
export const AUTHENTICATION_PATHS = Object.freeze({
  login: '/login',
} as const)

/** The address a portal sent the visitor from (`?returnUrl=`), or `''`; it is used only when it belongs to the portal of the signed-in user. */
export const returnUrlFromSearch = (search: string): string => new URLSearchParams(search).get(SSO_PARAMS.returnUrl)?.trim() ?? ''

/** Where the browser goes after a sign-in: the hand-off route of the user's portal with the one-time code and the page to open there. */
export const toPortalHandOff = (result: SignInResult, returnUrl: string): string =>
  portalCallbackUrl(result.portal, result.code, returnPathForPortal(result.portal, returnUrl))

/** The body of a sign-in: the code and the user name (trimmed by the validator) and the password exactly as typed. */
export const toSignInInput = (values: SignInFormValues): SignInInput => ({ headOfficeCode: values.headOfficeCode, userName: values.userName, password: values.password })

/** A new sign-in form. */
export const emptySignIn = (): SignInFormValues => ({ headOfficeCode: '', userName: '', password: '' })
