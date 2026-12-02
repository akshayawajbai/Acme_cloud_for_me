import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import type { ApiResult } from '@app/api/unwrapEnvelope'
import { userRoleService } from '../services/userRoleService'
import type { UserRoleSaveInput, UserRoleUpdateInput } from '../types/UserRole.types'

/** The query keys of the module. */
export const userRoleKeys = {
  all: ['userRoles'] as const,
  list: () => [...userRoleKeys.all, 'list'] as const,
}

/** The role list. */
export const useUserRoles = () => useQuery({ queryKey: userRoleKeys.list(), queryFn: userRoleService.getRoles, select: (result) => result.data })

/** Calls a role action and then reloads the roles. */
const useUserRoleMutation = <TInput>(action: (input: TInput) => Promise<ApiResult<null>>) => {
  const queryClient = useQueryClient()
  return useMutation({ mutationFn: action, onSuccess: () => queryClient.invalidateQueries({ queryKey: userRoleKeys.all }) })
}

/** Adds a role. */
export const useSaveUserRole = () => useUserRoleMutation((input: UserRoleSaveInput) => userRoleService.saveRole(input))

/** Renames a role. */
export const useUpdateUserRole = () => useUserRoleMutation((input: UserRoleUpdateInput) => userRoleService.updateRole(input))

/** Deletes a role. */
export const useDeleteUserRole = () => useUserRoleMutation((roleId: number) => userRoleService.deleteRole(roleId))
