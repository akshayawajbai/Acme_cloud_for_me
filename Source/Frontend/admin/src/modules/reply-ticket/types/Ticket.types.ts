import type { PageQuery } from '@app/api/unwrapEnvelope'

/** One post of a ticket thread (`Ticket/GetTickets`, `Ticket/GetTicketById`): a reply, and the base of a ticket. The texts are shown as text, never as HTML. */
export interface TicketReply {
  ticketId: number
  /** 0 for a ticket, the ticket's id for a reply. */
  repliedTicketId: number
  subject: string | null
  description: string | null
  userName: string | null
  /** The poster's user id: only the poster may edit or delete the post. */
  postedBy: number
  /** The posted date in the legacy format ("Nov 27 2026 10:30 AM"). */
  postedOn: string | null
}

/** One ticket with its replies (oldest first). */
export interface Ticket extends TicketReply {
  headOfficeCode: string | null
  branchOfficeCode: string | null
  /** 1 Posted, 2 Completed, 3 In Progress, 4 Clarification. */
  status: number
  statusName: string | null
  /** 1 High, 2 Medium, 3 Low. */
  priority: number
  priorityName: string | null
  completedOn: string | null
  replies: TicketReply[]
}

/** A head office of the filter (`Ticket/GetTicketHeadOffices`). */
export interface TicketHeadOffice {
  headOfficeCode: string
}

/** The query of `Ticket/GetTickets`: the page and search, and the filters (an empty filter does not filter). */
export interface TicketListQuery extends PageQuery {
  headOfficeCode?: string
  status?: number
}

/** The router state that opens the Ticket Details page. */
export interface TicketDetailsState {
  ticketId: number
}

/** The body of `Ticket/SaveReply`. */
export interface TicketReplyInput {
  ticketId: number
  description: string
}

/** The body of `Ticket/UpdateTicketStatus` (2 Completed, 3 In Progress, 4 Clarification). */
export interface TicketStatusInput {
  ticketId: number
  status: number
}

/** The body of `Ticket/UpdateTicket`: one's own post. */
export interface TicketUpdateInput {
  ticketId: number
  subject: string
  description: string
}

/** The reply form. */
export interface TicketReplyFormValues {
  description: string
}

/** The edit form of one's own post. */
export interface TicketEditFormValues {
  subject: string
  description: string
}
