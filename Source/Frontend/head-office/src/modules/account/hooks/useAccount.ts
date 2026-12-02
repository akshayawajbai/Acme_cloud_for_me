import { useMutation } from '@tanstack/react-query'
import type { ApiResult } from '@app/api/unwrapEnvelope'
import { accountService } from '../services/accountService'
import type { ChangePasswordInput } from '../types/Account.types'

/** Changes the password of the signed-in user; the page shows the message of the API. */
export const useChangePassword = () =>
  useMutation({ mutationFn: (input: ChangePasswordInput): Promise<ApiResult<null>> => accountService.changePassword(input) })
