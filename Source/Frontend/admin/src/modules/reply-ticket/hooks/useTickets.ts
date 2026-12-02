import { keepPreviousData, useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import type { ApiResult } from '@app/api/unwrapEnvelope'
import { ticketService } from '../services/ticketService'
import type { TicketListQuery, TicketReplyInput, TicketStatusInput, TicketUpdateInput } from '../types/Ticket.types'

/** The query keys of the module. */
export const ticketKeys = {
  all: ['tickets'] as const,
  list: (query: TicketListQuery) => [...ticketKeys.all, 'list', query] as const,
  detail: (ticketId: number) => [...ticketKeys.all, 'detail', ticketId] as const,
  headOffices: () => [...ticketKeys.all, 'headOffices'] as const,
}

/** One page of tickets; the previous page stays on screen while the next one loads. */
export const useTickets = (query: TicketListQuery) =>
  useQuery({ queryKey: ticketKeys.list(query), queryFn: () => ticketService.getTickets(query), placeholderData: keepPreviousData, select: (result) => result.data })

/** The head offices of the filter. */
export const useTicketHeadOffices = () => useQuery({ queryKey: ticketKeys.headOffices(), queryFn: ticketService.getHeadOffices, select: (result) => result.data })

/** One ticket with its replies; not fetched without an id. */
export const useTicket = (ticketId: number | undefined) =>
  useQuery({ queryKey: ticketKeys.detail(ticketId ?? 0), queryFn: () => ticketService.getTicketById(ticketId ?? 0), enabled: ticketId !== undefined, select: (result) => result.data })

/** Calls a ticket action and then reloads the tickets. */
const useTicketMutation = <TInput>(action: (input: TInput) => Promise<ApiResult<null>>) => {
  const queryClient = useQueryClient()
  return useMutation({ mutationFn: action, onSuccess: () => queryClient.invalidateQueries({ queryKey: ticketKeys.all }) })
}

/** Replies to a ticket. */
export const useSaveReply = () => useTicketMutation((input: TicketReplyInput) => ticketService.saveReply(input))

/** Changes the status of a ticket. */
export const useUpdateTicketStatus = () => useTicketMutation((input: TicketStatusInput) => ticketService.updateStatus(input))

/** Edits one's own post. */
export const useUpdateTicket = () => useTicketMutation((input: TicketUpdateInput) => ticketService.updateTicket(input))

/** Deletes one's own post. */
export const useDeleteTicket = () => useTicketMutation((ticketId: number) => ticketService.deleteTicket(ticketId))
