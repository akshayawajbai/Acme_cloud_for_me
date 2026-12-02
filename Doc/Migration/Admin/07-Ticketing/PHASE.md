# Phase 07: Admin Ticketing (Reply Ticket)

- **Status:** In progress (2026-11-27; phases 03 to 06 skipped on purpose by the owner, D-07.1)
- **Owner:** {owner}

## 1. Source (legacy)

| Legacy project | Page / screen | Path in the legacy source | Notes |
|---|---|---|---|
| AcMeERP | Reply Ticket | `AcMeERP/Module/TroubleTicket/TroubleTicketingView.aspx(.cs)` | Ticket cards: ID, Subject, Posted On, Description, Priority, Status, User, replies. The admin can Reply and set Completed / In Progress / Clarification. Posting new tickets is hidden for the admin |
| Bosco.Model | `TroubleTicketingSystem` | `Bosco.Model/UIModel/TroubleTicket/TroubleTicketingSystem.cs` | |
| Bosco.SQL | `TroubleTicket.FetchAll`, `FetchReplies`, `FetchTicketById`, `Add`, `Update`, `UpdateStatus`, `Delete` | `Bosco.SQL/TroubleTicket/TroubleTicketSQL.cs` | No stored procedures |

## 2. Target

| Service | Frontend app | Module / pages |
|---|---|---|
| `Administration` (built first in `Tickets`, moved (owner decision D-07.6, 2026-11-27: only Auth, Administration and Masters use `admin_portal`)) | `admin` | `tickets`: Ticket List, Ticket Details (thread and reply) |

## 3. Existing database objects (used as they are, never changed)

| Database (legacy) | Kind | Exact name | Operations |
|---|---|---|---|
| admin_portal | table | `trouble_ticket` | SELECT (REPLIED_TICKET_ID = 0 for tickets; replies by REPLIED_TICKET_ID), INSERT (reply = new row with REPLIED_TICKET_ID), UPDATE STATUS (2 Completed, 3 In Progress, 4 Clarification) |
| admin_portal | table | `user_info` | SELECT (admin email, ROLE_ID = 1) if mail is enabled |

## 4. Endpoints and pages to build

| Endpoint or page | What it does | Who may use it | Differs from legacy? |
|---|---|---|---|
| Ticket list (filter by HO, branch, status) | | `TroubleTicket/TrackTicket` (menu), `TroubleTicket/ViewTicket` | **yes:** server paging (owner to allow); replies loaded with the ticket, not one query per ticket; rights checked (legacy had none) |
| Ticket details with replies | | same | no |
| Reply | Subject = reply prefix + subject (locked), description required | same | **yes:** subject and description stored as text and shown encoded (legacy stored XSS) |
| Status change | Completed / In Progress / Clarification | `TroubleTicket/ChangeTicketStatus` | no |
| Modify / delete a ticket or reply | Legacy: only the poster may edit or delete (checked against USER_ID); the rights sheet gives the admin Modify and Delete | `TroubleTicket/TicketEdit`, `TicketDelete` | owner: may the admin edit or delete tickets posted by head offices and branches? (legacy: no) |

Decisions for the owner:

- Mail: the legacy never sent it because of a bug. Enable it (reply → the poster) or keep it off?
- Attachments: the legacy stored only the file name. Drop them, or build a real upload into the Tickets file folder?

## 5. Out of scope

- Posting, editing and deleting tickets by head offices and branches (their portal phases).

## 6. Acceptance checks

- [ ] The admin sees the same tickets and replies as the legacy page and can reply and change status.
- [ ] A subject containing `<script>` is shown as text.
- [ ] Build 0 warnings, tests, `npm run check` in `admin`.
