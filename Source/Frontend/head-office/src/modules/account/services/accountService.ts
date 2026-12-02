import { unwrapEnvelope, type ApiResponse, type ApiResult } from '@app/api/unwrapEnvelope'
import { apiPath } from '@app/config/apiRoutes'
import { httpClient } from '@app/config/httpClient'
import type { ChangePasswordInput } from '../types/Account.types'

/** The account call of the signed-in user (Auth API, `Authentication`). Every method returns an `ApiResult` (rule F-11). */
export const accountService = {
  /** Changes the password of the signed-in user in the head office's own database; a wrong current password is refused with the text of the API. */
  changePassword: async (input: ChangePasswordInput): Promise<ApiResult<null>> =>
    unwrapEnvelope(await httpClient.post<ApiResponse<null>>(apiPath('auth', 'Authentication', 'ChangePassword'), input)),
}
