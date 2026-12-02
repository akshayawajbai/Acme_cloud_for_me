/** The body of `Authentication/ChangePassword` (signed in): the current password and the new password typed twice. */
export interface ChangePasswordInput {
  currentPassword: string
  newPassword: string
  confirmPassword: string
}

/** The values of the change password form. */
export interface ChangePasswordFormValues {
  currentPassword: string
  newPassword: string
  confirmPassword: string
}

/** The signed-in user's own profile (`Profile/GetMyProfile`); the role and status are read-only text. */
export interface MyProfile {
  userName: string
  firstName: string
  lastName: string
  address: string
  countryCode: string
  contactNo: string
  emailId: string
  notes: string
  userRole: string
  userStatus: string
}

/** The body of `Profile/UpdateMyProfile` (always the signed-in user). */
export interface MyProfileInput {
  firstName: string
  lastName?: string
  address?: string
  countryCode?: string
  contactNo: string
  emailId: string
  notes?: string
}

/** The values of the profile form. */
export interface MyProfileFormValues {
  firstName: string
  lastName: string
  address: string
  countryCode: string
  contactNo: string
  emailId: string
  notes: string
}
