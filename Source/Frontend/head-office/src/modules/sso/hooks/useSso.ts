import { useMutation } from '@tanstack/react-query'
import type { ApiResult } from '@app/api/unwrapEnvelope'
import type { LoginResult } from '@app/services/authService'
import { ssoService } from '../services/ssoService'
import type { SsoExchangeInput } from '../types/Sso.types'

/** Exchanges the one-time code of the hand-off for the portal's session; the page stores it and opens the page asked for. */
export const useExchangeSsoCode = () =>
  useMutation({ mutationFn: (input: SsoExchangeInput): Promise<ApiResult<LoginResult>> => ssoService.exchange(input) })
