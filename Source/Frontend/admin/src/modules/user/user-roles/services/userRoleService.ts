import { unwrapEnvelope, type ApiResponse, type ApiResult } from '@app/api/unwrapEnvelope'
import { apiPath } from '@app/config/apiRoutes'
import { httpClient } from '@app/config/httpClient'
import type { UserRoleRow, UserRoleSaveInput, UserRoleUpdateInput } from '../types/UserRole.types'

const route = (action: string) => apiPath('auth', 'Role', action)

/** The calls of the User Role page (Auth API, `Role`, right `User/UserRoleView`). Every method returns an `ApiResult` (rule F-11). */
export const userRoleService = {
  /** The portal roles, ordered by name (a short list: the API does not page it). */
  getRoles: async (): Promise<ApiResult<UserRoleRow[]>> => unwrapEnvelope(await httpClient.get<ApiResponse<UserRoleRow[]>>(route('GetRoles'))),

  /** Adds a role. */
  saveRole: async (input: UserRoleSaveInput): Promise<ApiResult<null>> => unwrapEnvelope(await httpClient.post<ApiResponse<null>>(route('SaveRole'), input)),

  /** Renames a role (a locked role is refused). */
  updateRole: async (input: UserRoleUpdateInput): Promise<ApiResult<null>> => unwrapEnvelope(await httpClient.put<ApiResponse<null>>(route('UpdateRole'), input)),

  /** Deletes a role (refused while users or rights use it). */
  deleteRole: async (roleId: number): Promise<ApiResult<null>> => unwrapEnvelope(await httpClient.delete<ApiResponse<null>>(route('DeleteRole'), { params: { roleId } })),
}
