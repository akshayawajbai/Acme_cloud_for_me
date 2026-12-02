# Phase Admin 07 Summary: Reply Ticket

- **Status:** Built and checked, waiting for the owner's acceptance. Not committed.
- **Built in:** the Administration service (on `admin_portal`; built first in Tickets, D-07.2, moved by D-07.6) and the `admin` app.
- **Out of order:** phases 03 to 06 were skipped on purpose by the owner (D-07.1).
- **Last update:** 2026-11-28 (moved to Administration, session values, AcMECloud rename: D-07.6 to D-07.8).

## What the phase delivers

| Page (admin) | Route | What it does | Rights (`Ticketing.ReplyTicket`) |
|---|---|---|---|
| Reply Ticket | `/reply-ticket` | the tickets of the head offices and branches, newest first, paged on the server, with Head Office and Status filters and search; View opens a ticket | View |
| Ticket Details | `/ticket-details` | the ticket and its replies; Complete / In Progress / Clarification; the reply form; Edit and Delete of the user's own posts while the ticket is not completed | View, Status, Reply, Edit, Delete |

- **API:** `/administration/api/v1/Ticket/*`, seven actions; the full contract is in `API.md`.
- **Database (`admin_portal`):** the existing `trouble_ticket` and `user_info`, used as they are; AcMECloud's `acme_` menu tables for the rights (ADR-016). Nothing in the existing tables was created or changed.
- **Rights:** the Admin role holds all; any other role needs the page and the activity on the User Rights page. Business Admin holds all five. Each action is checked on the server for the session user and role (D-07.7: from the token, not re-read from `user_info`).

## Legacy rules kept and the changes

- **Kept from the legacy page:**
  - a reply is a new row "Re: " + the ticket's subject, posted by the signed-in user;
  - only the poster edits or deletes (D-07.3), not on a completed ticket;
  - no mail and no attachments (D-07.4);
  - deleting a ticket leaves its replies.
- **Changed, by the owner's decision or for safety:**
  - paging and search on the server (D-07.5);
  - rights checked on the server;
  - texts shown as text (the legacy stored XSS cannot run);
  - an edit keeps the post's ticket and priority;
  - a reply's subject is cut to the column's 250 characters.

## Checks and results

- Build: 0 warnings, 0 errors. Tests: 1,729 passing, 0 failing (Administration API 43, Administration Application 38), after the move, the rename and the review fixes.
- `npm run check` passes in all four apps (the rename touched them all); the shared code is still identical in the four apps.
- Live API on the local `admin_portal`: 27 of 27 twice in Tickets, then 29 of 29 in Administration (adds: a token without a session user answers 401; a reply carries the token's user and codes). The checks include:
  - 54 tickets (42 Posted, 12 Completed);
  - a reply, an edit and a delete by the poster;
  - 403 for someone else's post;
  - 422 on a completed ticket;
  - 401 without a token;
  - 400 on invalid input.
- The table was dumped before and after each run: identical rows (58).
- Standards review and security review: run, and the findings fixed or put to the owner (`HISTORY.md`).
- **Not tested:** the pages in a browser through the gateway.

## Decisions

D-07.1 to D-07.8 in `DECISIONS.md` (D-07.6: only Auth, Administration and Masters use `admin_portal`; D-07.7: session values; D-07.8: the AcMECloud rename).

## Open

- **For the owner:** nine questions, O-07.1 to O-07.9 in `DECISIONS.md`:
  - AcMECloud's own queries;
  - the copied access check;
  - local time or UTC;
  - all head offices;
  - the Development connection values (ADR-013);
  - an edit racing a status change;
  - O-07.7: a user deactivated after sign-in keeps the token's values until it expires;
  - O-07.8: the poster check compares user ids only;
  - O-07.9: no portal claim in the token (for when the head office sign-in exists).
- **Legacy defects reported:** the broken `FetchTicketById`, and the orphan reply 26 of the deleted ticket 25 (`LOG.md` section 5).

## How to use it

1. Run the gateway (5200), the Auth API (5205) and the Administration API (5218, `dotnet run --project src/Services/Administration/AcMECloud.Administration.API --launch-profile https`). Sign in again after the update: the head office and branch codes are only in new tokens.
2. Run the `admin` app (`npm run dev`, 5202).
3. Sign in as a user whose role holds Reply Ticket, for example the Admin or `alex` (Business Admin).
4. Open Ticketing > Reply Ticket.
