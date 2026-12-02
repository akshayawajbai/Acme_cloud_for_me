import { unwrapEnvelope, type ApiResponse, type ApiResult } from '@app/api/unwrapEnvelope'
import { apiPath } from '@app/config/apiRoutes'
import { httpClient } from '@app/config/httpClient'
import type { RoleOption, UserDetail, UserRow, UserSaveInput, UserStatusInput, UserUpdateInput } from '../types/User.types'

const route = (action: string) => apiPath('auth', 'User', action)

/** The calls of the user pages (Auth API, `User`, right `User/UserView`). Every method returns an `ApiResult` (rule F-11). */
export const userService = {
  /** The users the signed-in user created (the whole list: the API does not page it). */
  getUsers: async (): Promise<ApiResult<UserRow[]>> => unwrapEnvelope(await httpClient.get<ApiResponse<UserRow[]>>(route('GetUsers'))),

  /** One user, without the password. */
  getUserById: async (userId: number): Promise<ApiResult<UserDetail>> =>
    unwrapEnvelope(await httpClient.get<ApiResponse<UserDetail>>(route('GetUserById'), { params: { userId } })),

  /** Whether the user name is free: 200 when it is, 409 (an error) when it is taken. */
  checkUserName: async (userName: string): Promise<ApiResult<null>> =>
    unwrapEnvelope(await httpClient.get<ApiResponse<null>>(route('CheckUserName'), { params: { userName } })),

  /** The roles a user can be given. */
  getRoleOptions: async (): Promise<ApiResult<RoleOption[]>> => unwrapEnvelope(await httpClient.get<ApiResponse<RoleOption[]>>(route('GetRoleOptions'))),

  /** Adds a user (it must change the password at the first sign-in). */
  saveUser: async (input: UserSaveInput): Promise<ApiResult<null>> => unwrapEnvelope(await httpClient.post<ApiResponse<null>>(route('SaveUser'), input)),

  /** Changes a user (not the user name and not the password). */
  updateUser: async (input: UserUpdateInput): Promise<ApiResult<null>> => unwrapEnvelope(await httpClient.put<ApiResponse<null>>(route('UpdateUser'), input)),

  /** Activates or deactivates a user. */
  updateUserStatus: async (input: UserStatusInput): Promise<ApiResult<null>> => unwrapEnvelope(await httpClient.put<ApiResponse<null>>(route('UpdateUserStatus'), input)),

  /** Sets a random password that must be changed at the next sign-in and mails it to the user. */
  resetUserPassword: async (userId: number): Promise<ApiResult<null>> => unwrapEnvelope(await httpClient.put<ApiResponse<null>>(route('ResetUserPassword'), { userId })),

  /** Deletes an inactive user (never the Admin user). */
  deleteUser: async (userId: number): Promise<ApiResult<null>> => unwrapEnvelope(await httpClient.delete<ApiResponse<null>>(route('DeleteUser'), { params: { userId } })),
}
