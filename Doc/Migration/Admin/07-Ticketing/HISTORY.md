# Phase Admin 07 History: every change, newest first

One entry per change: what changed, why (the owner's request or the decision, see `DECISIONS.md`), and the checks run. Format: `Doc/Migration/README.md`, "The phase records".

## 2026-11-28 · One-sub-module rule for the frontend module folders (ADR-019)
- **Request:** "if a main manu has only one sub manu on that time we have directly the submenu if the main manu have more that one submenu on that time the folder sctracure can be create and maintaind ... and also on all the fronted serive also add the skill file also".
- **Frontend:** `admin` `ticketing/reply-ticket` moved to `reply-ticket` (Ticketing has one sub module in `acme_menu`); the empty `ticketing` folder was removed; the router imports `@modules/reply-ticket`. `user/` stays (User has three sub modules). `head-office`, `branch-office` and `sso-login` have no menu module with sub modules: unchanged.
- **Standards:** F-1 (count the sub modules in the menu table, built or not; a second sub module moves the first one into the module folder in the same change), `.claude/rules/frontend.md`, ADR-019, `Platform/frontend.md` and the Administration and Tickets frontend notes, `SERVICES.md` section 8.
- **Checks:** `npm run check` passes in `admin`.

## 2026-11-28 · Frontend modules follow the menu, Module > Sub Module (ADR-019)
- **Request:** "D:\Projects\GitHub_Projects\AcmeCloud_SRC_PATH\Source\Frontend\admin\src\modules in this place some more change need to take place ... it need manu modult folder inside that sub module like this we have to maintain you can inclde on the skill file as well ... and also on the other fronted service also". Not a phase 07 change; recorded here because phase 07 is open.
- **Frontend:**
  - `admin`: `users`, `user-roles`, `user-rights` -> `user/users`, `user/user-roles`, `user/user-rights`; `tickets` -> `ticketing/reply-ticket` (export `replyTicketRoutes`); `dashboard` -> `home` (export `homeRoutes`).
  - `head-office` and `branch-office`: `dashboard` -> `home`.
  - `sso-login` is unchanged: it has no menu page.
  - `authentication`, `sso`, `account` and `component-library` stay at one level (outside the menu).
  - Only the routers' imports changed; no shared file changed.
- **Standards:** frontend-standards F-1 rewritten (folder names from the menu code; the module folder holds only sub modules; no import between sibling sub modules), its region review command reaches two levels; `.claude/rules/frontend.md`; ADR-019. Notes: `Platform/frontend.md` and the service frontend notes.
- **Checks:** `npm run check` passes in `admin`, `head-office` and `branch-office`.

## 2026-11-28 · Standards and security reviews of the move, fixes
- **Request:** "yes do 1 to 3 now" (the reviews, the browser test, the outdated security notes); then "the testing is not needed", so the browser test was dropped.
- **Standards review, fixed:**
  - the validators take their limits from `TicketLimits` (new `*MaxLength` constants);
  - two Auth tests check that the code exchange and the role switch write the head office and branch codes into the token;
  - stale comments: "gateway /tickets", and the database note path in `QueryText.cs` / `StoredProcedure.cs`;
  - the total and the page are read in one round trip (`QueryText.TicketCountAndPage`, `QueryMultipleAsync`);
  - the new `TicketPostResult` base holds the shared post columns of `TicketReplyResult` and `TicketStateResult`;
  - `RoleId` moved to `Params.Menu`;
  - the two new `SessionField` constants have XML comments. The six older ones still have none: the existing pattern, left as it is.
- **Security review:** no change needed now. O-07.5 (the Development connection) is already open. New questions: O-07.8 (the poster check compares ids only) and O-07.9 (no portal claim in the token). The edit clearing the attachment fields follows D-07.4.
- **Notes:** the password scheme is marked settled (ADR-011) in `security-review/SKILL.md` and `.claude/rules/security.md`; the test counts and the `TicketCountAndPage` row were updated.
- **Checks:**
  - Build 0 warnings, 0 errors. Tests 1,729 passing (Auth Application 188).
  - Not run: the live API check after the one-round-trip change, and the browser test (both dropped at the owner's request).

## 2026-11-28 · Moved to Administration; session values; AcMECloud rename
- **Request:** "on the auth can you use the api you want to user the session value can be used and next is the name need to change AcMECloud like this you need to change the name in all the place and next is some of the change need to take place on this file ... ANALYSIS.md Auth, Administration, Masters user only thiy three serive alone for the admin_portal database ... mostly all the things comes under the Administration can you check and do this process on the decument level and also you can implement on the code level also". Answers: D-07.6, D-07.7, D-07.8.
- **Backend:**
  - Reply Ticket moved from Tickets to Administration (`/administration/api/v1/Ticket/*`, Swagger group `Administration`); the Administration skeleton feature was removed; Tickets is back to its committed skeleton on `AcmeCloud_SDB`.
  - Administration and Masters connect to `admin_portal` (`AcMECloudSsoDbContext`). `tools/scaffold-db.ps1` reads its `sdb` default from the Common API.
  - Session values (D-07.7): the token carries `HeadOfficeCode` and `BranchCode` (Auth, `JwtTokenGenerator`, `UserContextData`); the access check uses the session user and role; `CallerFetch` removed. Details: `LOG.md` section 7.
- **Frontend:** `ticketService.ts` calls the Administration API.
- **Rename (D-07.8):** "AcmeCloud" became "AcMECloud" in 88 folders, 111 file names and 3,353 places in 947 text files (projects, namespaces, `AcMECloud.slnx`, the contexts `AcMECloudSdbDbContext` / `AcMECloudSsoDbContext`, settings, scripts, documents, the four apps), and "Acme Cloud" became "AcMECloud" in the text. Kept: the database names `AcmeCloud_SDB`, `AcmeCloud_AuditLog` (and the old names `AcmeCloud_SSO`, `AcmeCloud_Portal` in the history), lowercase identifiers, the workspace folder. Visual Studio and the VS Code C# Dev Kit processes had to be closed first (the owner closed Visual Studio and allowed the Dev Kit processes to be stopped).
- **Documents:** `ANALYSIS.md` (section 2, the service column of section 3, D1 settled), `SERVICES.md` (summary, sections 3, 4, 6, 7 and 8 on Administration), the target line of `PHASE.md` 03, 04, 05, 07, 08, 09, 10, ADR-018, the architecture notes (doc-sync), `CLAUDE.md`, the skills and the Doc pages.
- **Checks:**
  - Build 0 warnings, 0 errors; tests 1,727 passing.
  - `npm run check` passes in the four apps, and the shared code is identical in the four apps.
  - Live, on a temporary Administration host: 29 of 29. The `trouble_ticket` rows are identical to the snapshot (ticket 58's status put back).
  - Not run: the pages in a browser through the gateway.

## 2026-11-27 · Frontend built, reviews run and fixed, notes synced
- **Frontend (`admin` only):** module `tickets`: `/reply-ticket` (server-bound list with Head Office and Status filters and search) and `/ticket-details` (the ticket, the status buttons, the replies, the reply form, and edit / delete of one's own posts in the `TicketEditModal` dialog and a confirmation). Routes guarded with `routeAccess('Ticketing.ReplyTicket')`; the admin `nav.ts` fallback menu has Reply Ticket. `nav.ts` and `routes/index.tsx` are per-app files, so the other three apps are unchanged.
- **Security review:** no high finding. Fixed: the caller lookup no longer selects the encrypted password (`CallerFetch`, AcMECloud's own query on `user_info`, replaces the copy of the legacy `User.Fetch`). Asked the owner: O-07.4 to O-07.6 (`DECISIONS.md`).
- **Standards review, fixed:**
  - no private methods in the repository;
  - values already capped by a validator are passed as they arrive;
  - the standard messages "Saved Successfully.", "Updated Successfully.", "Deleted Successfully.";
  - a 500 test for every service method and the status message checked on the refusals;
  - one test class per validator;
  - the edit dialog moved to `pages/partials/TicketEditModal.tsx`;
  - `ibtn` ids on the icon buttons, autofocus on the edit dialog, the reply placeholder.
- **Standards review, not changed:**
  - The list page keeps States before Hooks, because its data hook needs the table state (the Component Library's server-table demo does the same).
  - The reply box gets no autofocus: the shared `FormTextarea` has no such prop, and focusing the box would scroll past the ticket.
  - Asked the owner: O-07.1 to O-07.3 (`DECISIONS.md`).
  - Reported, not part of this phase: the `SwaggerModuleDoc.Profile` / `AuthDoc` change in `Constant.cs`, Auth `Program.cs` and `ProfileController.cs` was made outside this work.
- **Notes:**
  - Updated: the Tickets notes, the Platform notes and indexes, `SERVICES.md` section 6 (rows Built, `GetTicketHeadOffices` added), and the Doc pages and decisions (ADR-010 settled for Tickets).
  - The database wording "Auth only / the other fifteen" is corrected in `CLAUDE.md` and the `backend-api-standards` and `existing-database` skills.
- **Checks:**
  - Build: 0 warnings, 0 errors. Tests: 1,728 passing (Tickets API 43, Tickets Application 39). `npm run check` passes in `admin`.
  - Live: 27 of 27 again after the fixes; the table is identical to the snapshot (58 rows); the list search takes 0.17 ms.
  - The pages were not opened in a browser.

## 2026-11-27 · Backend built: the Ticket feature of the Tickets service
- **Request:** "now i would like to implemt the 07 phase ... can you implemet that phase", then "continue the process".
- **Backend (`Tickets` service, now on `admin_portal`, D-07.2):**
  - `TicketController` (`[Authorize]`): `GetTickets` (paged, head office / branch office / status filters and search, replies of the page in one query, D-07.5), `GetTicketHeadOffices`, `GetTicketById`, `SaveReply`, `UpdateTicketStatus`, `UpdateTicket`, `DeleteTicket`.
  - Every action checks its right of `Ticketing.ReplyTicket` (View, Reply, Status, Edit, Delete) on the server, with the caller re-read from `user_info` (the Auth check, copied into the service).
  - Legacy rules kept: a reply is a new row "Re: " + the ticket's subject, priority High, status 0, posted by the signed-in user; only the poster edits or deletes, not on a completed ticket (D-07.3); no mail, no attachments (D-07.4).
  - The legacy queries of `TroubleTicketSQL.cs` are in `QueryText.cs` (Add, Update, UpdateStatus, Delete copied unchanged; FetchAll and FetchReplies kept for reference, with derived paged queries).
  - The skeleton `Tickets` feature was replaced; `ServiceExtension` registers `AcMECloudSsoDbContext`; every environment file points `ConnString` at `admin_portal`; the Development file holds the local values copied from the Auth Development file (ADR-013).
- **Reported (legacy defects, not fixed in the database):** `FetchTicketById` has a broken select list ("POSTED_BY POSTED_BY"); a deleted ticket leaves its replies behind (reply 26 points to the deleted ticket 25); a reply's subject could exceed the 250-character column (now cut to 250).
- **Checks:**
  - Build: 0 warnings, 0 errors. Tests: 1,722 passing (Tickets API 43, Tickets Application 33).
  - **Live** (temporary Tickets API on port 5299, local `admin_portal`): 27 of 27 checks pass. Among them: 401 without a token; 54 tickets newest first; status filters 42 / 12; head office filter and search; a reply as the Business Admin (201, stored as text with the legacy subject); 403 on editing or deleting another user's reply, also for the Admin; 422 on the Admin's own reply of a completed ticket; status In Progress shown; 400 on an empty reply and on status 5.
  - The table was dumped before and after: identical, 58 rows (the test reply was deleted, ticket 58's status put back).

## 2026-11-27 · Phase started; decisions taken; rights seeded
- **Request:** "now i would like to implemt the 07 phase before i have skipped some of the pahse inbetween so dont worry about that can you implemet that phase" (D-07.1).
- **Read:** the legacy Reply Ticket (`TroubleTicketingView.aspx.cs`, `TroubleTicketingSystem.cs`, `TroubleTicketSQL.cs`) and the local `admin_portal` (read only).
  - `trouble_ticket` holds 54 tickets and 4 replies; 0 rows have an attachment.
  - Ticket statuses: 42 Posted, 12 Completed.
- **Decisions (D-07.2 to D-07.5):**
  - the Tickets service connected to `admin_portal`;
  - only the poster may edit or delete;
  - no mail and no attachments;
  - server paging.
- **Database (AcMECloud's own `acme_` tables, ADR-016):**
  - `001-acme-menu.sql` gives Reply Ticket the activities Change Status (`Status`), Edit and Delete, next to Reply. The script was run on the local `admin_portal`: 22 activities.
  - Business Admin was granted the new activities, so it holds all 22.
- **Build:** the backend (Tickets service) and the admin pages are being built.
