/** A row of the user list (`User/GetUsers`): the users the signed-in user created. */
export interface UserRow {
  userId: number
  name: string
  userName: string
  role: string
  contactNo: string
  /** Several addresses joined with ", ". */
  email: string
  /** "Active" or "Inactive". */
  status: string
  isActive: boolean
}

/** One user as `User/GetUserById` answers it (the password is never returned). */
export interface UserDetail {
  userId: number
  userName: string
  firstName: string
  lastName: string
  address: string
  countryCode: string
  contactNo: string
  emailId: string
  notes: string
  roleId: number
  userRole: string
  status: number
  userStatus: string
}

/** A role a user can be given (`User/GetRoleOptions`: the portal roles except the caller's own). */
export interface RoleOption {
  roleId: number
  roleName: string
}

/** The fields that a new user and an edited user share. */
export interface UserInputBase {
  firstName: string
  lastName?: string
  roleId: number
  countryCode?: string
  contactNo: string
  emailId: string
  address?: string
  notes?: string
}

/** The body of `User/SaveUser`. */
export interface UserSaveInput extends UserInputBase {
  userName: string
  password: string
  confirmPassword: string
}

/** The body of `User/UpdateUser`: no user name and no password (the stored user name is kept). */
export interface UserUpdateInput extends UserInputBase {
  userId: number
}

/** The body of `User/UpdateUserStatus`. */
export interface UserStatusInput {
  userId: number
  isActive: boolean
}

/** The values of the user form (the role is the text value of the select). */
export interface UserFormValues {
  firstName: string
  lastName: string
  roleId: string
  userName: string
  password: string
  confirmPassword: string
  countryCode: string
  contactNo: string
  emailId: string
  address: string
  notes: string
}

/** The router state of the edit page (`/edit-user`, rule F-22). */
export interface UserEditState {
  userId: number
}
