import { unwrapEnvelope, type ApiResponse, type ApiResult } from '@app/api/unwrapEnvelope'
import { apiPath } from '@app/config/apiRoutes'
import { httpClient } from '@app/config/httpClient'
import type { ChangePasswordInput, MyProfile, MyProfileInput } from '../types/Account.types'

/** The account calls of the signed-in user (Auth API, `Authentication` and `Profile`). Every method returns an `ApiResult` (rule F-11). */
export const accountService = {
  /** Changes the password of the signed-in user; a wrong current password is refused with the text of the API. */
  changePassword: async (input: ChangePasswordInput): Promise<ApiResult<null>> =>
    unwrapEnvelope(await httpClient.post<ApiResponse<null>>(apiPath('auth', 'Authentication', 'ChangePassword'), input)),

  /** The signed-in user's own profile. */
  getMyProfile: async (): Promise<ApiResult<MyProfile>> => unwrapEnvelope(await httpClient.get<ApiResponse<MyProfile>>(apiPath('auth', 'Profile', 'GetMyProfile'))),

  /** Changes the signed-in user's own profile. */
  updateMyProfile: async (input: MyProfileInput): Promise<ApiResult<null>> =>
    unwrapEnvelope(await httpClient.put<ApiResponse<null>>(apiPath('auth', 'Profile', 'UpdateMyProfile'), input)),
}
