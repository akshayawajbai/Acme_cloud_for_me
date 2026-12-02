import type { FieldOption } from '@app/components/formControls'
import { safeReturnPath, SSO_PARAMS } from '@app/config/sso'
import type {
  ConfirmationCodeFormValues, NewPasswordFormValues, ResetChannel, ResetChannelFormValues, ResetPasswordInput, SignInFormValues, SignInInput, UserNameFormValues,
} from '../types/Authentication.types'

/** The routes of the module. */
export const AUTHENTICATION_PATHS = Object.freeze({
  login: '/login',
  forgot: '/forgot-password',
} as const)

/** The choices of step 2 of Forgot Password (legacy radio buttons SMS / Email). */
export const RESET_CHANNEL_OPTIONS: readonly FieldOption[] = Object.freeze([
  { value: 'Sms', label: 'SMS' },
  { value: 'Email', label: 'Email' },
] satisfies { value: ResetChannel; label: string }[])

/**
 * The page to open after the sign-in: the `?returnUrl=` that `RequireAuth` put on the sign-in address (`location.search`) when it is a path of this
 * app (one leading slash, never another host), else the home page (no open redirect).
 */
export const returnPathFromSearch = (search: string): string => safeReturnPath(new URLSearchParams(search).get(SSO_PARAMS.returnUrl)?.trim())

/** The body of a sign-in: the head office code and user name (trimmed by the validator) and the password exactly as typed. */
export const toSignInInput = (values: SignInFormValues): SignInInput => ({ headOfficeCode: values.headOfficeCode, userName: values.userName, password: values.password })

/** A new sign-in form. */
export const emptySignIn = (): SignInFormValues => ({ headOfficeCode: '', userName: '', password: '' })

/** A new step 1 of Forgot Password. */
export const emptyUserName = (): UserNameFormValues => ({ userName: '' })

/** A new step 2 of Forgot Password: no channel chosen yet. */
export const emptyResetChannel = (): ResetChannelFormValues => ({ channel: '' })

/** A new step 3 of Forgot Password. */
export const emptyConfirmationCode = (): ConfirmationCodeFormValues => ({ code: '' })

/** A new step 4 of Forgot Password. */
export const emptyNewPassword = (): NewPasswordFormValues => ({ newPassword: '', confirmPassword: '' })

/** The body of a reset: the accepted user name and code, and the two passwords exactly as typed (a password is never trimmed). */
export const toResetPasswordInput = (userName: string, code: string, values: NewPasswordFormValues): ResetPasswordInput =>
  ({ userName, code, newPassword: values.newPassword, confirmPassword: values.confirmPassword })
