import { emptyToUndefined } from '@app/utilities/valueConvert'
import type { ChangePasswordFormValues, ChangePasswordInput, MyProfile, MyProfileFormValues, MyProfileInput } from '../types/Account.types'

/**
 * The routes of the module. The router passes `changePassword` to `RequireAuth`, which opens it while the password must be changed; `myProfile` is
 * the `profilePath` of `app.config.ts` (the Profile entry of the account menu).
 */
export const ACCOUNT_PATHS = Object.freeze({
  changePassword: '/change-password',
  myProfile: '/my-profile',
} as const)

/** The country code the legacy profile page shows when none is stored. */
export const DEFAULT_COUNTRY_CODE = '91'

/** A new change password form. */
export const emptyChangePassword = (): ChangePasswordFormValues => ({ currentPassword: '', newPassword: '', confirmPassword: '' })

/** The body of a change: the three passwords exactly as typed (a password is never trimmed). */
export const toChangePasswordInput = (values: ChangePasswordFormValues): ChangePasswordInput => ({
  currentPassword: values.currentPassword,
  newPassword: values.newPassword,
  confirmPassword: values.confirmPassword,
})

/** The profile form before the profile has loaded. */
export const emptyMyProfile = (): MyProfileFormValues => ({ firstName: '', lastName: '', address: '', countryCode: DEFAULT_COUNTRY_CODE, contactNo: '', emailId: '', notes: '' })

/** The form values of the stored profile (a blank country code shows as the legacy default). */
export const toMyProfileFormValues = (profile: MyProfile): MyProfileFormValues => ({
  firstName: profile.firstName,
  lastName: profile.lastName,
  address: profile.address,
  countryCode: emptyToUndefined(profile.countryCode) ?? DEFAULT_COUNTRY_CODE,
  contactNo: profile.contactNo,
  emailId: profile.emailId,
  notes: profile.notes,
})

/** The body of `Profile/UpdateMyProfile`; an empty optional text is left out. */
export const toMyProfileInput = (values: MyProfileFormValues): MyProfileInput => ({
  firstName: values.firstName,
  lastName: emptyToUndefined(values.lastName),
  address: emptyToUndefined(values.address),
  countryCode: emptyToUndefined(values.countryCode),
  contactNo: values.contactNo,
  emailId: values.emailId,
  notes: emptyToUndefined(values.notes),
})
