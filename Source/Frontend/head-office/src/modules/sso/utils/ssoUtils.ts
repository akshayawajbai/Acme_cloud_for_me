import { safeReturnPath, SSO_PARAMS, type PortalCode } from '@app/config/sso'
import type { SsoCallback, SsoExchangeInput } from '../types/Sso.types'

/** The code and the return path of the hand-off address (`location.search`). The code is kept in memory only: never logged, never stored. */
export const readSsoCallback = (search: string): SsoCallback => {
  const params = new URLSearchParams(search)
  return { code: params.get(SSO_PARAMS.code)?.trim() ?? '', returnPath: safeReturnPath(params.get(SSO_PARAMS.returnUrl)) }
}

/** The body of the exchange: the code and the portal this app is. */
export const toExchangeInput = (callback: SsoCallback, portal: PortalCode): SsoExchangeInput => ({ code: callback.code, portal })
