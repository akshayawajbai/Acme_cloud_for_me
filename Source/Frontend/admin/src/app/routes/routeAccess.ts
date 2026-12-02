import type { SessionRight } from '@app/types/session'

/** What a route needs: a right of the session (`moduleCode` = the menu code, `activityCode` = View or an activity such as Add, Edit). */
export interface RouteAccessHandle {
  access: SessionRight
}

/**
 * The `handle` of a route the session must hold a right for (ADR-016): `View` for a page, an activity for an add or edit page
 * (`{ path: '/add-user', handle: routeAccess('User.Users', 'Add'), lazy: ... }`). `AppLayout` shows Access Denied instead of a page whose right
 * the session does not hold; the API checks the right again on every call.
 */
export const routeAccess = (menuCode: string, rightCode = 'View'): RouteAccessHandle => ({ access: { moduleCode: menuCode, activityCode: rightCode } })

/** True when a route `handle` names a right (`routeAccess`). */
export const isRouteAccessHandle = (handle: unknown): handle is RouteAccessHandle =>
  typeof handle === 'object' && handle !== null && 'access' in handle && typeof (handle as { access?: unknown }).access === 'object' && (handle as { access?: unknown }).access !== null
