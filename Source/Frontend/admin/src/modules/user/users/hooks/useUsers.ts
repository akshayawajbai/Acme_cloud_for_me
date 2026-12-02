import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import type { ApiResult } from '@app/api/unwrapEnvelope'
import { userService } from '../services/userService'
import type { UserSaveInput, UserStatusInput, UserUpdateInput } from '../types/User.types'

/** The query keys of the module. */
export const userKeys = {
  all: ['users'] as const,
  list: () => [...userKeys.all, 'list'] as const,
  detail: (userId: number) => [...userKeys.all, 'detail', userId] as const,
  roleOptions: () => [...userKeys.all, 'roleOptions'] as const,
  userName: (userName: string) => [...userKeys.all, 'userName', userName] as const,
}

/** The user list. */
export const useUsers = () => useQuery({ queryKey: userKeys.list(), queryFn: userService.getUsers, select: (result) => result.data })

/** One user to edit; not fetched without an id. */
export const useUser = (userId: number | undefined) =>
  useQuery({ queryKey: userKeys.detail(userId ?? 0), queryFn: () => userService.getUserById(userId ?? 0), enabled: userId !== undefined, select: (result) => result.data })

/** The roles of the Role select. */
export const useRoleOptions = () => useQuery({ queryKey: userKeys.roleOptions(), queryFn: userService.getRoleOptions, select: (result) => result.data })

/** The availability of a user name (the answer keeps the API's message; a taken name is the error); not retried, not fetched while `enabled` is false. */
export const useUserNameCheck = (userName: string, enabled: boolean) =>
  useQuery({ queryKey: userKeys.userName(userName), queryFn: () => userService.checkUserName(userName), enabled, retry: false, staleTime: 0 })

/** Calls a user action and then reloads the users. */
const useUserMutation = <TInput>(action: (input: TInput) => Promise<ApiResult<null>>) => {
  const queryClient = useQueryClient()
  return useMutation({ mutationFn: action, onSuccess: () => queryClient.invalidateQueries({ queryKey: userKeys.all }) })
}

/** Adds a user. */
export const useSaveUser = () => useUserMutation((input: UserSaveInput) => userService.saveUser(input))

/** Changes a user. */
export const useUpdateUser = () => useUserMutation((input: UserUpdateInput) => userService.updateUser(input))

/** Activates or deactivates a user. */
export const useUpdateUserStatus = () => useUserMutation((input: UserStatusInput) => userService.updateUserStatus(input))

/** Resets the password of a user. */
export const useResetUserPassword = () => useUserMutation((userId: number) => userService.resetUserPassword(userId))

/** Deletes a user. */
export const useDeleteUser = () => useUserMutation((userId: number) => userService.deleteUser(userId))
