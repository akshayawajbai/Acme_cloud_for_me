import { unwrapEnvelope, type ApiResponse, type ApiResult } from '@app/api/unwrapEnvelope'
import { appConfig } from '@app/config/app.config'
import { apiPath } from '@app/config/apiRoutes'
import { httpClient } from '@app/config/httpClient'
import type { MenuEntry, SessionAccess, SessionRight, SessionRole, SessionUser, SignInAnswer } from '@app/types/session'

/** The session the app keeps (what `useSession().login` stores). */
export interface LoginResult {
  token: string
  user: SessionUser
  roles: SessionRole[]
  menu: MenuEntry[]
  mustChangePassword: boolean
  allRights: boolean
  rights: SessionRight[]
}

/** The session the app keeps, from the answer of the Auth API (`SignInAnswer`). */
export const toLoginResult = (answer: SignInAnswer): LoginResult => ({
  token: answer.token,
  user: {
    id: String(answer.user.userId),
    name: `${answer.user.firstName} ${answer.user.lastName}`.trim(),
    email: answer.user.email,
    role: answer.user.roleName,
    roleId: answer.user.roleId,
    organizationId: answer.user.organizationId,
    organizationName: answer.user.organizationName,
    organizationCode: answer.user.organizationCode,
  },
  roles: answer.roles,
  menu: answer.menu,
  mustChangePassword: answer.mustChangePassword,
  allRights: answer.allRights,
  rights: answer.rights,
})

/**
 * The calls of the signed-in session that the shared layout makes. The API named by `appConfig.authApi` (the Auth API) issues the token; the
 * sign-in itself happens in the SSO Login app and the hand-off in the `sso` module of a portal.
 */
export const authService = {
  switchRole: async (roleId: number): Promise<ApiResult<LoginResult>> => {
    const result = unwrapEnvelope(await httpClient.post<ApiResponse<SignInAnswer>>(apiPath(appConfig.authApi, 'Authentication', 'SwitchRole'), { roleId }))
    return { ...result, data: toLoginResult(result.data) }
  },

  /** The signed-in user's current menu and rights, read again from the database (`useAccessRefresh`). */
  getMyAccess: async (): Promise<ApiResult<SessionAccess>> =>
    unwrapEnvelope(await httpClient.get<ApiResponse<SessionAccess>>(apiPath(appConfig.authApi, 'Authentication', 'GetMyAccess'))),
}
