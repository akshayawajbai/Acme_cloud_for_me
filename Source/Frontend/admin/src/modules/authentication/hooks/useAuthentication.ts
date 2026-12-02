import { useMutation } from '@tanstack/react-query'
import type { ApiResult } from '@app/api/unwrapEnvelope'
import type { PortalCode } from '@app/config/sso'
import type { LoginResult } from '@app/services/authService'
import { authenticationService } from '../services/authenticationService'
import type { ForgotPasswordInput, ResetPasswordInput, SendResetCodeInput, SignInInput, VerifyResetCodeInput } from '../types/Authentication.types'

/**
 * Signs in to `portal`: `SignIn` answers a one-time code, which is exchanged for this portal's session at once (`ExchangeSsoCode`; the API refuses a
 * code issued for another portal with its own message). The page stores the session.
 */
export const useSignIn = (portal: PortalCode) =>
  useMutation({
    mutationFn: async (input: SignInInput): Promise<ApiResult<LoginResult>> => {
      const signIn = await authenticationService.signIn(input)
      return authenticationService.exchange({ code: signIn.data.code, portal })
    },
  })

/** Forgot Password step 1: checks the user name. */
export const useForgotPassword = () =>
  useMutation({ mutationFn: (input: ForgotPasswordInput): Promise<ApiResult<null>> => authenticationService.forgotPassword(input) })

/** Forgot Password step 2: sends the confirmation code (again). */
export const useSendResetCode = () =>
  useMutation({ mutationFn: (input: SendResetCodeInput): Promise<ApiResult<null>> => authenticationService.sendResetCode(input) })

/** Forgot Password step 3: checks the confirmation code. */
export const useVerifyResetCode = () =>
  useMutation({ mutationFn: (input: VerifyResetCodeInput): Promise<ApiResult<null>> => authenticationService.verifyResetCode(input) })

/** Forgot Password step 4: sets the new password. */
export const useResetPassword = () =>
  useMutation({ mutationFn: (input: ResetPasswordInput): Promise<ApiResult<null>> => authenticationService.resetPassword(input) })
