import { create } from 'zustand'
import { persist } from 'zustand/middleware'
import type { LoginResult } from '@app/services/authService'
import type { MenuEntry, SessionAccess, SessionRight, SessionRole, SessionUser } from '@app/types/session'

export type { SessionUser } from '@app/types/session'

interface SessionState {
  token: string | null
  user: SessionUser | null
  /** The roles the user can switch to (empty when the API sends none). */
  roles: SessionRole[]
  /** The menu and rights sent by the API with the session; empty means the app shows its static menu with full access. */
  menu: MenuEntry[]
  /** True until the user has changed the password: the portal then opens only its Change Password page (legacy `PASSWORD_STATUS = 0`). */
  mustChangePassword: boolean
  /** True when the role bypasses every right (legacy role 1, Admin). */
  allRights: boolean
  /** The module activities the role is allowed. */
  rights: SessionRight[]
  login: (session: LoginResult) => void
  /** Replaces the menu and rights with the ones the API reads again (`Authentication/GetMyAccess`, `useAccessRefresh`). */
  updateAccess: (access: SessionAccess) => void
  /** Records that the password was changed, so the portal opens all its pages again. */
  passwordChanged: () => void
  logout: () => void
}

const SIGNED_OUT = { token: null, user: null, roles: [], menu: [], mustChangePassword: false, allRights: false, rights: [] }

/**
 * Signed-in user, token, roles, menu and rights of this portal (persisted in this browser, per origin). The session is created by the SSO hand-off
 * (`/sso`); the backend validates the JWT and checks every right on the server; the UI only mirrors them to hide what the user may not use.
 */
export const useSession = create<SessionState>()(
  persist(
    (set) => ({
      ...SIGNED_OUT,
      login: (session) => {
        set({ token: session.token, user: session.user, roles: session.roles, menu: session.menu, mustChangePassword: session.mustChangePassword, allRights: session.allRights, rights: session.rights })
      },
      updateAccess: (access) => { set({ menu: access.menu, allRights: access.allRights, rights: access.rights }) },
      passwordChanged: () => { set({ mustChangePassword: false }) },
      logout: () => { set(SIGNED_OUT) },
    }),
    { name: 'acme-session' },
  ),
)
