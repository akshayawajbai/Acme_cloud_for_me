import { unwrapEnvelope, type ApiResponse, type ApiResult, type PagedResult } from '@app/api/unwrapEnvelope'
import { apiPath } from '@app/config/apiRoutes'
import { httpClient } from '@app/config/httpClient'
import type { Ticket, TicketHeadOffice, TicketListQuery, TicketReplyInput, TicketStatusInput, TicketUpdateInput } from '../types/Ticket.types'

const route = (action: string) => apiPath('administration', 'Ticket', action)

/** The calls of the Reply Ticket pages (Administration API, `Ticket`, menu `Ticketing.ReplyTicket`). Every method returns an `ApiResult` (rule F-11). */
export const ticketService = {
  /** One page of tickets, newest first, with their replies. */
  getTickets: async (query: TicketListQuery): Promise<ApiResult<PagedResult<Ticket>>> =>
    unwrapEnvelope(await httpClient.get<ApiResponse<PagedResult<Ticket>>>(route('GetTickets'), { params: query })),

  /** The head offices that have posted a ticket. */
  getHeadOffices: async (): Promise<ApiResult<TicketHeadOffice[]>> => unwrapEnvelope(await httpClient.get<ApiResponse<TicketHeadOffice[]>>(route('GetTicketHeadOffices'))),

  /** One ticket with its replies. */
  getTicketById: async (ticketId: number): Promise<ApiResult<Ticket>> =>
    unwrapEnvelope(await httpClient.get<ApiResponse<Ticket>>(route('GetTicketById'), { params: { ticketId } })),

  /** Replies to a ticket (the subject is set by the API). */
  saveReply: async (input: TicketReplyInput): Promise<ApiResult<null>> => unwrapEnvelope(await httpClient.post<ApiResponse<null>>(route('SaveReply'), input)),

  /** Sets a ticket to Completed, In Progress or Clarification. */
  updateStatus: async (input: TicketStatusInput): Promise<ApiResult<null>> => unwrapEnvelope(await httpClient.put<ApiResponse<null>>(route('UpdateTicketStatus'), input)),

  /** Edits one's own ticket or reply. */
  updateTicket: async (input: TicketUpdateInput): Promise<ApiResult<null>> => unwrapEnvelope(await httpClient.put<ApiResponse<null>>(route('UpdateTicket'), input)),

  /** Deletes one's own ticket or reply. */
  deleteTicket: async (ticketId: number): Promise<ApiResult<null>> => unwrapEnvelope(await httpClient.delete<ApiResponse<null>>(route('DeleteTicket'), { params: { ticketId } })),
}
