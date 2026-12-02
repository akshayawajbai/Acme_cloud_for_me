import { z } from 'zod'
import { richTextToPlain } from '@app/utilities/richText'

/** Text limits of the demo forms (sample values: a real feature takes them from its database columns). */
export const COMPONENT_LIBRARY_FIELD_LIMITS = Object.freeze({
  firstName: 50,
  email: 100,
  website: 200,
  password: 64,
  quantity: 6,
  notes: 500,
  address: 100,
  description: 2000,
  summary: 200,
  maxSkills: 5,
  discountMax: 100,
} as const)

/** File limits of the demo upload controls. */
export const COMPONENT_LIBRARY_FILE_LIMITS = Object.freeze({ maxSizeMb: 2, extensions: ['pdf', 'png', 'jpg', 'jpeg'], accept: '.pdf,.png,.jpg,.jpeg', imageAccept: '.png,.jpg,.jpeg' } as const)

/** The messages of the demo forms: Title Case sentences that name the field (F-17). */
export const COMPONENT_LIBRARY_MESSAGES = Object.freeze({
  firstNameRequired: 'First Name Is Required.',
  firstNameLength: `First Name Must Be At Most ${String(COMPONENT_LIBRARY_FIELD_LIMITS.firstName)} Characters.`,
  emailRequired: 'Email Is Required.',
  emailFormat: 'Enter A Valid Email.',
  phoneFormat: 'Enter A Valid Phone Number.',
  zipFormat: 'Enter A Valid Zip Code.',
  websiteFormat: 'Enter A Valid Website.',
  branchRequired: 'Branch Is Required.',
  employmentTypeRequired: 'Employment Type Is Required.',
  termsRequired: 'Agree To The Terms To Continue.',
  addressRequired: 'Address Line 1 Is Required.',
  joiningDateRequired: 'Joining Date Is Required.',
  periodOrder: 'Period To Must Not Be Earlier Than Period From.',
  descriptionRequired: 'Description Is Required.',
} as const)

const PHONE = /^\(\d{3}\) \d{3}-\d{4}$/
const ZIP = /^\d{5}(-\d{4})?$/
const limits = COMPONENT_LIBRARY_FIELD_LIMITS
const messages = COMPONENT_LIBRARY_MESSAGES

/** An optional text: blank passes, otherwise `rule` decides. */
const optionalText = (rule: (value: string) => boolean, message: string) => z.string().refine((value) => value.trim() === '' || rule(value.trim()), message)

/** The schema of the text and choice controls demo form. */
export const textControlsSchema = z.object({
  firstName: z.string().trim().min(1, messages.firstNameRequired).max(limits.firstName, messages.firstNameLength),
  email: z.string().trim().min(1, messages.emailRequired).max(limits.email).pipe(z.email(messages.emailFormat)),
  phone: optionalText((value) => PHONE.test(value), messages.phoneFormat),
  zip: optionalText((value) => ZIP.test(value), messages.zipFormat),
  website: optionalText((value) => z.url().safeParse(value).success, messages.websiteFormat),
  password: z.string().max(limits.password),
  salary: z.number().nonnegative().optional(),
  discount: z.number().min(0).max(limits.discountMax).optional(),
  quantity: z.string().max(limits.quantity),
  notes: z.string().max(limits.notes),
  branch: z.string().min(1, messages.branchRequired),
  reportsTo: z.string(),
  departments: z.array(z.string()),
  employmentType: z.string().min(1, messages.employmentTypeRequired),
  shift: z.string(),
  benefits: z.array(z.string()),
  isActive: z.boolean(),
  agreeToTerms: z.boolean().refine((value) => value, messages.termsRequired),
  skills: z.array(z.string()).max(limits.maxSkills),
  addressLine1: z.string().trim().min(1, messages.addressRequired).max(limits.address),
  addressLine2: z.string().max(limits.address),
})

/** The schema of the pickers, files and editors demo form. */
export const pickerControlsSchema = z
  .object({
    joiningDate: z.string().min(1, messages.joiningDateRequired),
    meetingAt: z.string().nullable(),
    startTime: z.string(),
    payrollMonth: z.string(),
    fiscalFrom: z.string(),
    fiscalTo: z.string(),
    periodFrom: z.string(),
    periodTo: z.string(),
    leavePeriod: z.object({ from: z.string(), to: z.string() }),
    brandColor: z.string().nullable(),
    attachments: z.array(z.instanceof(File)),
    description: z.string().refine((value) => richTextToPlain(value) !== '', messages.descriptionRequired),
    summary: z.string().max(limits.summary),
  })
  .refine((values) => values.periodFrom === '' || values.periodTo === '' || values.periodTo >= values.periodFrom, { path: ['periodTo'], message: messages.periodOrder })
