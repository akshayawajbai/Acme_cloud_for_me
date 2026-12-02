import type { TableState } from '@app/components/dataTable'
import type { SelectOption } from '@app/components/formControls'
import type { BadgeTone } from '@app/components/ui'
import { emptyToUndefined, toPositiveInt } from '@app/utilities/valueConvert'
import type { Ticket, TicketDetailsState, TicketHeadOffice, TicketListQuery, TicketReply } from '../types/Ticket.types'

/** The menu page of the tickets (`acme_menu`), whose rights (View, Reply, Status, Edit, Delete) decide the buttons shown. */
export const TICKET_MENU_CODE = 'Ticketing.ReplyTicket'

/** The routes of the module (rule F-22). */
export const TICKET_PATHS = Object.freeze({
  list: '/reply-ticket',
  details: '/ticket-details',
} as const)

/** `trouble_ticket.STATUS`. */
export const TICKET_STATUS = Object.freeze({ posted: 1, completed: 2, inProgress: 3, clarification: 4 } as const)

/** The status filter of the list. */
export const TICKET_STATUS_OPTIONS: SelectOption[] = [
  { id: TICKET_STATUS.posted, value: 'Posted' },
  { id: TICKET_STATUS.inProgress, value: 'In Progress' },
  { id: TICKET_STATUS.clarification, value: 'Clarification' },
  { id: TICKET_STATUS.completed, value: 'Completed' },
]

/** The status buttons of the details page (legacy Complete, In Progress, Clarification). */
export const TICKET_STATUS_ACTIONS = [
  { status: TICKET_STATUS.completed, id: 'btnCompleteTicket', label: 'Complete' },
  { status: TICKET_STATUS.inProgress, id: 'btnInProgressTicket', label: 'In Progress' },
  { status: TICKET_STATUS.clarification, id: 'btnClarificationTicket', label: 'Clarification' },
] as const

/** The badge colour of a status. */
export const statusTone = (status: number): BadgeTone =>
  status === TICKET_STATUS.completed ? 'success' : status === TICKET_STATUS.inProgress ? 'info' : status === TICKET_STATUS.clarification ? 'warning' : 'neutral'

/** The badge colour of a priority (1 High, 2 Medium, 3 Low). */
export const priorityTone = (priority: number): BadgeTone => (priority === 1 ? 'danger' : priority === 2 ? 'warning' : 'neutral')

/** The head office filter options. */
export const toHeadOfficeOptions = (offices: readonly TicketHeadOffice[]): SelectOption[] => offices.map((office) => ({ id: office.headOfficeCode, value: office.headOfficeCode }))

/** The query of `Ticket/GetTickets` from the table state and the filters (the list is always newest first, as the legacy). */
export const toTicketQuery = (state: TableState, headOfficeCode: string | undefined, status: string | undefined): TicketListQuery => ({
  pageNumber: state.pageIndex + 1,
  pageSize: state.pageSize,
  search: emptyToUndefined(state.search),
  headOfficeCode: emptyToUndefined(headOfficeCode),
  status: toPositiveInt(status),
})

/** The router state that opens the details of a ticket. */
export const toDetailsState = (row: Pick<Ticket, 'ticketId'>): TicketDetailsState => ({ ticketId: row.ticketId })

/** The ticket id of the details page's router state, or `undefined` when the state is missing or not one of ours. */
export const detailsTicketId = (state: unknown): number | undefined => {
  const ticketId = (state as Partial<TicketDetailsState> | null)?.ticketId
  return typeof ticketId === 'number' && ticketId > 0 ? ticketId : undefined
}

/** Whether the signed-in user may change a post: only its poster, and not when the ticket is completed (legacy rule, D-07.3; the API checks it again). */
export const canChangePost = (post: TicketReply, ticket: Ticket, userId: number | undefined): boolean =>
  userId !== undefined && post.postedBy === userId && ticket.status !== TICKET_STATUS.completed
