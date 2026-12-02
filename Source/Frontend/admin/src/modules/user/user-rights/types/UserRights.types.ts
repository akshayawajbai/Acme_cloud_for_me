/** A role whose rights can be set (`UserRights/GetRightsRoles`: the portal roles; Admin holds every right and is not listed). */
export interface RightsRole {
  roleId: number
  roleName: string
}

/**
 * A menu of the portal (`acme_menu`). A **module** is a top-level menu without a route (User, Office, ...); a **page** has a route: a sub module under
 * a module (User, User Role, ...) or a top-level page (Home).
 */
export interface RightsMenu {
  menuId: number
  parentMenuId: number | null
  menuCode: string
  title: string
  icon: string | null
  routePath: string | null
  sortOrder: number
}

/** An activity of a page (`acme_menu_right`): Add, Edit, Activate / Deactivate, Reset Password, Delete, Save, Reply ... */
export interface MenuRight {
  menuRightId: number
  menuId: number
  rightCode: string
  title: string
  sortOrder: number
}

/** The answer of `UserRights/GetMenuRights`: the menus of the portal and the activities of their pages. */
export interface MenuRightsTree {
  menus: RightsMenu[]
  rights: MenuRight[]
}

/** An access level: 0 Deny, 1 Read Only (a page only), 2 Read/Write. */
export type AccessLevel = 0 | 1 | 2

/** The access level of a role to a module or a page. */
export interface RoleMenuAccess {
  menuId: number
  accessLevel: AccessLevel
}

/** The answer of `UserRights/GetRightsByRole`: the levels the role holds (a menu left out is Deny) and the activities it is allowed. */
export interface RoleRights {
  menus: RoleMenuAccess[]
  menuRightIds: number[]
}

/** The body of `UserRights/SaveRightsByRole`: every module and page with its level, and every allowed activity (the rest are removed). */
export interface RightsSaveInput {
  roleId: number
  menus: RoleMenuAccess[]
  menuRightIds: number[]
}

/** The kind of a row of the rights table. */
export type RightsRowKind = 'module' | 'page' | 'activity'

/** One row of the rights table, in tree order: a module, a page of it, an activity of that page. */
export interface RightsTableRow {
  /** Stable row id: `m{menuId}` for a module or page, `r{menuRightId}` for an activity. */
  key: string
  serialNo: number
  kind: RightsRowKind
  /** The text of the Module, Sub Module and Activity columns (empty when the row is not at that level). */
  module: string
  subModule: string
  activity: string
  /** The menu of a module or page row; for an activity, the page it belongs to. */
  menuId: number
  /** The module that holds the page (or the activity's page); null for a module, a top-level page and its activities. */
  moduleId: number | null
  /** The activity of an activity row; null otherwise. */
  menuRightId: number | null
  /** The id of the row's radio group (rule F-20). */
  controlId: string
}

/** The rights on screen: the level of each module and page (a menu left out is Deny) and the allowed activities. */
export interface RightsState {
  levels: ReadonlyMap<number, AccessLevel>
  allowed: ReadonlySet<number>
}
