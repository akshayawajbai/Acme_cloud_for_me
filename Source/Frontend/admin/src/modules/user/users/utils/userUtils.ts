import type { FieldOption } from '@app/components/formControls'
import { emptyToUndefined, idToText, toPositiveInt } from '@app/utilities/valueConvert'
import type { RoleOption, UserDetail, UserEditState, UserFormValues, UserInputBase, UserRow, UserSaveInput, UserUpdateInput } from '../types/User.types'

/** The routes of the module (rule F-22). */
/** The menu page of the user list (`acme_menu`), whose rights (View, Add, Edit, Status, ResetPassword, Delete) decide the buttons shown. */
export const USER_MENU_CODE = 'User.Users'

export const USER_PATHS = Object.freeze({
  list: '/users',
  add: '/add-user',
  edit: '/edit-user',
} as const)

/** The Admin user: its role is kept by the API whatever is sent, so the form locks the Role field (legacy). */
export const ADMIN_USER_ID = 1

/** The country code a new user starts with (legacy form default). */
export const DEFAULT_COUNTRY_CODE = '91'

/** The router state that opens the edit page of a user. */
export const toEditState = (row: Pick<UserRow, 'userId'>): UserEditState => ({ userId: row.userId })

/** The user id of the edit page's router state, or `undefined` on the add page (no state) or when the state is not one of ours. */
export const editUserId = (state: unknown): number | undefined => {
  const userId = (state as Partial<UserEditState> | null)?.userId
  return typeof userId === 'number' && userId > 0 ? userId : undefined
}

/** A new user form. */
export const emptyUser = (): UserFormValues => ({
  firstName: '',
  lastName: '',
  roleId: '',
  userName: '',
  password: '',
  confirmPassword: '',
  countryCode: DEFAULT_COUNTRY_CODE,
  contactNo: '',
  emailId: '',
  address: '',
  notes: '',
})

/** The form values of a stored user (no password: an edit never changes it). */
export const toUserFormValues = (user: UserDetail): UserFormValues => ({
  firstName: user.firstName,
  lastName: user.lastName,
  roleId: idToText(user.roleId),
  userName: user.userName,
  password: '',
  confirmPassword: '',
  countryCode: user.countryCode,
  contactNo: user.contactNo,
  emailId: user.emailId,
  address: user.address,
  notes: user.notes,
})

/** The role options of the select; the stored role of an edited user is added when the list does not hold it (the caller's own role is never listed). */
export const toRoleOptions = (roles: readonly RoleOption[], current?: UserDetail): FieldOption[] => {
  const options = roles.map((role) => ({ value: idToText(role.roleId), label: role.roleName }))
  return current && !roles.some((role) => role.roleId === current.roleId) ? [...options, { value: idToText(current.roleId), label: current.userRole }] : options
}

/** The fields a new and an edited user share; an empty optional text is left out. */
const toInputBase = (values: UserFormValues): UserInputBase => ({
  firstName: values.firstName,
  lastName: emptyToUndefined(values.lastName),
  roleId: toPositiveInt(values.roleId) ?? 0,
  countryCode: emptyToUndefined(values.countryCode),
  contactNo: values.contactNo,
  emailId: values.emailId,
  address: emptyToUndefined(values.address),
  notes: emptyToUndefined(values.notes),
})

/** The body of `User/SaveUser`. */
export const toUserSaveInput = (values: UserFormValues): UserSaveInput => ({
  ...toInputBase(values),
  userName: values.userName,
  password: values.password,
  confirmPassword: values.confirmPassword,
})

/** The body of `User/UpdateUser`. */
export const toUserUpdateInput = (userId: number, values: UserFormValues): UserUpdateInput => ({ ...toInputBase(values), userId })
