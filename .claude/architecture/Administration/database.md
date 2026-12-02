# Administration Service - Database

> **Scope:** The MySQL side of the Administration microservice - the existing database it uses (admin_portal, ADR-018), the existing tables, stored procedures, functions, views and queries its features use, its scaffolded entities, the QueryText.cs / StoredProcedure.cs / Params.cs files and its audit-log tables. Read it before code of Administration uses any table, procedure or query; update it in the same change.

The notes of **this one service**. `admin_portal` is the existing system's database, used **exactly as it is**: nothing is created, altered, dropped or fixed in it, and no script for it exists in this repository (ADR-007); the only exception are AcMECloud's own `acme_` menu tables in it (ADR-016), which this service only reads. The overall rules are `.claude/architecture/Platform/database.md` and `.claude/skills/existing-database/SKILL.md`; the service code is `backend.md` next to this file.

## 1. Where the service stores data

| Item | Value |
|---|---|
| Database | `admin_portal` (existing system; ADR-018: Auth, Administration and Masters use it) through `ConnectionStrings:ConnString` (EF Core `AcMECloudSsoDbContext` for simple CRUD on an existing table, `IDapperHandler` for existing procedures and query text). Phase Admin 07 uses Dapper and query text only |
| Existing objects | used under their existing names, parameters and result columns, as the phase documents in `Doc/Migration/` name them; never renamed, created or changed |
| Shared objects | an existing object of `admin_portal` may be used by several services; each records it in its own note (the `acme_` menu tables are also Auth's, `../Auth/database.md`) |
| Entities | scaffolded from the existing database into `Source/Backend/src/Shared/AcMECloud.Persistence/Entities/Models/Sso` by `Source/Backend/tools/scaffold-db.ps1`; never edited by hand; none is used by this service |
| Missing, wrong or slow object | reported to the owner; never created or fixed here |

## 2. Existing objects this service uses

Phase Admin 07 (Reply Ticket, `Doc/Migration/Admin/07-Ticketing/PHASE.md`; legacy source `Bosco.SQL/TroubleTicket/TroubleTicketSQL.cs`). Every object is read or written through Dapper with the query text of `QueryText.cs`; no stored procedure, function or view, no EF Core access, no entity scaffolded for it. The legacy `?NAME` placeholders are bound as `@NAME`.

| Kind | Objects |
|---|---|
| Existing tables, views | 1 table: `trouble_ticket` (SELECT: list, details, replies, state, head offices; INSERT: reply; UPDATE: edit, status; DELETE). `user_info` and `user_role` are **not** read: the caller's id, role, user name, head office code and branch code are the session values (`UserContextData`, ADR-018), which Auth took from `user_info` at sign-in |
| AcMECloud's own tables | `acme_menu`, `acme_menu_right`, `acme_role_menu`, `acme_role_menu_right` (ADR-016), read only, for the right check; the view `acme_menu_activity_view` is not queried. Columns and seed: `../Auth/database.md` section 2 |
| Stored procedures, functions | none |
| Queries (`QueryText.cs`) | 13 public constants and 3 private fragments, below: 4 existing statements copied unchanged and run (`TroubleTicket.Add`, `Update`, `UpdateStatus`, `Delete`), 2 existing queries kept for reference and not run, 6 of AcMECloud's own derived queries on `trouble_ticket`, and 1 menu query (with its private CTE) the same as Auth's |

#### `trouble_ticket` (`TicketRepository`)

Columns used: `TICKET_ID`, `HEAD_OFFICE_CODE`, `BRANCH_OFFICE_CODE`, `SUBJECT`, `DESCRIPTION`, `PRIORITY` (1 High, 2 Medium, 3 Low), `POSTED_DATE`, `COMPLETED_DATE`, `ATTACH_FILE_NAME` and `PHYSICAL_FILE_NAME` (written empty, D-07.4), `POSTED_BY`, `REPLIED_TICKET_ID` (0 for a ticket), `USER_NAME`, `STATUS` (1 Posted, 2 Completed, 3 In Progress, 4 Clarification; 0 for a reply). The values are `TicketCodes` (`Infrastructure/Constants/TicketCodes.cs`), the string sizes `TicketColumnLengths`. On a reply or an edit, `POSTED_BY`, `USER_NAME`, `HEAD_OFFICE_CODE` and `BRANCH_OFFICE_CODE` are the session values.

| Query constant | Legacy source | Parameters (`Params.Ticket`) | Used for | Changed from the legacy (reported to the owner) |
|---|---|---|---|---|
| `TicketFetchPage` (with the private `TicketColumns` and `TicketListFilter`) | derived from `TroubleTicket.FetchAll` | `HEAD_OFFICE_CODE`, `BRANCH_OFFICE_CODE`, `STATUS`, `SEARCH` (NULL does not filter), `OFFSET`, `PAGE_SIZE` | `GetTickets`: one page, newest first | paged, searched and status-filtered on the server (D-07.5, the owner allowed repository paging); numeric `STATUS` and `PRIORITY` added; status name 3 is "In Progress" (legacy query "Inprogress", legacy page "In Progress") |
| `TicketCount` | derived from `TroubleTicket.FetchAll` | as `TicketFetchPage`, without `OFFSET` / `PAGE_SIZE` | `GetTickets`: the total | new, for the paging |
| `TicketCountAndPage` | `TicketCount` + `TicketFetchPage` | as `TicketFetchPage` | `GetTickets`: the total and the page in one round trip (`IDapperHandler.QueryMultipleAsync`, standards review 2026-11-28) |
| `TicketFetchById` | derived from `TroubleTicket.FetchTicketById` | `TICKET_ID` | `GetTicketById` (a reply's id is not found) | the legacy select list is broken (`POSTED_BY POSTED_BY`) and has no status; the list's columns are used instead |
| `TicketFetchRepliesOfTickets` | derived from `TroubleTicket.FetchReplies` | `TICKET_IDS` (a list Dapper expands into `IN`) | `GetTickets`, `GetTicketById`: the replies of all the tickets read, in one query, oldest first | one query per page instead of one per ticket (D-07.5); `POSTED_BY` added (edit and delete of one's own replies, D-07.3) |
| `TicketFetchState` | AcMECloud's own | `TICKET_ID` | `SaveReply`, `UpdateTicketStatus`, `UpdateTicket`, `DeleteTicket`: the row's parent, subject, priority, poster, status and the status of its ticket (self-join on `REPLIED_TICKET_ID`) | new: the server-side checks the legacy did only in the page |
| `TicketHeadOfficeFetch` | AcMECloud's own | none | `GetTicketHeadOffices`: the head offices that have posted a ticket | new: the head office filter |
| `TicketAdd` | `TroubleTicket.Add`, unchanged | every column but `TICKET_ID` | `SaveReply` (a reply is a new row with `REPLIED_TICKET_ID`; `POSTED_DATE` and `COMPLETED_DATE` both the time of the save) | none |
| `TicketUpdate` | `TroubleTicket.Update`, unchanged | every column but `STATUS`, and `TICKET_ID` | `UpdateTicket` | none in the text; the service passes the row's own ticket and priority (the legacy passed the form values) |
| `TicketUpdateStatus` | `TroubleTicket.UpdateStatus`, unchanged | `STATUS`, `TICKET_ID` | `UpdateTicketStatus` | none |
| `TicketDelete` | `TroubleTicket.Delete`, unchanged | `TICKET_ID` | `DeleteTicket` (the row only; a ticket's replies stay, legacy) | none |
| `TicketFetchAll`, `TicketFetchReplies` | `TroubleTicket.FetchAll`, `FetchReplies`, unchanged | - | **not run**, kept for reference (replaced by the paged list and the one-query replies, D-07.5) | - |

#### AcMECloud's menu tables (`AccessRightRepository`)

| Query constant | Source | Parameters and values | Used for |
|---|---|---|---|
| `MenuRightCheckByRole` (with the private CTE `MenuLevels`) | AcMECloud's own (ADR-016), the same text as Auth's | `ROLE_ID` (`Params.Common`, the session role); `PORTAL` = `TicketCodes.AdminPortal` (0), `ALL_RIGHTS` = `DefaultNumber.Zero`, `VIEW_RIGHT_CODE` = `View`, `MENU_CODE` = `Ticketing.ReplyTicket`, `RIGHT_CODE` (`Params.Menu`) | every action of a session role other than Admin: count 1 or 0. The seed rights of the page: `Reply`, `Status`, `Edit`, `Delete` (`Source/Database/admin_portal/001-acme-menu.sql`) |

Add a row per existing object when a feature starts to use it: exact name, kind, parameters (exactly as declared), the columns used, the action values passed (as `DefaultNumber` members), the entity it scaffolds to, the repository that calls it and the migration phase. Note anything reported to the owner (a concatenated value parameterised, a list that does not page, a slow plan).

## 3. Data-layer files (Infrastructure project)

| File | State |
|---|---|
| `QueryText.cs` (`AcMECloud.Administration.Infrastructure.QueryText`) | the queries of section 2 (regions `Ticket` and `Access`) |
| `StoredProcedure.cs` | empty; existing procedure names, copied exactly, without the database name |
| `Params.cs` | `Params.Common` (the skeleton's defaults `ActionId`, `PageNumber`, `PageSize`, `Search`, `SortBy`, `SortDescending`, unused, plus `ROLE_ID`), `Params.Ticket` (the `trouble_ticket` columns and `SEARCH`, `OFFSET`, `PAGE_SIZE`, `TICKET_IDS`) and `Params.Menu` (`PORTAL`, `ALL_RIGHTS`, `VIEW_RIGHT_CODE`, `MENU_CODE`, `RIGHT_CODE`); values are the parameter names exactly as the queries declare them |
| `Constants/TicketCodes.cs`, `Constants/TicketColumnLengths.cs` | the fixed values (no parent, reply status, statuses, High priority, no attachment, admin portal, `View`) and the lengths of the `admin_portal` columns passed as parameters (for example `SUBJECT` 250, `DESCRIPTION` 1000, `HEAD_OFFICE_CODE` 7, `BRANCH_OFFICE_CODE` 14; the file is the list) |

A repository never writes SQL text, a procedure name or a parameter name inline, and never returns an entity (it maps to a Result DTO). Lists use the paging of the existing procedure or query; an existing object that does not page is reported, and paging in the repository is allowed only when the phase document allows it (backend-api-standards 0.28).

## 4. Audit and log tables

In `AcmeCloud_AuditLog` (owned by AcMECloud) through `ConnectionStrings:AuditLogDB` (not yet verified against a real MySQL instance): `administration_audit_log`, `administration_error_logs`, `administration_warning_logs`, `administration_debug_logs`, created by the log sink on its first write. Written by Serilog and Dapper, never scaffolded and never read by the application.

## 5. Open items

- Which legacy pages move to this service, and so which existing objects it uses, is set by the owner's phase documents in `Doc/Migration/`; Admin 07 (Reply Ticket) is implemented (section 2). The user, role and rights tables of phase Admin 02 are in `admin_portal` and used by `Auth` (ADR-012; `../Auth/database.md` section 2).
- **Settled (ADR-018):** the service uses `admin_portal`, not `AcmeCloud_SDB` (the ADR-010 open item, settled for Auth, Administration and Masters).
- **Reported to the owner (phase Admin 07, `Doc/Migration/Admin/07-Ticketing/LOG.md` section 5; nothing changed in the database):** `TroubleTicket.FetchTicketById` has a broken select list (`POSTED_BY POSTED_BY`); deleting a ticket leaves its replies behind (reply 26 points to the missing ticket 25); `trouble_ticket` has only its primary key, and the list filters on `REPLIED_TICKET_ID`, `HEAD_OFFICE_CODE` and `STATUS` without an index (fine for 58 rows; to watch as it grows).
- **Open (phase decision O-07.1, `Doc/Migration/Admin/07-Ticketing/DECISIONS.md`):** whether AcMECloud's own queries on `trouble_ticket` may stay; today they are used.

## 6. Keep this note current

Update it in the same change as the code: an existing table, procedure, function, view or query a feature starts (or stops) using, a re-scaffolded entity, something reported to the owner, or a settled or new open item. **Also update the Platform note**: `../Platform/schema-index.md` (counts and phases of this service) and, for a new rule, `../Platform/database.md`.
