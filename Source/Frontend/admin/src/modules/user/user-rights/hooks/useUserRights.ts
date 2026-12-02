import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { userRightsService } from '../services/userRightsService'
import type { RightsSaveInput } from '../types/UserRights.types'

/** The query keys of the module. */
export const userRightsKeys = {
  all: ['userRights'] as const,
  roles: () => [...userRightsKeys.all, 'roles'] as const,
  menuRights: () => [...userRightsKeys.all, 'menuRights'] as const,
  byRole: (roleId: number) => [...userRightsKeys.all, 'byRole', roleId] as const,
}

/** The roles whose rights can be set. */
export const useRightsRoles = () => useQuery({ queryKey: userRightsKeys.roles(), queryFn: userRightsService.getRoles, select: (result) => result.data })

/** The menus of the portal (modules and pages) and the activities of the pages. */
export const useMenuRights = () => useQuery({ queryKey: userRightsKeys.menuRights(), queryFn: userRightsService.getMenuRights, select: (result) => result.data })

/** The access levels and activities a role holds; not fetched until a role is picked. */
export const useRightsByRole = (roleId: number | undefined) =>
  useQuery({ queryKey: userRightsKeys.byRole(roleId ?? 0), queryFn: () => userRightsService.getRightsByRole(roleId ?? 0), enabled: roleId !== undefined, select: (result) => result.data })

/** Saves the rights of a role and reloads them. */
export const useSaveRightsByRole = () => {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: (input: RightsSaveInput) => userRightsService.saveRightsByRole(input),
    onSuccess: (_result, input) => queryClient.invalidateQueries({ queryKey: userRightsKeys.byRole(input.roleId) }),
  })
}
