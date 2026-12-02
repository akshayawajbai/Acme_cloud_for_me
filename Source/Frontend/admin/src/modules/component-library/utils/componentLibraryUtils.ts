import type { PagedResult } from '@app/api/unwrapEnvelope'
import { currentMonth, formatIsoDate, type CalendarEvent } from '@app/components/calendar'
import type { Datum } from '@app/components/charts'
import type { FieldOption, ServerDropdownFetchFn, SelectOption, SelectOptionGroup } from '@app/components/formControls'
import type { LabelSheetItem, PrintableField, PrintableSignature, DiffSegment } from '@app/components/ui'
import type { MetricItem, RegisterRow, RowListItem } from '@app/components/workspace'
import { shiftIsoDate } from '@app/utilities/dateFormat'
import type { PickerControlsFormValues, SampleBranch, SampleEmployee, SampleVoucher, SampleVoucherQuery, TextControlsFormValues } from '../types/ComponentLibrary.types'

/**
 * The static sample data of the development-only Component Library (frontend-standards F-5): clearly fake, generic business records, local to this
 * module. It never reaches an API and no other module may use it (F-9 forbids sample data anywhere else).
 */

//#region Lists
const CITIES = ['Springfield', 'Riverside', 'Fairview', 'Georgetown', 'Franklin', 'Clinton', 'Madison', 'Salem']
const FIRST_NAMES = ['Alex', 'Jordan', 'Taylor', 'Morgan', 'Casey', 'Riley', 'Jamie', 'Avery', 'Quinn', 'Drew']
const LAST_NAMES = ['Sample', 'Example', 'Demo', 'Placeholder', 'Tester', 'Mockley', 'Fakeson', 'Specimen']
const DESIGNATIONS = ['Accountant', 'Branch Manager', 'Cashier', 'Clerk', 'Auditor', 'Officer']
const STATUSES: SampleVoucher['status'][] = ['Draft', 'Approved', 'Rejected']

/** The name of the sample person at a position of the list. */
const personName = (index: number) => `${FIRST_NAMES[index % FIRST_NAMES.length] ?? ''} ${LAST_NAMES[index % LAST_NAMES.length] ?? ''}`
//#endregion

//#region Records
/** 40 sample branches: a bounded reference list, so the client-mode table holds all of them. */
export const SAMPLE_BRANCHES: SampleBranch[] = Array.from({ length: 40 }, (_, index) => ({
  branchId: index + 1,
  code: `BR-${String(101 + index)}`,
  name: `${CITIES[index % CITIES.length] ?? ''} Branch ${String(Math.floor(index / CITIES.length) + 1)}`,
  city: CITIES[index % CITIES.length] ?? '',
  manager: personName(index),
  employees: 5 + ((index * 7) % 40),
  isActive: index % 6 !== 0,
}))

/** 25 sample employees. */
export const SAMPLE_EMPLOYEES: SampleEmployee[] = Array.from({ length: 25 }, (_, index) => ({
  employeeId: index + 1,
  name: personName(index + 3),
  designation: DESIGNATIONS[index % DESIGNATIONS.length] ?? '',
  branchName: SAMPLE_BRANCHES[index % SAMPLE_BRANCHES.length]?.name ?? '',
  email: `employee${String(index + 1)}@example.com`,
}))

/** 260 sample vouchers: a growing list, so the demo binds it through the `server` prop of the table. */
const SAMPLE_VOUCHERS: SampleVoucher[] = Array.from({ length: 260 }, (_, index) => ({
  voucherId: index + 1,
  voucherNo: `PV-${String(10001 + index)}`,
  voucherDate: shiftIsoDate('2026-11-20', 0, -index),
  branchName: SAMPLE_BRANCHES[index % SAMPLE_BRANCHES.length]?.name ?? '',
  payee: `${personName(index + 1)} Supplies`,
  amount: 125 + ((index * 3719) % 98000) / 4,
  status: STATUSES[index % STATUSES.length] ?? 'Draft',
}))
//#endregion

//#region In-memory paged source
/** How long the in-memory source waits before it answers, so the table shows its loader as with a real API. */
const SAMPLE_LATENCY_MS = 450

const VOUCHER_SORT_KEYS = ['voucherNo', 'voucherDate', 'branchName', 'payee', 'amount', 'status'] as const
type VoucherSortKey = (typeof VOUCHER_SORT_KEYS)[number]
const isVoucherSortKey = (key: string | undefined): key is VoucherSortKey => VOUCHER_SORT_KEYS.some((allowed) => allowed === key)

/** The order of two vouchers by one column (numbers by value, text by its words). */
const compareVouchers = (a: SampleVoucher, b: SampleVoucher, key: VoucherSortKey) => {
  const left = a[key]
  const right = b[key]
  return typeof left === 'number' && typeof right === 'number' ? left - right : String(left).localeCompare(String(right))
}

/** Waits `ms` milliseconds. */
const wait = (ms: number) => new Promise<void>((resolve) => { window.setTimeout(resolve, ms) })

/**
 * One page of the sample vouchers for a query (search, sort, page), answered like the API answers a `PageQuery` with a `PagedResult<T>`. It stands in
 * for the feature service of a real list; a real page never pages, sorts or searches in the browser (F-14).
 */
export async function loadSampleVoucherPage(query: SampleVoucherQuery): Promise<PagedResult<SampleVoucher>> {
  await wait(SAMPLE_LATENCY_MS)
  const text = query.search.trim().toLowerCase()
  const matching = text === '' ? SAMPLE_VOUCHERS : SAMPLE_VOUCHERS.filter((voucher) => [voucher.voucherNo, voucher.branchName, voucher.payee, voucher.status].some((value) => value.toLowerCase().includes(text)))
  const sortKey = query.sortBy
  const sorted = isVoucherSortKey(sortKey) ? [...matching].sort((a, b) => compareVouchers(a, b, sortKey) * (query.sortDescending ? -1 : 1)) : matching
  const start = (query.pageNumber - 1) * query.pageSize
  return { items: sorted.slice(start, start + query.pageSize), totalCount: sorted.length, pageNumber: query.pageNumber, pageSize: query.pageSize }
}

/** The option loader of the server-side dropdown demo: the sample employees a page at a time, filtered by the search text. */
export const searchSampleEmployees: ServerDropdownFetchFn = async ({ page, pageSize, search }) => {
  await wait(SAMPLE_LATENCY_MS)
  const text = search.trim().toLowerCase()
  const matching = SAMPLE_EMPLOYEES.filter((employee) => text === '' || employee.name.toLowerCase().includes(text))
  const start = (page - 1) * pageSize
  return {
    items: matching.slice(start, start + pageSize).map((employee): SelectOption => ({ id: String(employee.employeeId), value: employee.name, description: employee.designation })),
    hasMore: start + pageSize < matching.length,
    total: matching.length,
  }
}
//#endregion

//#region Options
/** Branch options of the selects (the first eight branches). */
export const BRANCH_OPTIONS: FieldOption[] = SAMPLE_BRANCHES.slice(0, 8).map((branch) => ({ value: String(branch.branchId), label: branch.name }))

export const DEPARTMENT_OPTIONS: FieldOption[] = [
  { value: 'accounts', label: 'Accounts' },
  { value: 'audit', label: 'Audit' },
  { value: 'hr', label: 'Human Resources' },
  { value: 'it', label: 'Information Technology' },
  { value: 'operations', label: 'Operations', description: 'Branch operations and cash' },
  { value: 'legal', label: 'Legal', disabled: true },
]

export const EMPLOYMENT_TYPE_OPTIONS: FieldOption[] = [
  { value: 'permanent', label: 'Permanent' },
  { value: 'contract', label: 'Contract' },
  { value: 'intern', label: 'Intern' },
]

export const SHIFT_OPTIONS: FieldOption[] = [
  { value: 'morning', label: 'Morning' },
  { value: 'evening', label: 'Evening' },
  { value: 'night', label: 'Night', disabled: true },
]

export const BENEFIT_OPTIONS: FieldOption[] = [
  { value: 'medical', label: 'Medical Cover' },
  { value: 'pension', label: 'Pension Plan' },
  { value: 'transport', label: 'Transport Allowance' },
]

/** Grouped options of a dropdown (`isGrouped`): branches by region. */
export const GROUPED_BRANCH_OPTIONS: SelectOptionGroup[] = [
  { label: 'North Region', options: [{ id: 'n1', value: 'Springfield Branch 1' }, { id: 'n2', value: 'Riverside Branch 1' }] },
  { label: 'South Region', options: [{ id: 's1', value: 'Fairview Branch 1' }, { id: 's2', value: 'Georgetown Branch 1', disabled: true }] },
]

/** Options of the value-based select and the filter bar. */
export const STATUS_OPTIONS: FieldOption[] = STATUSES.map((status) => ({ value: status, label: status }))
//#endregion

//#region Form defaults
/** The empty values of the text and choice controls demo form. */
export const emptyTextControls = (): TextControlsFormValues => ({
  firstName: '',
  email: '',
  phone: '',
  zip: '',
  website: '',
  password: '',
  salary: undefined,
  discount: undefined,
  quantity: '',
  notes: '',
  branch: '',
  reportsTo: '',
  departments: [],
  employmentType: '',
  shift: 'morning',
  benefits: [],
  isActive: true,
  agreeToTerms: false,
  skills: ['Excel'],
  addressLine1: '',
  addressLine2: '',
})

/** The empty values of the pickers, files and editors demo form. */
export const emptyPickerControls = (): PickerControlsFormValues => ({
  joiningDate: '',
  meetingAt: null,
  startTime: '',
  payrollMonth: '',
  fiscalFrom: '',
  fiscalTo: '',
  periodFrom: '',
  periodTo: '',
  leavePeriod: { from: '', to: '' },
  brandColor: '#4f46e5',
  attachments: [],
  description: '',
  summary: '',
})
//#endregion

//#region Feedback
/** Sample API answers for the toast demo: on a real page these come from the service (`notify.result(pageTitle, result)`). */
export const SAMPLE_RESULTS = Object.freeze({
  saved: { statusCode: 200, statusMessage: 'Saved Successfully.' },
  deleted: { statusCode: 200, statusMessage: 'Deleted Successfully.' },
  refused: { statusCode: 400, statusMessage: 'Branch Code Already Exists.' },
  failed: { statusCode: 500, statusMessage: 'An Unexpected Error Occurred.' },
} as const)

export const STEPS = ['Branch Details', 'Address', 'Contacts', 'Review']
//#endregion

//#region Content
export const SAMPLE_RICH_TEXT = '<h2>Quarterly Review</h2><p>The <strong>Springfield</strong> branch closed the quarter <em>ahead</em> of plan.</p><ul><li>Vouchers approved on time</li><li>Two new accounts opened</li></ul><blockquote>Sample text only.</blockquote>'
export const SAMPLE_PLAIN_TEXT = 'A plain note saved before the editor existed.\nIt keeps its line breaks.'

export const SAMPLE_DIFF: DiffSegment[] = [
  { text: 'The branch opens at ', kind: 'same' },
  { text: '9:00 AM', kind: 'removed' },
  { text: '8:30 AM', kind: 'added' },
  { text: ' on weekdays and closes at 5:00 PM.', kind: 'same' },
]

export const SAMPLE_LETTERHEAD = ['Acme Sample Company', '100 Example Street, Springfield', 'Phone (555) 010-0100']

export const SAMPLE_CERTIFICATE_FIELDS: PrintableField[] = [
  { id: 'txtPrintEmployeeName', label: 'Employee Name', value: 'Alex Sample' },
  { id: 'txtPrintDesignation', label: 'Designation', value: 'Accountant' },
  { id: 'txtPrintBranch', label: 'Branch', value: 'Springfield Branch 1' },
  { id: 'txtPrintJoiningDate', label: 'Joining Date', value: '01/15/2024' },
  { id: 'txtPrintRemarks', label: 'Remarks', value: 'Sample record of the component library.\nNot a real employee.', wide: true },
]

export const SAMPLE_SIGNATURES: PrintableSignature[] = [
  { id: 'txtSignatureManager', label: 'Branch Manager', name: 'Jordan Example' },
  { id: 'txtSignatureHr', label: 'Human Resources' },
]

export const SAMPLE_LABELS: LabelSheetItem[] = SAMPLE_EMPLOYEES.slice(0, 6).map((employee) => ({ key: String(employee.employeeId), lines: [employee.name, employee.designation, employee.branchName, null] }))
//#endregion

//#region Charts and calendar
export const MONTHLY_EXPENSES: Datum[] = [
  { name: 'Jan', value: 4200 },
  { name: 'Feb', value: 3900 },
  { name: 'Mar', value: 5100 },
  { name: 'Apr', value: 4700 },
  { name: 'May', value: 5600 },
  { name: 'Jun', value: 6100 },
]

export const VOUCHERS_BY_STATUS: Datum[] = [
  { name: 'Draft', value: 42 },
  { name: 'Approved', value: 131 },
  { name: 'Rejected', value: 9 },
  { name: 'On Hold', value: 0 },
]

export const EMPLOYEES_BY_BRANCH: Datum[] = [
  { name: 'Springfield Branch', value: 34 },
  { name: 'Riverside Branch', value: 21 },
  { name: 'Fairview Branch', value: 18 },
  { name: 'Georgetown Branch', value: 12 },
]

export const NO_DATA: Datum[] = [
  { name: 'Q1', value: 0 },
  { name: 'Q2', value: 0 },
]

/** Sample events of the shown month: single days, a busy day and a three-day event. */
export const sampleCalendarEvents = (): CalendarEvent[] => {
  const first = formatIsoDate(currentMonth())
  const day = (offset: number) => shiftIsoDate(first, 0, offset)
  return [
    { id: 1, date: day(2), title: 'Branch Audit', tone: 'warning' },
    { id: 2, date: day(8), title: 'Payroll Run', tone: 'primary' },
    { id: 3, date: day(8), title: 'Board Meeting', tone: 'neutral' },
    { id: 4, date: day(8), title: 'Budget Review', tone: 'success' },
    { id: 5, date: day(14), title: 'Training', tone: 'success', span: 'start' },
    { id: 6, date: day(15), title: 'Training', tone: 'success', span: 'middle' },
    { id: 7, date: day(16), title: 'Training', tone: 'success', span: 'end' },
    { id: 8, date: day(22), title: 'System Downtime', tone: 'danger' },
  ]
}
//#endregion

//#region Workspace
export const SAMPLE_METRICS: MetricItem[] = [
  { id: 'Branches', label: 'Branches', value: '40', to: '/components' },
  { id: 'Employees', label: 'Employees', value: '1,284' },
  { id: 'OpenVouchers', label: 'Open Vouchers', value: '0', zero: true },
]

export const SAMPLE_ROWS: RowListItem[] = SAMPLE_EMPLOYEES.slice(0, 4).map((employee) => ({ id: String(employee.employeeId), primary: employee.name, secondary: employee.designation, badge: employee.branchName }))

export const SAMPLE_REGISTERS: RegisterRow[] = [
  { id: 'Vouchers', title: 'Payment Vouchers', icon: null, entries: SAMPLE_VOUCHERS.slice(0, 3).map((voucher) => ({ id: String(voucher.voucherId), primary: voucher.voucherNo, secondary: voucher.payee, to: '/components' })), emptyText: 'No recent vouchers.', viewAllPath: '/components' },
  { id: 'Receipts', title: 'Receipts', icon: null, entries: [], emptyText: 'No recent receipts.' },
  { id: 'Journals', title: 'Journals', icon: null, entries: [{ id: 'j1', primary: 'JV-20001', secondary: 'Month-end accrual' }], emptyText: 'No recent journals.' },
]
//#endregion

//#region Save
/** Stands in for the save call of a demo form: waits like an API and answers the sample "Saved Successfully." result. */
export async function saveSample(): Promise<{ statusCode: number; statusMessage: string }> {
  await wait(SAMPLE_LATENCY_MS * 2)
  return SAMPLE_RESULTS.saved
}
//#endregion
