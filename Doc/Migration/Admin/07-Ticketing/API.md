# Phase Admin 07: API contract (Reply Ticket)

Backend of phase 07, in the **Administration** service on `admin_portal` (built first in Tickets, D-07.2; moved to Administration by D-07.6). This is the contract the `admin` app codes against.

## Common rules

- **Base URL:** `https://localhost:5200/administration/api/v1/Ticket/{Action}` in Development (gateway prefix `administration`, ADR-015). JSON is camelCase.
- **Token:** every action needs `Authorization: Bearer <token>`. No action is anonymous.
- **Envelope:** every answer is a `ResultArgs`: `{ statusCode, statusMessage, resultData, errors[], traceId, timestamp }`. Show `statusMessage` unchanged in the toast (F-11).
- **Query parameters** are only on GET and DELETE. The body is only on POST and PUT.

### Answers every action can give

| HTTP | statusMessage | When |
|---|---|---|
| 400 | `Invalid Request.` with `errors[]` of `{ field, message }` | The validator refused the input (messages per action below). |
| 401 | `Unauthorized Access.` | No valid token, or no session user in it. The user is not read again from `user_info` (D-07.7): a user deactivated after sign-in keeps access until the token expires. |
| 403 | `You Do Not Have Permission To Perform This Action.` | The caller's role does not hold the right of the action. |
| 500 | `An Internal Server Error Occurred.` | An unexpected failure, logged, with a `traceId`. |

### Rights

Menu code `Ticketing.ReplyTicket` in AcMECloud's menu tables (ADR-016), checked on every call for the **session role** (the token's RoleId, D-07.7): `View` needs the page at Read Only or Read/Write; `Reply`, `Status`, `Edit`, `Delete` need the page at Read/Write and the activity. Role 1 (Admin) passes every check.

| Action | Right |
|---|---|
| `GetTickets`, `GetTicketHeadOffices`, `GetTicketById` | View |
| `SaveReply` | Reply |
| `UpdateTicketStatus` | Status |
| `UpdateTicket` | Edit (and only the poster, D-07.3) |
| `DeleteTicket` | Delete (and only the poster, D-07.3) |

## Objects

**Ticket** (`resultData` of `GetTicketById`, items of `GetTickets`):

| Field | Type | Notes |
|---|---|---|
| `ticketId` | number | `TICKET_ID` |
| `repliedTicketId` | number | 0 for a ticket |
| `subject`, `description` | string | stored and returned as plain text; show as text, never as HTML |
| `userName` | string | the poster's user name |
| `postedBy` | number | the poster's `USER_ID` |
| `postedOn`, `completedOn` | string | legacy format, for example `Nov 27 2026 10:30 AM` |
| `headOfficeCode`, `branchOfficeCode` | string | |
| `status`, `statusName` | number, string | 1 Posted, 2 Completed, 3 In Progress, 4 Clarification |
| `priority`, `priorityName` | number, string | 1 High, 2 Medium, 3 Low |
| `replies` | Reply[] | oldest first |

**Reply:** `ticketId`, `repliedTicketId`, `subject`, `description`, `userName`, `postedBy`, `postedOn`.

## Actions

### GET `GetTickets`
- **Query:** `pageNumber` (≥ 1, default 1), `pageSize` (1 to 100, default 10), `search` (≤ 100; subject, description, user name, branch office, or the exact ticket number), `headOfficeCode` (≤ 7), `branchOfficeCode` (≤ 14), `status` (1 to 4). An empty filter does not filter. `sortBy` is accepted but ignored: the list is always newest first, as the legacy.
- **200:** `Data Retrieved Successfully.` with `{ items: Ticket[], totalCount, pageNumber, pageSize, totalPages }`; the replies of the page come in one query.
- **400:** `Page Size Is Out Of Range.`, `Head Office Is Not Valid.`, `Branch Office Is Not Valid.`, `Status Is Not Valid.` and the shared paging messages.

### GET `GetTicketHeadOffices`
- **200:** `[{ headOfficeCode }]`, the head offices that have posted a ticket, in order.

### GET `GetTicketById`
- **Query:** `ticketId` (> 0, else 400 `Ticket Is Not Valid.`).
- **200:** the Ticket with its replies. **404:** `Ticket Not Found.` (also for the id of a reply).

### POST `SaveReply`
- **Body:** `{ ticketId, description }`; description required, ≤ 1000 (`Description Is Required.`, `Description Must Be At Most 1000 Characters.`).
- **201:** `Saved Successfully.` The reply is a new row: subject `Re: ` + the ticket's subject (cut to 250), the trimmed text, priority High, status 0, posted now by the signed-in user with the head office and branch codes of the session (D-07.7). Allowed whatever the ticket's status (legacy). No mail (D-07.4).
- **404:** `Ticket Not Found.` (unknown, or the id of a reply).

### PUT `UpdateTicketStatus`
- **Body:** `{ ticketId, status }`; status 2, 3 or 4 (`Status Is Not Valid.`).
- **200:** `Status Updated Successfully.` **404:** `Ticket Not Found.` (unknown, or a reply).

### PUT `UpdateTicket`
- **Body:** `{ ticketId, subject, description }`; subject required, ≤ 250; description required, ≤ 1000.
- **200:** `Updated Successfully.` The row keeps its ticket and priority; the dates become now (legacy).
- **403:** `Only The User Who Posted It Can Change It.` **422:** `A Completed Ticket Cannot Be Changed.` **404:** `Ticket Not Found.`

### DELETE `DeleteTicket`
- **Query:** `ticketId` (> 0).
- **200:** `Deleted Successfully.` Deletes the row only (a ticket's replies stay, legacy).
- **403**, **422**, **404:** as `UpdateTicket`.
