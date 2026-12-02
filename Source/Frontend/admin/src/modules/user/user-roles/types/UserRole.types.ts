/** A role of the portal (`Role/GetRoles`, `Role/GetRoleById`). A locked role (Admin, Branch Admin) cannot be renamed or deleted. */
export interface UserRoleRow {
  roleId: number
  roleName: string
  isLocked: boolean
}

/** The body of `Role/SaveRole`. */
export interface UserRoleSaveInput {
  roleName: string
}

/** The body of `Role/UpdateRole`. */
export interface UserRoleUpdateInput {
  roleId: number
  roleName: string
}

/** The values of the role dialog. */
export interface UserRoleFormValues {
  roleName: string
}
