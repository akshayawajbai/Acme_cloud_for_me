import { unwrapEnvelope, type ApiResponse, type ApiResult } from '@app/api/unwrapEnvelope'
import { apiPath } from '@app/config/apiRoutes'
import { httpClient } from '@app/config/httpClient'
import { isPortalCode } from '@app/config/sso'
import type { SignInAnswer, SignInInput, SignInResult } from '../types/Authentication.types'

/**
 * The call of the SSO Login app (Auth API, `Authentication/SignIn`, through the gateway). It is anonymous, so a 401 must never sign anybody out:
 * `skipAuthRedirect`. It returns an `ApiResult` (rule F-11).
 */
export const authenticationService = {
  /** Signs in; the API answers with the portal of the user and a one-time code that the portal exchanges for its session. */
  signIn: async (input: SignInInput): Promise<ApiResult<SignInResult>> => {
    const result = unwrapEnvelope(await httpClient.post<ApiResponse<SignInAnswer>>(apiPath('auth', 'Authentication', 'SignIn'), input, { skipAuthRedirect: true }))
    const { portal, code } = result.data
    // A developer note, not a user message: the Auth API named a portal the apps do not have.
    if (!isPortalCode(portal)) throw new Error(`The Auth API answered with an unknown portal: ${portal}.`)
    return { ...result, data: { portal, code } }
  },
}
