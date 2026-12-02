/** The signed-in user as the app shows it. The ids come from the API that issued the token; the browser never decides them. */
export interface SessionUser {
  id: string
  name: string
  email: string
  role: string
  roleId?: number
  /** The office (head office or branch) the user works for, when the API sends one; shown in the header. */
  organizationId?: number
  organizationName?: string
  /** The code of the signed-in head office (a head-office session, ADR-021); absent in the admin portal. */
  organizationCode?: string
}

/** A role the signed-in user holds and can switch to. */
export interface SessionRole {
  roleId: number
  roleName: string
}

/** Kind of a menu entry: 0 section header, 1 top item (a link, or a group when it has no route), 2 child of a group. */
export type MenuEntryKind = 0 | 1 | 2

/** Access of the signed-in role to a menu entry: 1 Read/Write, 2 Read Only. Features the role may not use are not in the menu. */
export type MenuAccessRight = 1 | 2

/** One entry of the menu the API sends with the session (the role's features with its right). */
export interface MenuEntry {
  featureId: number
  parentId: number | null
  title: string
  kind: MenuEntryKind
  routePath: string | null
  icon: string | null
  sortOrder: number
  accessRight: MenuAccessRight
}

/** A right of the signed-in user: an activity of a module the user's role is allowed. The API checks it again on the server. */
export interface SessionRight {
  moduleCode: string
  activityCode: string
}

/** The session the Auth API issues to a portal (`Authentication/ExchangeSsoCode`, `Authentication/SwitchRole`). */
export interface SignInAnswer {
  /** The portal the session was issued for (`Admin`, `HeadOffice`), the same as the token's Portal claim (ADR-021). */
  portal?: string
  token: string
  expiresAt: string
  user: { userId: number; organizationId?: number; organizationName?: string; organizationCode?: string; email: string; firstName: string; lastName: string; roleId: number; roleName: string }
  roles: SessionRole[]
  menu: MenuEntry[]
  /** True when the user must change the password before using the portal (legacy `PASSWORD_STATUS = 0`). */
  mustChangePassword: boolean
  /** True when the role bypasses every right (legacy role 1, Admin). */
  allRights: boolean
  /** The rights of the user's role (`Rights.FetchUserRightsForMenu`, ALLOW = 1). */
  rights: SessionRight[]
}

/** The signed-in user's current menu and rights, read again from the database (`Authentication/GetMyAccess`). */
export interface SessionAccess {
  menu: MenuEntry[]
  allRights: boolean
  rights: SessionRight[]
}
