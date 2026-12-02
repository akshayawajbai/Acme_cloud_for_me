import { z } from 'zod'

/** The limit of the Auth API `Role` validator (API.md, phase Admin 02: `user_role.USERROLE`); the API validator is authoritative. */
export const USER_ROLE_FIELD_LIMITS = Object.freeze({ roleName: 30 } as const)

/** The texts of the dialog: the same texts as the Auth API validator. */
export const USER_ROLE_MESSAGES = Object.freeze({
  roleNameRequired: 'Role Name Is Required.',
  roleNameTooLong: 'Role Name Must Be At Most 30 Characters.',
} as const)

/** The role dialog. */
export const userRoleSchema = z.object({
  roleName: z.string().trim().min(1, USER_ROLE_MESSAGES.roleNameRequired).max(USER_ROLE_FIELD_LIMITS.roleName, USER_ROLE_MESSAGES.roleNameTooLong),
})
