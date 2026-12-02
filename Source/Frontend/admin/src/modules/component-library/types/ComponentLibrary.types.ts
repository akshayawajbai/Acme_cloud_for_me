import type { DateRange } from '@app/components/formControls'

/** The sections of the Component Library page, one tab each. */
export type LibrarySection = 'buttons' | 'feedback' | 'layout' | 'navigation' | 'dialogs' | 'content' | 'forms' | 'pickers' | 'tables' | 'charts' | 'workspace' | 'icons'

/** A sample branch row (client-mode table). Fake data of the Component Library only. */
export interface SampleBranch {
  branchId: number
  code: string
  name: string
  city: string
  manager: string
  employees: number
  isActive: boolean
}

/** A sample voucher row (server-mode table). Fake data of the Component Library only. */
export interface SampleVoucher {
  voucherId: number
  voucherNo: string
  voucherDate: string
  branchName: string
  payee: string
  amount: number
  status: 'Draft' | 'Approved' | 'Rejected'
}

/** A sample employee (lists, labels, identity cards). Fake data of the Component Library only. */
export interface SampleEmployee {
  employeeId: number
  name: string
  designation: string
  branchName: string
  email: string
}

/** The values of the text and choice controls demo form. */
export interface TextControlsFormValues {
  firstName: string
  email: string
  phone: string
  zip: string
  website: string
  password: string
  salary?: number
  discount?: number
  quantity: string
  notes: string
  branch: string
  reportsTo: string
  departments: string[]
  employmentType: string
  shift: string
  benefits: string[]
  isActive: boolean
  agreeToTerms: boolean
  skills: string[]
  addressLine1: string
  addressLine2: string
}

/** The values of the pickers, files and editors demo form. */
export interface PickerControlsFormValues {
  joiningDate: string
  meetingAt: string | null
  startTime: string
  payrollMonth: string
  fiscalFrom: string
  fiscalTo: string
  periodFrom: string
  periodTo: string
  leavePeriod: DateRange
  brandColor: string | null
  attachments: File[]
  description: string
  summary: string
}

/** A query of the in-memory voucher source: the same shape as the API's `PageQuery`. */
export interface SampleVoucherQuery {
  pageNumber: number
  pageSize: number
  search: string
  sortBy?: string
  sortDescending: boolean
}
