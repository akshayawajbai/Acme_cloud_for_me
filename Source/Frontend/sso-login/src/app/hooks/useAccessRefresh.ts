import { useEffect } from 'react'
import { useQuery } from '@tanstack/react-query'
import { authService } from '@app/services/authService'
import { useSession } from '@app/stores/sessionStore'

/** How often the signed-in portal reads its menu and rights again, in milliseconds (and on every return to the tab). */
const ACCESS_REFRESH_MS = 120_000

/**
 * Keeps the session's menu and rights current (`Authentication/GetMyAccess`): read on load, every two minutes and when the tab gets the focus
 * again, so a change made on the User Rights page reaches a signed-in user without a new sign-in (ADR-016). A user who is gone or inactive gets
 * a 401, which signs them out (`httpClient`).
 */
export function useAccessRefresh(): void {
  const token = useSession((state) => state.token)
  const updateAccess = useSession((state) => state.updateAccess)
  const access = useQuery({
    queryKey: ['session', 'access', token],
    queryFn: authService.getMyAccess,
    enabled: Boolean(token),
    refetchInterval: ACCESS_REFRESH_MS,
    refetchOnWindowFocus: true,
    staleTime: 0,
    retry: false,
    select: (result) => result.data,
  })
  useEffect(() => {
    if (access.data) updateAccess(access.data)
  }, [access.data, updateAccess])
}
