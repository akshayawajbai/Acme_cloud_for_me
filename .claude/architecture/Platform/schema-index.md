# Platform - Database index

> **Scope:** the catalogue part of `database.md` of the Platform notes: one row per database and per service, with the number of **existing** objects of `admin_portal` / `AcmeCloud_SDB` each service uses and the migration phases that introduced them. The objects themselves (exact names, parameters, columns used) are section 2 of each service's own `database.md`.

### 2.0 Database index (keep in step with the service notes)

`admin_portal` and `AcmeCloud_SDB` are the existing system's databases, used exactly as they are (ADR-007): there are no scripts and no table prefixes of our own, with one exception (ADR-016): AcMECloud's four menu tables and one view (prefix `acme_`) in `admin_portal`, created and seeded by `Source/Database/admin_portal/001-acme-menu.sql` (ADR-022 adds `acme_menu_visibility` and two `acme_menu` columns with `002-acme-menu-head-office.sql`, written but run on the development `admin_portal` on 2026-12-01; the DBA runs it on each other environment), listed in their own rows below (one per service that uses them) and not counted as existing objects. A service starts to use an existing object in a migration phase (`Doc/Migration/`); record it in the service's `database.md` section 2 and update the counts here in the same change (rule 1 of `.claude/architecture/README.md`).

| Database | Owner | Service | Own notes | Existing tables / views used | Existing procedures / functions used | Existing queries (`QueryText.cs`) | Phases |
|---|---|---|---|---|---|---|---|
| `admin_portal` | existing system | `Auth` | `../Auth/database.md` | 4 (`user_info`, `user_role`, `branch_office`, `head_office`; no entity scaffolded; `rights_activities` and `rights_user` of `admin_portal` no longer used, ADR-016) | 0 | 21 (Admin 01: 6; Admin 02: 14 more, and it reuses `UserFetch`, `UserResetPassword`; HeadOffice 01: `HeadOfficeFetchDatabase`, without its credential columns, and it reuses `HeadOfficeFetchByCode`) | Admin 01, Admin 02, HeadOffice 01 |
| each head-office database (for example `sdbinm`; ADR-020) | existing system | `Auth` | `../Auth/database.md` section 2 | 5 (`user_info`, `user_role`, `branch_office`, `rights_activities`, `rights_user`; no entity scaffolded) | 0 | 6 run there: 5 of Admin 01 reused (`UserAuthenticate`, `UserFetch`, `UserFetchUserId`, `UserCheckOldPassword`, `UserResetPassword`) and 1 more, `RightsFetchUserRightsForMenu` | HeadOffice 01 |
| `admin_portal` | AcMECloud (ADR-016, ADR-022) | `Auth` | `../Auth/database.md` section 2 | 4 own tables: `acme_menu`, `acme_menu_right`, `acme_role_menu`, `acme_role_menu_right`, and 1 own view `acme_menu_activity_view` (not read by the code) (seed: 19 admin-portal menu entries, 22 activities); with script 002 (**run on the development `admin_portal` on 2026-12-01; the DBA runs it on each other environment**) also `acme_menu_visibility`, the `acme_menu` columns `LEGACY_MODULE_CODE` / `LEGACY_ACTIVITY_CODE` and the PORTAL 1 seed (147 entries) | 0 | 9 own queries (`QueryText.cs`: 8 with the private CTE `MenuLevels`, `Params.Menu`; and `HeadOfficeMenuFetch`) | Admin 02 (menu and rights, access-level model, ADR-016); Admin 07 (three more activities of `Ticketing.ReplyTicket`: `Status`, `Edit`, `Delete`); HeadOffice 01 (the head-office menu, ADR-022) |
| `admin_portal` | existing system | `Administration` | `../Administration/database.md` | 1 (`trouble_ticket`; no entity scaffolded; `user_info` is not read, the caller is the session, ADR-018) | 0 | 10 run: 4 existing statements copied unchanged (`TroubleTicket.Add`, `Update`, `UpdateStatus`, `Delete`) and 6 of AcMECloud's own derived queries on `trouble_ticket`; 2 more existing queries kept for reference and not run (`TroubleTicket.FetchAll`, `FetchReplies`) | Admin 07 (moved from `Tickets` by ADR-018) |
| `admin_portal` | AcMECloud (ADR-016) | `Administration` | `../Administration/database.md` section 2 | the 4 own tables, read only (the right check of `Ticketing.ReplyTicket`) | 0 | 1 own query, the same text as Auth's (`MenuRightCheckByRole` with the private CTE `MenuLevels`; `Params.Menu`) | Admin 07 |
| `admin_portal` | existing system | `Masters` | `../Masters/database.md` | 0 | 0 | 0 | none yet (on `admin_portal` by ADR-018) |
| `AcmeCloud_SDB` | existing system | `Finance` | `../Finance/database.md` | 0 | 0 | 0 | none yet |
| `AcmeCloud_SDB` | existing system | `Investments` | `../Investments/database.md` | 0 | 0 | 0 | none yet |
| `AcmeCloud_SDB` | existing system | `Budget` | `../Budget/database.md` | 0 | 0 | 0 | none yet |
| `AcmeCloud_SDB` | existing system | `Assets` | `../Assets/database.md` | 0 | 0 | 0 | none yet |
| `AcmeCloud_SDB` | existing system | `Payroll` | `../Payroll/database.md` | 0 | 0 | 0 | none yet |
| `AcmeCloud_SDB` | existing system | `Reports` | `../Reports/database.md` | 0 | 0 | 0 | none yet |
| `AcmeCloud_SDB` | existing system | `Utilities` | `../Utilities/database.md` | 0 | 0 | 0 | none yet |
| `AcmeCloud_SDB` | existing system | `Office` | `../Office/database.md` | 0 | 0 | 0 | none yet |
| `AcmeCloud_SDB` | existing system | `Migration` | `../Migration/database.md` | 0 | 0 | 0 | none yet |
| `AcmeCloud_SDB` | existing system | `Tools` | `../Tools/database.md` | 0 | 0 | 0 | none yet |
| `AcmeCloud_SDB` | existing system | `Tickets` | `../Tickets/database.md` | 0 | 0 | 0 | none yet (its Reply Ticket moved to `Administration`, ADR-018) |
| `AcmeCloud_SDB` | existing system | `Common` | `../Common/database.md` | 0 | 0 | 0 | none yet |
| `AcmeCloud_SDB` | existing system | `Mapping` | `../Mapping/database.md` | 0 | 0 | 0 | none yet |
| `AcmeCloud_AuditLog` | AcMECloud | every service | this file, `database.md` section 2.1 | `{logname}_audit_log`, `_error_logs`, `_warning_logs`, `_debug_logs`, created by the log sink on its first write | 0 | 0 | - (never scaffolded) |

An existing object used by several services is listed in the `database.md` of each service that uses it.
