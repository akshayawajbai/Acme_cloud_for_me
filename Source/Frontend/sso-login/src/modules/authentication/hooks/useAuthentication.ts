import { useMutation } from '@tanstack/react-query'
import type { ApiResult } from '@app/api/unwrapEnvelope'
import { authenticationService } from '../services/authenticationService'
import type { SignInInput, SignInResult } from '../types/Authentication.types'

/** Signs in; the page then sends the browser to the user's portal with the one-time code. */
export const useSignIn = () =>
  useMutation({ mutationFn: (input: SignInInput): Promise<ApiResult<SignInResult>> => authenticationService.signIn(input) })
