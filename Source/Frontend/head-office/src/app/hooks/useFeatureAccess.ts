import { useSession } from '@app/stores/sessionStore'
import type { MenuEntry, SessionRight } from '@app/types/session'

/** What the signed-in role may do on a page. */
export interface FeatureAccess {
  canRead: boolean
  canWrite: boolean
}

/** The rights part of a session: a role that bypasses every right (`allRights`), or the module activities it is allowed. */
export interface SessionRights {
  allRights: boolean
  rights: readonly SessionRight[]
}

/**
 * The access of a role to the page at `routePath`, from the menu the API sent with the session: Read/Write (1) can change, Read Only (2)
 * can only read, a page outside the menu cannot be used. An empty menu (prototype mode, or an API that sends no menu) gives full access.
 * This only hides controls: the API checks every right again on the server.
 */
export function featureAccess(menu: MenuEntry[], routePath: string): FeatureAccess {
  if (menu.length === 0) return { canRead: true, canWrite: true }
  const entry = menu.find((item) => item.routePath === routePath)
  return { canRead: entry !== undefined, canWrite: entry?.accessRight === 1 }
}

/** The access of the signed-in role to the page at `routePath` (see `featureAccess`). */
export function useFeatureAccess(routePath: string): FeatureAccess {
  const menu = useSession((state) => state.menu)
  return featureAccess(menu, routePath)
}

/**
 * True when the session holds the right (`moduleCode` / `activityCode`) or bypasses every right (legacy role 1, Admin). It only hides what the user
 * may not use: the API checks every right again on the server.
 */
export const hasRight = (session: SessionRights, right: SessionRight): boolean =>
  session.allRights || session.rights.some((item) => item.moduleCode === right.moduleCode && item.activityCode === right.activityCode)

/**
 * True when the signed-in role holds a right of a menu page (`menuCode` / `rightCode`, for example `User.Users` / `Add`), or bypasses every right
 * (Admin). Pages use it to hide a button the role cannot use; the API checks the same right again on the server.
 */
export function useHasRight(menuCode: string, rightCode: string): boolean {
  const allRights = useSession((state) => state.allRights)
  const rights = useSession((state) => state.rights)
  return hasRight({ allRights, rights }, { moduleCode: menuCode, activityCode: rightCode })
}
