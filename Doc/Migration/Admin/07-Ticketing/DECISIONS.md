# Phase Admin 07 Decisions: questions asked and the owner's answers

Every question asked of the owner while this phase was worked on, with the answer in the owner's words (quoted as written) and what it changed. Newest first. Format: `Doc/Migration/README.md`, "The phase records".

## Answered

### D-07.8 · 2026-11-27 · Rename AcmeCloud to AcMECloud
- **Request:** "next is the name need to change AcMECloud like this you need to change the name in all the place"
- **Question:** "Rename 'AcmeCloud' to 'AcMECloud': how far should it go?" Options: everywhere, full rename (recommended; projects, folders, namespaces, the solution file, documents, frontend titles; the existing database names stay as the databases are named); display name only; code and docs, not database names.
- **Answer:** "Everywhere, full rename (Recommended)"
- **Changed:** "AcmeCloud" becomes "AcMECloud" in every project, folder, namespace, class name, solution file, setting, script, document and frontend text, and "Acme Cloud" becomes "AcMECloud" in the text. The database names `AcmeCloud_SDB` and `AcmeCloud_AuditLog` stay as they are: they name existing databases (ADR-007).

### D-07.7 · 2026-11-27 · Session values instead of re-reading the user
- **Request:** "on the auth can you use the api you want to user the session value can be used"
- **Question:** "'On the Auth, use the session value': what do you mean? Today each Tickets call re-reads the signed-in user from user_info (USER_ID, ROLE_ID, head office, branch) before checking the rights." Options: use the token's session values (recommended); call the Auth API for the check; both.
- **Answer:** "Use the token's session values (Recommended)"
- **Changed:**
  - The Reply Ticket access check takes the user id, role, user name, head office code and branch code from the session (`UserContextData`, from the token). `CallerFetch` and its result class are removed: `user_info` is no longer read on each call.
  - Auth writes two new session values into the token, `HeadOfficeCode` and `BranchCode` (from `user_info`), at sign-in and on a role switch; `UserContextData` reads them back.
  - The role's right is still read from the `acme_` menu tables on every call, so a rights change applies at once.
  - Consequence: a user deactivated, or given another role, after signing in keeps the token's values until it expires (recorded as O-07.7).

### D-07.6 · 2026-11-27 · Only Auth, Administration and Masters use admin_portal
- **Request:** "Auth, Administration, Masters user only thiy three serive alone for the admin_portal database what evey you have on that in other serive you need to more into this serive inside itself mostly all the things comes under the Administration can you check and do this process on the decument level and also you can implement on the code level also"
- **Question:** "Only Auth, Administration and Masters use admin_portal, and Reply Ticket moves from Tickets into Administration. What happens to the databases of Administration and Masters?" Options: both switch to admin_portal (recommended); both databases in each.
- **Answer:** "Both switch to admin_portal (Recommended)"
- **Changed (replaces the service part of D-07.2):**
  - Administration and Masters connect to `admin_portal` (`AcMECloudSsoDbContext`). Tickets goes back to its empty skeleton on `AcmeCloud_SDB`.
  - Reply Ticket moves from Tickets to Administration: `/administration/api/v1/Ticket/*`, the same seven actions and rights.
  - The admin pages planned in Office, Reports and Tools (phases 03, 04, 05, 08, 09, 10) are now planned in Administration. The changes are in `ANALYSIS.md` and `SERVICES.md`, and in the target line of each `PHASE.md`.
  - ADR-018. This settles the open part of ADR-010 (D1).

### D-07.5 · 2026-11-27 · Server paging of the ticket list
- **Question:** "The ticket list: the legacy loads all tickets and pages them in the browser (54 tickets today). May the list be paged on the server (the phase document asks for your permission)?" Options: page on the server (recommended), load all tickets.
- **Answer:** "Yes, page on the server (Recommended)"
- **Changed:**
  - `Ticket/GetTickets` is paged on the server, with search and the head office / status filters (backend 0.28, paging in the repository allowed by the owner).
  - The replies of a page are read in one query, not one query per ticket.

### D-07.4 · 2026-11-27 · Mail and attachments
- **Question:** "Mail and attachments: the legacy never actually sent the reply mail (a bug), and stored only an attachment's file name (0 of the 58 rows have one). What should the new page do?"
- **Options:**
  - No mail, no attachments (recommended)
  - Mail on reply, no attachments
  - Mail and real attachments
- **Answer:** "No mail, no attachments (Recommended)"
- **Changed:**
  - No mail is sent on a reply.
  - There is no attachment feature: ATTACH_FILE_NAME and PHYSICAL_FILE_NAME are written empty, as the legacy did.

### D-07.3 · 2026-11-27 · Editing and deleting other people's tickets
- **Question:** "May the admin edit or delete tickets and replies posted by head offices and branches?" Options: no, the legacy rule (recommended); yes, any ticket.
- **Answer:** "No, legacy rule (Recommended)"
- **Changed:**
  - Only the poster (POSTED_BY = the signed-in user) may edit or delete a ticket or reply; for the admin, that means the admin's own replies. Anything else answers 403.
  - A completed ticket cannot be edited or deleted, as in the legacy page.

### D-07.2 · 2026-11-27 · The service and its database
- **Question:** "Phase 07 (Ticketing): the tickets (trouble_ticket) and the rights tables are in admin_portal, but the Tickets service is set up for AcmeCloud_SDB. Where should Reply Ticket be built?" Options: the Tickets service with admin_portal (recommended); the Auth service.
- **Answer:** "Tickets service + admin_portal (Recommended)"
- **Changed:**
  - The Tickets service connects to `admin_portal` (ConnString), not `AcmeCloud_SDB`.
  - It checks the role's rights in the `acme_` tables (ADR-016) the way Auth does.
  - This settles the ADR-010 open item for Tickets.

### D-07.1 · 2026-11-27 · Implement this phase now
- **Request:** "now i would like to implemt the 07 phase before i have skipped some of the pahse inbetween so dont worry about that can you implemet that phase"
- **Changed:** phase 07 is built before phases 03 to 06, which are skipped on purpose.

## Open (asked, not answered yet)

Raised on 2026-11-27 by the standards and security reviews of the built phase; the code keeps the choice described until the owner answers.

- **O-07.1 · AcMECloud's own queries.** Besides the legacy statements, the Tickets service runs its own queries on the existing tables: the paged list and count, the ticket by id (the legacy one is broken), the replies of several tickets at once, the state of one post (`TicketFetchState`), the head offices of the filter (`TicketHeadOfficeFetch`); the caller query `CallerFetch` was removed by D-07.7. May they stay? Today: yes, they are used.
- **O-07.2 · The access check is copied.** The right check of the Auth service (Admin bypass, `MenuRightCheckByRole`) is copied into Administration (first Tickets), because services never reference each other. Move it to a shared project, or keep one copy per service? Today: a copy; a rule change must be made in both. (Since D-07.7 the Administration copy takes the user from the session; Auth still re-reads `user_info`.)
- **O-07.3 · Local time or UTC.** A reply and an edit write `POSTED_DATE` and `COMPLETED_DATE` in the server's local time, as the legacy did and as the existing rows hold; the backend standard says UTC. Today: local time, to match the existing data.
- **O-07.4 · All head offices.** The Reply Ticket page shows and changes the tickets of every head office (as the legacy admin page). Confirm, or limit it to the user's own head office? Today: all.
- **O-07.5 · The Development file of the service (ADR-013).** The Administration Development file (first the Tickets one, now back to its placeholders) holds the local `root` connection, like the Auth file. Keep it in git, or move both to user secrets with a least-privilege account? Today: kept, not committed.
- **O-07.8 · The poster check compares user ids only (2026-11-28, security review).** Only the poster may edit or delete (D-07.3), checked as `POSTED_BY = the session UserId`, as the legacy page did. If a head office or branch user can have the same id as an admin user, the admin could change that post. Can the two id sets collide? If yes, also match the row's `USER_NAME` and `HEAD_OFFICE_CODE`, or allow it on replies only. Today: the id only (the legacy rule).
- **O-07.9 · No portal in the token (2026-11-28, security review).** The token has no portal claim, and role 1 passes every Administration right. Today only admin-portal tokens are issued, so nothing is exposed. When the Head Office / Branch Office sign-in is rebuilt, add a portal claim and refuse non-admin tokens before the Admin bypass? Today: not needed yet.
- **O-07.7 · Session values and deactivated users (2026-11-27, from D-07.7).** The Administration endpoints trust the token's user and role until it expires (`JWTSetting:AccessTokenMinutes`). A user deactivated or moved to another role keeps the old values until then. Accept, shorten the token lifetime, or keep one `user_info` status check per call? Today: accepted (the owner's choice D-07.7).
- **O-07.6 · Edit or delete during a status change.** The poster and completed checks run just before the write, and the legacy statements write by `TICKET_ID` only. A ticket completed in the same instant could still be changed once. Accept? Today: accepted (the statements are the legacy ones, unchanged).
