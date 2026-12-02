import { unwrapEnvelope, type ApiResponse, type ApiResult } from '@app/api/unwrapEnvelope'
import { apiPath } from '@app/config/apiRoutes'
import { httpClient } from '@app/config/httpClient'
import type { MenuRightsTree, RightsRole, RightsSaveInput, RoleRights } from '../types/UserRights.types'

const route = (action: string) => apiPath('auth', 'UserRights', action)

/** The calls of the User Rights page (Auth API, `UserRights`, menu `User.UserRights`). Every method returns an `ApiResult` (rule F-11). */
export const userRightsService = {
  /** The roles whose rights can be set. */
  getRoles: async (): Promise<ApiResult<RightsRole[]>> => unwrapEnvelope(await httpClient.get<ApiResponse<RightsRole[]>>(route('GetRightsRoles'))),

  /** The menus of the portal (modules and pages) and the activities of the pages. */
  getMenuRights: async (): Promise<ApiResult<MenuRightsTree>> => unwrapEnvelope(await httpClient.get<ApiResponse<MenuRightsTree>>(route('GetMenuRights'))),

  /** The access levels a role holds to the modules and pages, and the activities it is allowed. */
  getRightsByRole: async (roleId: number): Promise<ApiResult<RoleRights>> =>
    unwrapEnvelope(await httpClient.get<ApiResponse<RoleRights>>(route('GetRightsByRole'), { params: { roleId } })),

  /** Saves the role's level to every module and page and its allowed activities (the activities left out are removed). */
  saveRightsByRole: async (input: RightsSaveInput): Promise<ApiResult<null>> => unwrapEnvelope(await httpClient.put<ApiResponse<null>>(route('SaveRightsByRole'), input)),
}
