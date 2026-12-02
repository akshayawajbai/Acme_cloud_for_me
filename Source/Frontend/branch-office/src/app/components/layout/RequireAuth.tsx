import { useEffect } from 'react'
import { Navigate, Outlet, useLocation } from 'react-router-dom'
import { appConfig } from '@app/config/app.config'
import { SSO_PARAMS, ssoSignInUrl } from '@app/config/sso'
import { useSession } from '@app/stores/sessionStore'
import { PageSpinner } from '@app/components/ui'

export interface RequireAuthProps {
  /** The portal's Change Password page: while the session says the password must be changed, every other page opens this one instead. */
  passwordChangePath?: string
}

/** The app's own sign-in route with the page asked for (`?returnUrl=/path`; the home page needs none). The sign-in page checks the path again. */
const signInLocation = (signInPath: string, askedFor: string) => ({ pathname: signInPath, search: askedFor === '/' ? '' : `?${new URLSearchParams({ [SSO_PARAMS.returnUrl]: askedFor }).toString()}` })

/**
 * Guards the signed-in pages of a portal. A visitor without a session goes to the app's own sign-in page when it has one (`appConfig.signInPath`),
 * else to the SSO Login app; either way with the address they asked for, so the sign-in brings them back to it. A user who must change the password
 * (`mustChangePassword`) can open only `passwordChangePath` until the change succeeds.
 */
export function RequireAuth({ passwordChangePath }: RequireAuthProps) {
  const token = useSession((s) => s.token)
  const mustChangePassword = useSession((s) => s.mustChangePassword)
  const { pathname, search, hash } = useLocation()
  const { signInPath } = appConfig

  useEffect(() => {
    if (!token && !signInPath) globalThis.location.replace(ssoSignInUrl(`${globalThis.location.origin}${pathname}${search}${hash}`))
  }, [token, signInPath, pathname, search, hash])

  if (!token) return signInPath ? <Navigate to={signInLocation(signInPath, `${pathname}${search}${hash}`)} replace /> : <PageSpinner />
  if (mustChangePassword && passwordChangePath && pathname !== passwordChangePath) return <Navigate to={passwordChangePath} replace />
  return <Outlet />
}
