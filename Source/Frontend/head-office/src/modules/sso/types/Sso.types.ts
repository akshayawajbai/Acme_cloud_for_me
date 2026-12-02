import type { PortalCode } from '@app/config/sso'

/** The body of `Authentication/ExchangeSsoCode`: the one-time code of the hand-off and the portal that redeems it (the API refuses a code issued for another portal). */
export interface SsoExchangeInput {
  code: string
  portal: PortalCode
}

/** What the hand-off address carries (`/sso?code=...&returnUrl=/path`), read once from the address bar. */
export interface SsoCallback {
  code: string
  /** A path of this portal (checked), the home page when none was sent. */
  returnPath: string
}
