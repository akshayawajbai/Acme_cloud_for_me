import type { UserRoleFormValues, UserRoleRow } from '../types/UserRole.types'

/** The route of the module (add and edit are a dialog on the list, rule F-21: a one-field form). */
/** The menu page of the role list (`acme_menu`), whose rights (View, Add, Edit, Delete) decide the buttons shown. */
export const USER_ROLE_MENU_CODE = 'User.UserRoles'

export const USER_ROLE_PATHS = Object.freeze({
  list: '/user-roles',
} as const)

/** The values of the dialog: empty to add, the stored name to rename. */
export const toUserRoleFormValues = (role: UserRoleRow | null): UserRoleFormValues => ({ roleName: role?.roleName ?? '' })
