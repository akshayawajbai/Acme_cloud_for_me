import { z } from 'zod'

/** The limits of the Auth API `User` validators (API.md, phase Admin 02: columns of `user_info`); the API validator is authoritative. */
export const USER_FIELD_LIMITS = Object.freeze({
  firstName: 50,
  lastName: 50,
  userName: 50,
  password: 50,
  countryCode: 3,
  contactNo: 10,
  emailId: 240,
  address: 250,
  notes: 250,
} as const)

/** The texts of the form: the same texts as the Auth API validator. */
export const USER_MESSAGES = Object.freeze({
  firstNameRequired: 'First Name Is Required.',
  firstNameTooLong: 'First Name Must Be At Most 50 Characters.',
  lastNameTooLong: 'Last Name Must Be At Most 50 Characters.',
  roleRequired: 'Role Is Required.',
  userNameRequired: 'User Name Is Required.',
  userNameTooLong: 'User Name Is Too Long.',
  passwordRequired: 'Password Is Required.',
  passwordTooLong: 'Password Must Be At Most 50 Characters.',
  passwordPolicy: 'Password Must Be 8-10 Characters Long With At Least 1 Numeric, 1 Alphabet And 1 Special Character.',
  confirmPasswordRequired: 'Confirm Password Is Required.',
  confirmPasswordMismatch: "Password Doesn't Match.",
  countryCodeTooLong: 'Country Code Must Be At Most 3 Characters.',
  contactNoRequired: 'Mobile Number Is Required.',
  contactNoLength: 'Maximum 10 Digits Required.',
  emailRequired: 'E-Mail Is Required.',
  emailTooLong: 'E-Mail Must Be At Most 240 Characters.',
  emailInvalid: 'Invalid E-Mail.',
  addressTooLong: 'Address Must Be At Most 250 Characters.',
  notesTooLong: 'Notes Must Be At Most 250 Characters.',
} as const)

/** The hint of the password. */
export const USER_PASSWORD_HINT = 'At least 8 characters with a letter, a digit and one of $ @ ! % * # ? &.'

/** The hint of the e-mail: several addresses are separated by commas. */
export const USER_EMAIL_HINT = 'Separate several addresses with commas.'

/** The legacy password rule of the user form (`[$@$!%*#?&]`): a letter, a digit and one of `$ @ ! % * # ? &`, at least 8 characters, only those characters. */
const PASSWORD_PATTERN = /^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@!%*#?&])[A-Za-z\d$@!%*#?&]{8,}$/

/** One address of the legacy e-mail rule. */
const EMAIL_PATTERN = /^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$/

/**
 * The legacy list rule (`^((address)*([,])*)*$`): addresses separated by commas, no spaces. Checked part by part, which is the same for every list a
 * person types and avoids the nested quantifiers of the legacy pattern in the browser.
 */
const isEmailList = (value: string): boolean => value.split(',').every((part) => part === '' || EMAIL_PATTERN.test(part))

const optionalText = (max: number, message: string) => z.string().trim().max(max, message)

/** The user form: the user name and the password only when a user is added (an edit never changes them). */
export const userSchema = (isNew: boolean) =>
  z
    .object({
      firstName: z.string().trim().min(1, USER_MESSAGES.firstNameRequired).max(USER_FIELD_LIMITS.firstName, USER_MESSAGES.firstNameTooLong),
      lastName: optionalText(USER_FIELD_LIMITS.lastName, USER_MESSAGES.lastNameTooLong),
      roleId: z.string().min(1, USER_MESSAGES.roleRequired),
      userName: isNew ? z.string().trim().min(1, USER_MESSAGES.userNameRequired).max(USER_FIELD_LIMITS.userName, USER_MESSAGES.userNameTooLong) : z.string(),
      password: isNew
        ? z.string().min(1, USER_MESSAGES.passwordRequired).max(USER_FIELD_LIMITS.password, USER_MESSAGES.passwordTooLong).regex(PASSWORD_PATTERN, USER_MESSAGES.passwordPolicy)
        : z.string(),
      confirmPassword: isNew ? z.string().min(1, USER_MESSAGES.confirmPasswordRequired) : z.string(),
      countryCode: optionalText(USER_FIELD_LIMITS.countryCode, USER_MESSAGES.countryCodeTooLong),
      contactNo: z.string().trim().min(1, USER_MESSAGES.contactNoRequired).length(USER_FIELD_LIMITS.contactNo, USER_MESSAGES.contactNoLength),
      emailId: z
        .string()
        .trim()
        .min(1, USER_MESSAGES.emailRequired)
        .max(USER_FIELD_LIMITS.emailId, USER_MESSAGES.emailTooLong)
        .refine(isEmailList, USER_MESSAGES.emailInvalid),
      address: optionalText(USER_FIELD_LIMITS.address, USER_MESSAGES.addressTooLong),
      notes: optionalText(USER_FIELD_LIMITS.notes, USER_MESSAGES.notesTooLong),
    })
    .superRefine((values, ctx) => {
      if (isNew && values.confirmPassword !== '' && values.confirmPassword !== values.password) ctx.addIssue({ code: 'custom', path: ['confirmPassword'], message: USER_MESSAGES.confirmPasswordMismatch })
    })

/** The user name is checked for availability only when it is filled and within its limit. */
export const isCheckableUserName = (userName: string): boolean => userName !== '' && userName.length <= USER_FIELD_LIMITS.userName
