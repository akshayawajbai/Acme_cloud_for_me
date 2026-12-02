import { unwrapEnvelope, type ApiResponse, type ApiResult } from '@app/api/unwrapEnvelope'
import { apiPath } from '@app/config/apiRoutes'
import { httpClient } from '@app/config/httpClient'
import { toLoginResult, type LoginResult } from '@app/services/authService'
import type { SignInAnswer } from '@app/types/session'
import type { ForgotPasswordInput, ResetPasswordInput, SendResetCodeInput, SessionExchangeInput, SignInCodeAnswer, SignInInput, VerifyResetCodeInput } from '../types/Authentication.types'

const route = (action: string) => apiPath('auth', 'Authentication', action)

/** Posts an anonymous call that answers no data. */
const postAnonymous = async (action: string, input: object): Promise<ApiResult<null>> =>
  unwrapEnvelope(await httpClient.post<ApiResponse<null>>(route(action), input, { skipAuthRedirect: true }))

/**
 * The sign-in calls of the Admin portal (Auth API, `Authentication`). All of them are anonymous, so a 401 must never sign anybody out:
 * `skipAuthRedirect`. Every method returns an `ApiResult` (rule F-11).
 */
export const authenticationService = {
  /** Checks the head office code, user name and password; the API answers with the user's portal and a one-time code. */
  signIn: async (input: SignInInput): Promise<ApiResult<SignInCodeAnswer>> =>
    unwrapEnvelope(await httpClient.post<ApiResponse<SignInCodeAnswer>>(route('SignIn'), input, { skipAuthRedirect: true })),

  /** Exchanges the one-time code for this portal's session (token, user, roles, rights); never retried (the code works once). */
  exchange: async (input: SessionExchangeInput): Promise<ApiResult<LoginResult>> => {
    const result = unwrapEnvelope(await httpClient.post<ApiResponse<SignInAnswer>>(route('ExchangeSsoCode'), input, { skipAuthRedirect: true, skipRetry: true }))
    return { ...result, data: toLoginResult(result.data) }
  },

  /** Forgot Password step 1: checks the user name. */
  forgotPassword: (input: ForgotPasswordInput): Promise<ApiResult<null>> => postAnonymous('ForgotPassword', input),

  /** Forgot Password step 2: sends a new 4-digit confirmation code by SMS or Email (a new code replaces an earlier one). */
  sendResetCode: (input: SendResetCodeInput): Promise<ApiResult<null>> => postAnonymous('SendResetCode', input),

  /** Forgot Password step 3: checks the confirmation code. */
  verifyResetCode: (input: VerifyResetCodeInput): Promise<ApiResult<null>> => postAnonymous('VerifyResetCode', input),

  /** Forgot Password step 4: sets the new password; the API checks the code again. */
  resetPassword: (input: ResetPasswordInput): Promise<ApiResult<null>> => postAnonymous('ResetPassword', input),
}
