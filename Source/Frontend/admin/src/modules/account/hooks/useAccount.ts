import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import type { ApiResult } from '@app/api/unwrapEnvelope'
import { accountService } from '../services/accountService'
import type { ChangePasswordInput, MyProfileInput } from '../types/Account.types'

/** The query keys of the module. */
export const accountKeys = {
  all: ['account'] as const,
  myProfile: () => [...accountKeys.all, 'myProfile'] as const,
}

/** Changes the password of the signed-in user; the page shows the message of the API. */
export const useChangePassword = () =>
  useMutation({ mutationFn: (input: ChangePasswordInput): Promise<ApiResult<null>> => accountService.changePassword(input) })

/** The signed-in user's own profile. */
export const useMyProfile = () => useQuery({ queryKey: accountKeys.myProfile(), queryFn: accountService.getMyProfile, select: (result) => result.data })

/** Changes the signed-in user's own profile and reloads it. */
export const useUpdateMyProfile = () => {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: (input: MyProfileInput): Promise<ApiResult<null>> => accountService.updateMyProfile(input),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: accountKeys.myProfile() }),
  })
}
