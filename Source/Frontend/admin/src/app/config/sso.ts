import { env } from './env'

/**
 * Single sign-on between the apps. The SSO Login app is the only sign-in page: it signs the user in with the Auth API, which answers with the
 * portal the user belongs to and a one-time code; the browser is then sent to `{portal origin}/sso?code=...&returnUrl=/path`, where the portal
 * exchanges the code for its session (`Authentication/ExchangeSsoCode`). A portal without a session sends the browser to the SSO Login app with
 * the address it was on (`returnUrl`). The same file in every app (rule F-15).
 */

/** The portals a user can belong to, as the Auth API names them. */
export const PORTAL_CODES = ['Admin', 'HeadOffice', 'BranchOffice'] as const
export type PortalCode = (typeof PORTAL_CODES)[number]

/** The query parameters of the hand-off. */
export const SSO_PARAMS = Object.freeze({ returnUrl: 'returnUrl', code: 'code' } as const)

/** The route of a portal that receives the one-time code. */
export const SSO_CALLBACK_PATH = '/sso'

/** The sign-in route of the SSO Login app. */
export const SSO_SIGN_IN_PATH = '/login'

const PORTAL_ORIGINS: Readonly<Record<PortalCode, string>> = Object.freeze({
  Admin: env.adminUrl,
  HeadOffice: env.headOfficeUrl,
  BranchOffice: env.branchOfficeUrl,
})

/** True when `value` is one of the portal names. */
export const isPortalCode = (value: unknown): value is PortalCode => typeof value === 'string' && (PORTAL_CODES as readonly string[]).includes(value)

/** The origin of a portal (`http://localhost:5202`). */
export const portalOrigin = (portal: PortalCode): string => PORTAL_ORIGINS[portal]

/** A path of this site that is safe to go to (one leading slash, never `//host` or `/\host`), else the home page. */
export const safeReturnPath = (value: string | null | undefined): string =>
  value?.startsWith('/') && !value.startsWith('//') && !value.startsWith('/\\') ? value : '/'

/** The sign-in page of the SSO Login app, with the address to come back to when there is one. */
export const ssoSignInUrl = (returnUrl?: string): string => {
  const url = new URL(SSO_SIGN_IN_PATH, env.ssoLoginUrl)
  if (returnUrl) url.searchParams.set(SSO_PARAMS.returnUrl, returnUrl)
  return url.toString()
}

/** The path (with query and hash) of `returnUrl` when it is an address of the portal's own origin; the home page otherwise (no open redirect). */
export const returnPathForPortal = (portal: PortalCode, returnUrl: string | null | undefined): string => {
  if (!returnUrl) return '/'
  try {
    const url = new URL(returnUrl)
    return url.origin === new URL(portalOrigin(portal)).origin ? safeReturnPath(`${url.pathname}${url.search}${url.hash}`) : '/'
  } catch {
    return '/'
  }
}

/** The hand-off address on a portal: `{origin}/sso?code={code}&returnUrl={path}`. */
export const portalCallbackUrl = (portal: PortalCode, code: string, returnPath: string): string => {
  const url = new URL(SSO_CALLBACK_PATH, portalOrigin(portal))
  url.searchParams.set(SSO_PARAMS.code, code)
  url.searchParams.set(SSO_PARAMS.returnUrl, safeReturnPath(returnPath))
  return url.toString()
}
