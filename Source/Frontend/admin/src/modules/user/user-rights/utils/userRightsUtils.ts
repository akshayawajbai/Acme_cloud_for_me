import type { FieldOption } from '@app/components/formControls'
import { toControlId } from '@app/utilities/controlId'
import { idToText } from '@app/utilities/valueConvert'
import type { AccessLevel, MenuRightsTree, RightsMenu, RightsRole, RightsRowKind, RightsSaveInput, RightsState, RightsTableRow, RoleRights } from '../types/UserRights.types'

/** The route of the module. */
export const USER_RIGHTS_PATHS = Object.freeze({
  page: '/user-rights',
} as const)

/** The access levels (`acme_role_menu.ACCESS_LEVEL`). */
export const ACCESS_LEVEL = Object.freeze({ deny: 0, readOnly: 1, readWrite: 2 } as const)

/** One choice of the Access Rights column: `id` is the level as text, `value` its label. */
interface AccessChoice {
  id: string
  value: string
}

const READ_WRITE: AccessChoice = { id: idToText(ACCESS_LEVEL.readWrite), value: 'Read/Write' }
const READ_ONLY: AccessChoice = { id: idToText(ACCESS_LEVEL.readOnly), value: 'Read Only' }
const DENY: AccessChoice = { id: idToText(ACCESS_LEVEL.deny), value: 'Deny' }

/** The choices of each kind of row: a module is Read/Write or Deny; a page Read/Write, Read Only or Deny; an activity Read/Write (allowed) or Deny. */
export const ACCESS_CHOICES: Readonly<Record<RightsRowKind, readonly AccessChoice[]>> = Object.freeze({
  module: [READ_WRITE, DENY],
  page: [READ_WRITE, READ_ONLY, DENY],
  activity: [READ_WRITE, DENY],
})

const LEVEL_BY_TEXT: Readonly<Record<string, AccessLevel>> = Object.freeze({ [DENY.id]: ACCESS_LEVEL.deny, [READ_ONLY.id]: ACCESS_LEVEL.readOnly, [READ_WRITE.id]: ACCESS_LEVEL.readWrite })

/** The level a radio choice stands for (an unknown value is Deny). */
export const toAccessLevel = (value: string): AccessLevel => LEVEL_BY_TEXT[value] ?? ACCESS_LEVEL.deny

/** The options of the Role select. */
export const toRightsRoleOptions = (roles: readonly RightsRole[]): FieldOption[] => roles.map((role) => ({ value: idToText(role.roleId), label: role.roleName }))

const bySortOrder = <T extends { sortOrder: number }>(a: T, b: T) => a.sortOrder - b.sortOrder

/** The stable id of a row's radio group (rule F-20): `rdoAccessUserUsers`, an activity `rdoAccessUserUsersAdd`. */
const accessControlId = (menuCode: string, rightCode?: string): string =>
  `${toControlId('rdoAccess', menuCode.replaceAll('.', ' '))}${rightCode ? toControlId('', rightCode) : ''}`

/** True for a module: a top-level menu that only groups its pages (no route of its own). */
const isModuleMenu = (menu: RightsMenu): boolean => menu.parentMenuId === null && !menu.routePath

/**
 * The rows of the rights table, in tree order and numbered: each top-level menu in its order (a module row, then each of its pages with the page's
 * activities; or a top-level page such as Home with its activities), the text of each row in the Module, Sub Module or Activity column.
 */
export const buildRightsRows = (tree: MenuRightsTree | undefined): RightsTableRow[] => {
  if (!tree) return []
  const menus = [...tree.menus].sort(bySortOrder)
  const rights = [...tree.rights].sort(bySortOrder)
  const rows: Omit<RightsTableRow, 'serialNo'>[] = []
  const addActivities = (page: RightsMenu, moduleId: number | null) => {
    rights.filter((right) => right.menuId === page.menuId).forEach((right) => {
      rows.push({ key: `r${idToText(right.menuRightId)}`, kind: 'activity', module: '', subModule: '', activity: right.title, menuId: page.menuId, moduleId, menuRightId: right.menuRightId, controlId: accessControlId(page.menuCode, right.rightCode) })
    })
  }
  menus.filter((menu) => menu.parentMenuId === null).forEach((top) => {
    if (isModuleMenu(top)) {
      rows.push({ key: `m${idToText(top.menuId)}`, kind: 'module', module: top.title, subModule: '', activity: '', menuId: top.menuId, moduleId: null, menuRightId: null, controlId: accessControlId(top.menuCode) })
      menus.filter((menu) => menu.parentMenuId === top.menuId).forEach((page) => {
        rows.push({ key: `m${idToText(page.menuId)}`, kind: 'page', module: '', subModule: page.title, activity: '', menuId: page.menuId, moduleId: top.menuId, menuRightId: null, controlId: accessControlId(page.menuCode) })
        addActivities(page, top.menuId)
      })
    } else {
      rows.push({ key: `m${idToText(top.menuId)}`, kind: 'page', module: top.title, subModule: '', activity: '', menuId: top.menuId, moduleId: null, menuRightId: null, controlId: accessControlId(top.menuCode) })
      addActivities(top, null)
    }
  })
  return rows.map((row, index) => ({ ...row, serialNo: index + 1 }))
}

/** The rights of a role as the screen holds them. */
export const toRightsState = (rights: RoleRights | undefined): RightsState => ({
  levels: new Map((rights?.menus ?? []).map((menu) => [menu.menuId, menu.accessLevel])),
  allowed: new Set(rights?.menuRightIds ?? []),
})

/** The level stored for a module or a page (a menu with no level is Deny). */
const levelOf = (state: RightsState, menuId: number): AccessLevel => state.levels.get(menuId) ?? ACCESS_LEVEL.deny

/** The level a page really has: Deny while its module is Deny, else its own level. */
const pageLevelOf = (row: RightsTableRow, state: RightsState): AccessLevel =>
  row.moduleId !== null && levelOf(state, row.moduleId) === ACCESS_LEVEL.deny ? ACCESS_LEVEL.deny : levelOf(state, row.menuId)

/** The level a row shows: a module its own; a page its real level; an activity Read/Write only when it is allowed and its page is Read/Write. */
export const rowLevel = (row: RightsTableRow, state: RightsState): AccessLevel => {
  if (row.kind === 'module') return levelOf(state, row.menuId)
  if (row.kind === 'page') return pageLevelOf(row, state)
  return pageLevelOf(row, state) === ACCESS_LEVEL.readWrite && row.menuRightId !== null && state.allowed.has(row.menuRightId) ? ACCESS_LEVEL.readWrite : ACCESS_LEVEL.deny
}

/** True when a row cannot be changed: a page of a denied module, and an activity whose page is not Read/Write (they show Deny). */
export const isRowLocked = (row: RightsTableRow, state: RightsState): boolean => {
  if (row.kind === 'page') return row.moduleId !== null && levelOf(state, row.moduleId) === ACCESS_LEVEL.deny
  if (row.kind === 'activity') return pageLevelOf(row, state) !== ACCESS_LEVEL.readWrite
  return false
}

/**
 * The rights after one row is set (a preview; the API decides). A module or page keeps its level (its pages and activities keep their own
 * choices, so raising a module or a page again brings them back); an activity is allowed or not.
 */
export const setRowLevel = (row: RightsTableRow, level: AccessLevel, state: RightsState): RightsState => {
  if (row.kind === 'activity') {
    if (row.menuRightId === null) return state
    const allowed = new Set(state.allowed)
    if (level === ACCESS_LEVEL.readWrite) allowed.add(row.menuRightId)
    else allowed.delete(row.menuRightId)
    return { levels: state.levels, allowed }
  }
  const levels = new Map(state.levels)
  levels.set(row.menuId, level)
  return { levels, allowed: state.allowed }
}

/** Every module, page and activity of the table set to Read/Write, or every one to Deny. */
export const setAllRows = (rows: readonly RightsTableRow[], readWrite: boolean): RightsState => {
  const level = readWrite ? ACCESS_LEVEL.readWrite : ACCESS_LEVEL.deny
  return {
    levels: new Map(rows.filter((row) => row.kind !== 'activity').map((row) => [row.menuId, level])),
    allowed: new Set(readWrite ? rows.flatMap((row) => (row.menuRightId === null ? [] : [row.menuRightId])) : []),
  }
}

/** True when the screen differs from the role's stored rights (what the save would send differs). */
export const isRightsChanged = (rows: readonly RightsTableRow[], stored: RightsState, current: RightsState): boolean =>
  rows.some((row) => rowLevel(row, stored) !== rowLevel(row, current) || (row.kind !== 'activity' && levelOf(stored, row.menuId) !== levelOf(current, row.menuId)))

/** The body of the save: every module and page with its level, and the activities that are Read/Write on a Read/Write page. */
export const toRightsSaveInput = (roleId: number, rows: readonly RightsTableRow[], state: RightsState): RightsSaveInput => ({
  roleId,
  menus: rows.filter((row) => row.kind !== 'activity').map((row) => ({ menuId: row.menuId, accessLevel: levelOf(state, row.menuId) })),
  menuRightIds: rows.flatMap((row) => (row.kind === 'activity' && row.menuRightId !== null && rowLevel(row, state) === ACCESS_LEVEL.readWrite ? [row.menuRightId] : [])),
})
