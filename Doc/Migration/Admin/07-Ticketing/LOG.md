# Phase Admin 07 Log: Reply Ticket

- **Built:** 2026-11-27, out of order (phases 03 to 06 skipped on purpose by the owner, D-07.1).
- **Source:** `AcMeERP/Module/TroubleTicket/TroubleTicketingView.aspx(.cs)`, `Bosco.Model/UIModel/TroubleTicket/TroubleTicketingSystem.cs`, `Bosco.SQL/TroubleTicket/TroubleTicketSQL.cs`.
- **Decisions:** `DECISIONS.md` (D-07.1 to D-07.5). **API contract:** `API.md`.

## 1. What was built

### Backend: Tickets service (`/tickets/api/v1`; every action needs a token)

- **Database:** the service now uses `admin_portal` (D-07.2): `ServiceExtension` registers `AcMECloudSsoDbContext`; `ConnString` points at `admin_portal` in every environment file; the Development file holds the local values of the Auth Development file (ADR-013).
- **`TicketController`:** `GetTickets`, `GetTicketHeadOffices`, `GetTicketById`, `SaveReply`, `UpdateTicketStatus`, `UpdateTicket`, `DeleteTicket` (`ApiActionName.Tickets`).
- **`TicketService`:** the legacy rules; each method checks its own right first.
- **`AccessRightService` / `AccessRightRepository`:** the server-side right check of the Auth service, copied into Tickets (services never reference each other): the caller re-read from `user_info` (401 when gone or inactive), role 1 passes, any other role needs the right of `Ticketing.ReplyTicket` in the `acme_` tables (403).
- **`TicketRepository`:** Dapper on `QueryText.cs` and `Params.Ticket`.
- **Validators:** `TicketListQueryDTOValidator` (includes the shared paging rules), `TicketIdDTOValidator`, `TicketReplyDTOValidator`, `TicketStatusDTOValidator`, `TicketUpdateDTOValidator`.
- **Messages:** `TicketsMessageCatalog.cs`; constants `TicketCodes`, `TicketColumnLengths` (Infrastructure), `TicketLimits` (Application).
- **Swagger:** `TicketsSwaggerOperationDocs`.
- **Removed:** the empty skeleton feature `Tickets` (controller, validator, service, repository, DTO, result).
- **Tests:** API 43 (controller, one class per validator, registration, Swagger text), Application 39 (access check, ticket service with a 500 test per method).

### Frontend: `admin` app, module `tickets`

- **`/reply-ticket` (Reply Ticket):** server-bound `DataTable` (F-14): Ticket No, Subject, Head Office, Branch Office, Posted By, Posted On, Priority, Status, Replies; filters Head Office and Status; debounced search; View (or a row click) opens the details.
- **`/ticket-details` (Ticket Details):** the ticket's facts and description; the status buttons Complete / In Progress / Clarification (right Status); the replies; Edit and Delete on the user's own posts while the ticket is not completed (rights Edit, Delete); the reply form (right Reply). The ticket id travels in the router state.
- Both routes are guarded with `routeAccess('Ticketing.ReplyTicket')`; the admin `nav.ts` fallback menu has the Reply Ticket entry, and `/ticket-details` keeps it highlighted.
- Subjects and texts are rendered as React text (never as HTML): the legacy stored XSS cannot run.

## 2. Existing objects used (`admin_portal`, never changed)

| Object | Kind | Use |
|---|---|---|
| `trouble_ticket` | table | SELECT (list, details, replies, state, head offices), INSERT (reply), UPDATE (edit, status), DELETE |
| `user_info` | table | SELECT (the caller: user, role, status, user name, head office and branch codes) |
| `acme_menu`, `acme_menu_right`, `acme_role_menu`, `acme_role_menu_right` | AcMECloud's own tables (ADR-016) | SELECT (the right check) |

Legacy statements copied unchanged into `QueryText.cs`: `TroubleTicket.Add`, `Update`, `UpdateStatus`, `Delete`. Kept for reference and not run: `TroubleTicket.FetchAll`, `FetchReplies` (replaced by the paged list and the one-query replies, D-07.5). AcMECloud's own derived queries: `TicketFetchPage`, `TicketCount`, `TicketFetchById`, `TicketFetchRepliesOfTickets`, `TicketFetchState`, `TicketHeadOfficeFetch`, and `CallerFetch` (the needed `user_info` columns, never the password; security review). No stored procedure.

## 3. Checks run and results

| Check | Result |
|---|---|
| `dotnet build AcMECloud.slnx --no-incremental` | 0 warnings, 0 errors |
| `dotnet test AcMECloud.slnx` | 1,728 passing, 0 failing (Tickets API 43, Tickets Application 39) |
| `npm run check` in `admin` | passes (tsc, ESLint 0 warnings, build) |
| Live API on the local `admin_portal` (temporary Tickets host on port 5299, test tokens of the Admin user 1 and the Business Admin user 2) | 27 of 27 pass, run twice (before and after the review fixes): see `HISTORY.md` |
| Data restored | `trouble_ticket` dumped before and after: identical, 58 rows |
| Search speed (`EXPLAIN ANALYZE` of the list search, leading-wildcard `LIKE`) | 0.17 ms on the 58 rows (a full scan; fine at this size, to watch as the table grows) |
| Standards review and security review | run; the findings and what was done with them are in `HISTORY.md` |
| Acceptance "the admin sees the same tickets and replies" | 54 tickets, 42 Posted and 12 Completed, newest first; the 3 replies of existing tickets are shown under them |
| Acceptance "a subject containing `<script>` is shown as text" | the API stores and returns it unchanged; the page renders it as text (React escapes it). Not checked in a browser |
| The pages in a browser through the gateway | **not run** (the gateway and the Tickets service of the owner's machine were not started for it) |

## 4. Differences from the legacy

- The list is paged, searched and filtered on the server (D-07.5) and has a status filter; the replies of a page are read in one query.
- Every action checks its right on the server (the legacy had none).
- Only the poster may edit or delete, also on the server (the legacy checked it only in the page); a completed ticket's posts cannot be changed (the legacy hid the buttons).
- An edit keeps the row's ticket and priority (the legacy passed the form values, which could turn a reply into a ticket).
- A reply's subject is cut to the 250-character column (the legacy save failed on a long subject).
- The status name of 3 is "In Progress" (the legacy query said "Inprogress"; the legacy page showed "In Progress").
- No mail and no attachments (D-07.4).

## 5. Reported to the owner (legacy defects, not changed in the database)

- `TroubleTicket.FetchTicketById` has a broken select list (`POSTED_BY POSTED_BY`).
- Deleting a ticket leaves its replies behind: reply 26 points to ticket 25, which no longer exists.
- `trouble_ticket` has only its primary key; the list filters on `REPLIED_TICKET_ID`, `HEAD_OFFICE_CODE` and `STATUS` without an index (fine for 58 rows; to watch as it grows).

## 6. Open questions for the owner

Six questions from the standards and security reviews, listed in `DECISIONS.md` under "Open" (O-07.1 to O-07.6): AcMECloud's own queries, the copied access check, local time or UTC, all head offices, the Development connection values (ADR-013), and the narrow edit / status race.

## 7. Moved to the Administration service; session values (2026-11-27, D-07.6, D-07.7)

- **Moved:** the whole Ticket feature (controller, five validators, `TicketService`, `AccessRightService`, `TicketRepository`, `AccessRightRepository`, models, `QueryText.cs`, `Params.cs`, messages, Swagger texts, `ApiActionName` constants, tests) moved from Tickets to Administration (`/administration/api/v1/Ticket/*`, Swagger group `Administration`). The Administration skeleton feature was removed; Tickets is back to its committed skeleton on `AcmeCloud_SDB`.
- **Databases:** Administration and Masters connect to `admin_portal` (`AcMECloudSsoDbContext`, every environment file). The Administration Development file holds the local values of the Auth file (ADR-013, O-07.5); the Masters files keep their placeholders. `tools/scaffold-db.ps1` now reads its `sdb` default from the Common API (Masters no longer names `AcmeCloud_SDB`).
- **Session values:** `Constant.SessionField` gains `HeadOfficeCode` and `BranchCode`, written into the token by Auth (sign-in, role switch) from `user_info`, read back by `UserContextData`. The access check uses the session user and role; `CallerFetch`, `CallerResult` and `GetCallerAsync` are removed. The role's right is still read from the `acme_` tables on every call. Open question O-07.7 (a user deactivated after sign-in).
- **Frontend:** `ticketService.ts` calls `apiPath('administration', 'Ticket', ...)`; nothing else changed.
- **Checks:**
  - Build 0 warnings, 0 errors; tests 1,727 passing (Administration API 43, Administration Application 38, Tickets API 5).
  - `npm run check` passes in `admin`.
  - Live, on a temporary Administration host (port 5299) on the local `admin_portal`: 29 of 29. The two new checks: a token without a session user answers 401, and a reply is stored with the user name and the head office and branch codes of the token (`alex|sessho|sessbr`, values that are not in `user_info`).
  - `trouble_ticket` rows are identical to the snapshot (58); ticket 58's status was put back after the status test.
