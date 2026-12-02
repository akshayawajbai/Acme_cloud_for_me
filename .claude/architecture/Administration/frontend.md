# Administration Service - Frontend

> **Scope:** Which of the four apps (sso-login, admin, head-office, branch-office) call the Administration API (gateway prefix /administration; the Reply Ticket pages of phase Admin 07), with what modules, pages, routes and services. Read it before building a screen that calls Administration; update it in the same change.

The notes of **this one service** on the frontend side. The four apps, their shared code and the rules are `.claude/architecture/Platform/frontend.md` and `.claude/skills/frontend-standards/SKILL.md`; there is no app per service: any app may call this API.

## 1. Identity

| Item | Value |
|---|---|
| `API_PREFIX` key | `administration` in `src/app/config/apiRoutes.ts` (shared by the four apps, rule F-15): `apiPath('administration', '{Controller}', '{Action}')` -> `/administration/api/v1/{Controller}/{Action}` |
| Apps that call it | `admin` (Reply Ticket, phase Admin 07) |

## 2. What the apps contain for this service

### `admin`: module `reply-ticket` (phase Admin 07, Reply Ticket)

`src/modules/reply-ticket` (F-1 layout): `services/ticketService.ts` (`apiPath('administration', 'Ticket', action)`, every method returns an `ApiResult`), `hooks/useTickets.ts` (TanStack Query: `useTickets`, `useTicketHeadOffices`, `useTicket`, and the mutations `useSaveReply`, `useUpdateTicketStatus`, `useUpdateTicket`, `useDeleteTicket`), `types/Ticket.types.ts`, `utils/ticketUtils.ts` (`TICKET_MENU_CODE`, `TICKET_PATHS`, the status values and options, badge tones, the query and router-state helpers, `canChangePost`), `validators/Ticket.validator.ts` (zod schemas of the reply and the edit, mirroring the API's limits), `routes/index.tsx`, `pages/`.

| Page | Route | Actions called (`Ticket/...`) | What it shows |
|---|---|---|---|
| Reply Ticket (`TicketListPage`) | `/reply-ticket` | `GetTickets`, `GetTicketHeadOffices` | server-bound `DataTable` (F-14): Ticket No, Subject, Head Office, Branch Office, Posted By, Posted On, Priority, Status, Replies; filters Head Office and Status; debounced search; View (or a row click) opens the details |
| Ticket Details (`TicketDetailsPage`) | `/ticket-details` (the ticket id travels in the router state) | `GetTicketById`, `SaveReply`, `UpdateTicketStatus`, `UpdateTicket`, `DeleteTicket` | the ticket's facts and description; the status buttons Complete / In Progress / Clarification (right `Status`); the replies; Edit and Delete on the user's own posts while the ticket is not completed (rights `Edit`, `Delete`); the reply form (right `Reply`) |

- Both routes carry `handle: routeAccess('Ticketing.ReplyTicket')` (View); the buttons are hidden with `useHasRight(TICKET_MENU_CODE, ...)`, which only hides: the API checks every right.
- The admin `nav.ts` fallback menu has the Reply Ticket entry (section Ticketing, right `Ticketing.ReplyTicket` / `View`), and `NAV_ACTIVE_FOR` keeps it highlighted on `/ticket-details`; the session menu (`acme_menu`) already held the page (ADR-016). The admin `routes/index.tsx` spreads `ticketsRoutes`. Both are per-app files (`../Platform/frontend.md` "What differs between the apps"); no shared code (F-15) changed.
- Subjects and texts are rendered as React text, never as HTML, so the legacy stored XSS cannot run.

`sso-login`, `head-office` and `branch-office` do not call this service.

## 3. Open items

- Which further screens of this service each app shows is decided with their phases; whether `head-office` and `branch-office` get ticket screens (post a ticket, follow its replies) is for their own projects.
- The Reply Ticket pages pass `npm run check` and the API was checked live, but the pages were **not run in a browser through the gateway** (`Doc/Migration/Admin/07-Ticketing/LOG.md` section 3). The live API check of that log ran on a temporary Tickets host, before the move to this service (ADR-018); the `/administration` route has not been run through the gateway yet.
- The `admin` screens Users, User Roles, User Rights and My Profile call the **Auth** API, not this one (ADR-012; `../Auth/frontend.md`).

## 4. Keep this note current

Update it in the same change as the code of a screen that calls this service, **and** `../Platform/api-usage.md` (the row of Administration).
