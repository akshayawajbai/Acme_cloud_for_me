import type { RouteObject } from 'react-router-dom'
import { routeAccess } from '@app/routes/routeAccess'
import { TICKET_MENU_CODE, TICKET_PATHS } from '../utils/ticketUtils'

/** The Reply Ticket pages (inside the signed-in layout): the list and the details of a ticket (Ticketing.ReplyTicket View; the ticket id travels in the router state). */
export const replyTicketRoutes: RouteObject[] = [
  { path: TICKET_PATHS.list, handle: routeAccess(TICKET_MENU_CODE), lazy: async () => ({ Component: (await import('../pages/TicketListPage')).default }) },
  { path: TICKET_PATHS.details, handle: routeAccess(TICKET_MENU_CODE), lazy: async () => ({ Component: (await import('../pages/TicketDetailsPage')).default }) },
]
