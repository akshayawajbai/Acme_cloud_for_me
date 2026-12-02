import { unwrapEnvelope, type ApiResponse, type ApiResult } from '@app/api/unwrapEnvelope'
import { apiPath } from '@app/config/apiRoutes'
import { httpClient } from '@app/config/httpClient'
import { toLoginResult, type LoginResult } from '@app/services/authService'
import type { SignInAnswer } from '@app/types/session'
import type { SsoExchangeInput } from '../types/Sso.types'

/**
 * The SSO hand-off of the portal (Auth API, `Authentication/ExchangeSsoCode`): the one-time code is exchanged for the portal's session (token, user,
 * roles, menu). Anonymous, so a 401 must never sign anybody out: `skipAuthRedirect`; never retried (the code works once). Returns an `ApiResult` (rule F-11).
 */
export const ssoService = {
  exchange: async (input: SsoExchangeInput): Promise<ApiResult<LoginResult>> => {
    const result = unwrapEnvelope(
      await httpClient.post<ApiResponse<SignInAnswer>>(apiPath('auth', 'Authentication', 'ExchangeSsoCode'), input, { skipAuthRedirect: true, skipRetry: true }),
    )
    return { ...result, data: toLoginResult(result.data) }
  },
}
