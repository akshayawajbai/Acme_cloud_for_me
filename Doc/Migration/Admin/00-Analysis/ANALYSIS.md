# Admin Portal: Analysis of the Legacy Source and Migration Plan

- **Status:** Draft for the owner (input to phases 01 to 10; not a phase itself, nothing here is implemented)
- **Legacy source analysed:** `D:\25-11-Source\25-11-Source\PortalSource` (solution `AcMeERPPortal.sln`; the `Backup\` folder was ignored)
- **Scope:** only the **admin portal** (the site-admin menu). The head-office and branch-office menus are later phases.
- **Date:** 2026-11-26
- **Documents in this folder:** this analysis; `MENU.md` (every menu and its processes); `SERVICES.md` (**maintained**: services, menus, processes and planned endpoints, with their status); `DATABASE-CHECK.md` (check of the local `admin_portal` database, 2026-11-26: it confirms D1 evidence, finds Country unusable for the admin and 28 missing rights activities)

## 1. Legacy solution structure

| Project | What it is | Notes for the migration |
|---|---|---|
| `AcMeERP` | ASP.NET WebForms site (DevExpress grids), all three portals in one app | Pages in `Module/{User,Office,Master,Software,TroubleTicket,Inventory,Manual}`, `Report/`, base classes in `Base/` (`UIBase.cs`, `MasterBase`), menus in `SiteMap/*.sitemap` |
| `Bosco.Model` | Business layer, `*System.cs` classes (`UIModel/{UserManagement,Office,Software,TroubleTicket,Master}`) | Rules and messages to keep live here |
| `Bosco.SQL` | **All SQL text**, as enum-keyed strings (`UserManagement/`, `OfficeSQL/`, `MasterSQL/`, `Software/`, `TroubleTicket/`) | Source of `QueryText.cs`. **No stored procedure is used by any admin page** |
| `Bosco.DAO` | Data access (`DataManager`, `MySQLDataHandler`, `ConfigurationHandler`, `RestoreDatabase` + embedded `ACPERP_HO.sql`) | Chooses the database per call (section 2) |
| `Bosco.Utility` | Session user (`ConfigSetting/UserProperty.cs`), encryption (`SimpleEncrypt.dll`), messages | Password scheme lives here |
| `Bosco.Report` | Report engine | Not used by the admin menu |
| `AcMeERP/DataSyncService`, `AcMESynch` | WCF data-sync service (branch voucher import), plus the external Windows service `AcMEDS` | Used by "Upload Voucher" (phase 09) |
| `Legacy doc/` | SRS, analysis, user-rights sheet, **one head-office DB dump** (`bsgrmg_...sql`: 90 tables, 0 procedures) | **No dump of `admin_portal`** |

### How a user reaches the admin portal

- An external page (acmeerp.org/login) posts `hocode`, `username`, `password` to `Account/portal/Default.aspx`.
- `hocode = "portal"` signs in against `admin_portal`; any other code is looked up in `admin_portal.head_office` and signs in against **that head office's database**.
- The menu comes from the user's tier (`UIBase.SetMenuProvider`). A user with no head-office code and no branch code is a **portal user**, who gets `siteadminmenu.sitemap`.
- Inside a tier, role 1 (Admin) and role 2 (BranchAdmin) bypass every rights check. The other roles are checked through `rights_user` / `rights_activities` by `ModuleCode` / `ActivityCode`.

## 2. The databases (the main finding)

| Legacy database | What it holds | Selected by |
|---|---|---|
| `admin_portal` (one) | Portal users and rights, `head_office` (**with each head office's DB host, name, user and password in plain text**), `branch_office`, `branch_license`, `branch_logged_history`, `software`, `trouble_ticket`, `datasync_task`, `datasync_status`, `country`, `state`, `head_office_type` | `DataBaseType.Portal` (default), `AppConnectionString` |
| One DB **per head office** (`sdbinm`, `sdbtls`, `bsgrmg`, ...) | That head office's users, rights, `head_office`, `branch_office`, `branch_location`, accounting and voucher data (about 72 tables created by `ACPERP_HO.sql`) | `DataBaseType.HeadOffice`, connection built from `admin_portal.head_office` for the head office in session |

- **Admin pages write to both databases.** Creating, editing, activating or deleting a head office or branch writes `admin_portal` first and then that head office's database, with no transaction across the two.
- Activating a head office creates its admin user (and its accounting year) in its own database.
- Creating a head office runs `CREATE DATABASE` and the whole schema script at runtime.

**Mismatch with AcMECloud today:**

- AcMECloud has `admin_portal` (**Auth, Administration and Masters only**, owner decision D-07.6 of 2026-11-27, ADR-018) and `AcmeCloud_SDB` (the other thirteen services), each with **one fixed connection string**.
- Every admin page that reads or writes `admin_portal` is served by one of those three services: sign-in, users, roles, rights and profile by **Auth** (built, phases 01 and 02); Country (State) by **Masters**; **everything else by Administration** (head office, branch office and licence, dashboard and monitoring, Reply Ticket, software and templates, data sync, voucher tools). No other service connects to `admin_portal`.
- The legacy admin portal needs `admin_portal` **plus any number of head-office databases**, chosen per request.
- Nothing in the platform yet resolves a head-office database per request. The phases below are **blocked until the owner settles decisions D1 to D4** (section 5).

## 3. Admin menu inventory and target

The admin menu (`SiteMap/siteadminmenu.sitemap`) has 33 entries. The class column says how each one can be migrated:

- **A:** plain data screen, which becomes a REST API plus a React page.
- **B:** tied to the host machine (files, FTP, Windows service), so it needs a redesign decision.
- **C:** dangerous, so it is not migrated as it is.

| Menu | Legacy page | Class | Proposed phase | Proposed service | Admin app module |
|---|---|---|---|---|---|
| (sign-in) | `Account/portal/Default.aspx`, `Module/User/ForgotPassword.aspx` | A (redesigned on the SSO flow) | 01 | Auth | (`sso-login`) |
| User / User | `Module/User/UserView.aspx`, `UserAdd.aspx` | A | 02 | Auth (built, ADR-012) | `users` |
| User / User Role | `Module/User/RoleView.aspx`, `RoleAdd.aspx` | A | 02 | Auth (built, ADR-012) | `users` |
| User / User Rights | `Module/User/UserRights.aspx` | A | 02 | Auth (built, ADR-012) | `users` |
| User / Change Password, (profile) | `Module/User/ChangePassword.aspx`, `UserProfile.aspx` | A | 02 | Auth | `profile` |
| Office / Head Office | `Module/Office/HeadOfficeView.aspx`, `HeadOfficeAdd.aspx` | A, but creating the database is B | 03 | Administration | `head-office` |
| Office / Branch Office | `Module/Office/BranchOfficeView.aspx`, `BranchOfficeAdd.aspx`, `GenerateLicenseKey.aspx` | A | 04 | Administration | `branch-office` |
| Tools / Download Key | `Module/Software/DownloadKey.aspx` | A (key file built in memory) | 04 | Administration | `branch-office` |
| Tools / Import Branches | `Module/Office/ImportBranches.aspx` | A (redesigned) | 04 | Administration | `branch-office` |
| Home (dashboard) | `HomeLogin.aspx` (portal panels) | A | 05 | Administration | `dashboard` |
| Tools / Branch Logged History | `Module/Office/Branch_Logged_History.aspx` | A | 05 | Administration | `monitoring` |
| Tools / Branch Location Logged History | `Module/Office/Branch_Location_Logged_History.aspx` | A | 05 | Administration | `monitoring` |
| Tools / HO wise Branch List, Details, Count | `Module/Office/HeadOfficeListBranchOffice*.aspx`, `HeadOfficeListBranchCount.aspx` | A | 05 | Administration | `monitoring` |
| Tools / Country | `Module/Master/CountryView.aspx`, `CountryAdd.aspx` | A | 06 | Masters | `country` |
| Tools / State | `Module/Master/StateView.aspx`, `StateAdd.aspx` | **Copy of Country** (it reads and writes `country`; there is no state logic) | 06 | Masters | (see D7) |
| Ticketing / Reply Ticket | `Module/TroubleTicket/TroubleTicketingView.aspx` | A | 07 | Administration (built; first in Tickets, moved by D-07.6) | `tickets` |
| Tools / Upload Product | `Module/Software/upload_downloadview.aspx`, `upload_downloadadd.aspx` | B (FTP to the production site) | 08 | Administration | `software` |
| Tools / Acme.erp Template | `Module/Software/DownloadTemplates.aspx` | B (files on the web server's disk) | 08 | Administration | `software` |
| Help / HO and BO Manual | `Module/Manual/{Head_office,Branch_office}/` (RoboHelp, about 15 MB each, static) | static | 08 | (static files) | link |
| Tools / Upload Voucher (Off-line) and Status | `Module/Office/UploadBranchVouchers.aspx` + `DataSyncService` + Windows service `AcMEDS` | B (the status grid is A) | 09 | Administration | `data-sync` |
| Tools / Clear Log | `Module/Software/ClearLogs.aspx` | B/C (deletes every tenant's sync history) | 09 | Administration | `data-sync` |
| Tools / Acme Service | `Module/Software/AcmeWinServiceStatus.aspx` (start/stop of a Windows service) | B/C | 09 | Administration | `data-sync` |
| Tools / Delete Voucher | `Module/Office/DeleteVouchers.aspx` | **C** (wipes all of a branch's vouchers in any tenant, with no audit) | 10 (only if the owner keeps it, D6) | Administration | `database-tools` |
| Tools / Execute Query | `Module/Office/ExcuteDatabaseQuery.aspx` (arbitrary SQL on a tenant DB, no rights check) | **C** | 10 (recommended: not migrated, D6) | Administration | `database-tools` |
| (handler) | `Module/Software/DownloadFile.ashx` (reads any server path, no authentication) | **C** | **not migrated** | - | - |
| (header) My Account / Logout | `Module/User/UserProfile.aspx` (link `hlMyAcct`), `~/account/portal` (link `hlkLogout`, `MasterPage/HomeLoginMaster.Master`) | A | 02 / 01 | Auth | `profile` / shell |

Service choices follow the existing service names. The owner may move a row; each phase document repeats its target.

**Owner decision D-07.6 (2026-11-27, ADR-018):** only Auth, Administration and Masters connect to `admin_portal`, so every row that was proposed for Office, Reports, Tools or Tickets is now **Administration** (phases 03, 04, 05, 07, 08, 09, 10). Phase 10 also writes head-office databases (D2); it stays in Administration because it starts from `admin_portal.head_office`. The endpoints and their routes are in `SERVICES.md`.

Every menu with its processes, step by step: `MENU.md` next to this file.

### 3.1 Menu recheck (2026-11-26)

The admin menu was checked a second time against every place the legacy builds or describes it:

- `siteadminmenu.sitemap`
- the menu code in `HomeLoginMaster.Master.cs` (`mnuTop_MenuItemDataBound`, `ValidateAndConstructMenu`, `HideMenusBasedOnSettings`)
- the header links of `HomeLoginMaster.Master`
- `Legacy doc/Activity_Portal.xls`
- `Legacy doc/Portal User Rights.xlsx`
- the links between pages
- a screenshot of the live Tools menu

Results:

- **Every Tools entry in the live menu has a phase.** In menu order:

  | Tools entry | Phase |
  |---|---|
  | Upload Product | 08 |
  | Download Key | 04 |
  | Acme.erp Template | 08 |
  | Upload Voucher (Off-line) and Status | 09 |
  | Delete Voucher | **10** |
  | Execute Query | **10** |
  | Clear Log | 09 |
  | Import Branches | 04 |
  | Acme Service | 09 |
  | Branch Logged History | 05 |
  | Branch Location Logged History | 05 |
  | HO wise Branch List | 05 |
  | HO wise Branch Details | 05 |
  | HO wise Branch Count | 05 |

- **Country and State are in this source's sitemap but not in the live Tools menu.** No code removes them for the admin (the head-office-specific removals in `mnuTop_MenuItemDataBound` only run when a head-office code is in session). So the deployed sitemap probably differs from this source. **Owner:** confirm whether Country (phase 06) is still an admin screen, and give the deployed `siteadminmenu.sitemap` if it differs.
- **Added after the recheck:**
  - Phase 10 (Delete Voucher, Execute Query).
  - The header links My Account (phase 02) and Logout (phase 01).
  - The ticket activities `ViewTicket`, `ChangeTicketStatus`, `TicketEdit`, `TicketDelete` (phase 07).
  - The admin's "Buy License Key" right, which is `Office/CreateLicenseKey` (phase 04).
- **Checked and not admin:**
  - `HomeDashboard.aspx`: linked only from the head-office and branch panels of `HomeLogin.aspx`.
  - `SendMessage.aspx` / `ViewMessage.aspx` (activity `Message/SendMail`): linked from no menu.
  - `GenerateLicenseKey.aspx` is reached from Branch Office (phase 04).
  - `footer.sitemap` and `home.sitemap` hold public pages only (About, Services, Contact).

## 4. Legacy defects found

These are recorded so they are not copied. Each phase keeps the legacy behaviour unless its document says otherwise, and lists these defects as deliberate differences.

1. **Cross-tenant connection race:**
   - `ConfigurationHandler.Instance.ConnectionString` is a process-wide singleton, set on every call (`Bosco.DAO/DataDrivenBase.cs` `SetConnection`).
   - Concurrent users can run queries on another head office's database.
   - AcMECloud must resolve the database per request.
2. **SQL injection:**
   - `IsDirectReplaceParameter` (`MySQLDataHandler.ReplaceParameterValue`) pastes values into SQL unescaped. It is used by sign-in (`User.Authenticate`), the user list and the logged-history queries.
   - When the query text is copied into `QueryText.cs`, these spots become typed parameters and are reported (CLAUDE.md: "a concatenated value is parameterised and reported").
3. **Passwords:**
   - Passwords use reversible encryption (`SimpleEncrypt.dll`), not a hash.
   - They are decrypted into edit forms and **emailed in plain text** (reset, activation).
   - The `User.Authenticate` SQL contains a hard-coded connection string with credentials.
4. **Secrets in source and data:**
   - `Web.config` holds the database, FTP and mail settings in plain text.
   - `head_office` stores each head office's DB credentials in plain text.
   - Credentials appear in comments in `UIBase.cs`, and connection strings are written to the error log.
   - **The owner should rotate these credentials.** They are not copied into this repository.
5. **Missing server-side rights checks:**
   - UserAdd, RoleView, RoleAdd, ForgotPassword, the three HO-wise lists (gated on the login name "ADMIN"), Ticketing, Acme Service, Execute Query and `DownloadFile.ashx` have no rights check.
6. **Forgot password:**
   - The 4-digit code comes from a non-cryptographic `Random`, with unlimited retries.
   - The final reset does not re-check on the server that the code was verified.
7. **Head-office life cycle:**
   - `CREATE DATABASE` and the schema script run from the web app.
   - The database name is concatenated into SQL, and port 3307 is hard-coded.
   - A failed DB creation still saves the head office.
   - Delete leaves the database in place and does not check for branches.
   - Every status toggle inserts another `accounting_year` row.
8. **Data quality:**
   - The "State" pages edit `country`.
   - The branch-count query groups by name, not code.
   - `bo.STATUS=2` in a WHERE clause turns a LEFT JOIN into an inner join, so head offices with no branches disappear.
   - Duplicate `rights_user` rows are possible.
   - There is no unique check on user name or role name.
9. **Unpaged lists:**
   - Logged history, tickets and users load every row and page in memory.
   - Tickets also do one query per ticket for the replies (N+1).
10. **Ticketing:**
    - Mail is never sent (the guard is `TicketId < 0`).
    - Attachments store only the file name; no file is saved.
    - Subject and description are not HTML-encoded (stored XSS).

## 5. Decisions the owner must make before phase 01

| # | Decision | Options | Recommendation |
|---|---|---|---|
| **D1** (**decided 2026-11-26, ADR-010:** the user and sign-in database is `admin_portal`, under its own name; **settled 2026-11-27, D-07.6 / ADR-018:** only Auth, Administration and Masters connect to it) | Which existing database is the user and sign-in database, and which service may use it? | (a) the sign-in database **is** the legacy `admin_portal`, and Office, Administration, Reports, Masters, Tickets and Tools also get read/write on it (changes the "Auth only" rule, a new ADR); (b) a third existing database `AcmeCloud_Portal` is added as an existing database with its own context | (a) if the sign-in database really is `admin_portal` (same tables). **Provide a schema dump of `admin_portal`** so the tables can be checked and scaffolded either way |
| **D2** | How a service reaches a head office's database | (a) a per-request connection resolver in `AcMECloud.Persistence`: head-office code → connection, from a server-side store (secrets or vault keyed by code), never from `head_office.PASSWORD`, never a singleton; (b) AcMECloud serves one head office only (`AcmeCloud_SDB`), and the admin features that write to head-office DBs are dropped or postponed | (a): the admin portal is multi-tenant by nature. It needs a new ADR and a change to `Platform/database.md`. `AcmeCloud_SDB` then becomes "the head-office database of the request" |
| **D3** | Head-office creation (the legacy `CREATE DATABASE` + `ACPERP_HO.sql`) | (a) the new system never creates databases: the DBA provisions the head-office database and its account, and the admin only registers the head office and its connection reference; (b) keep runtime creation | (a): runtime DDL breaks the "never create anything in the existing databases" rule and needs DDL rights |
| **D4** | Passwords | Keep verifying with the legacy reversible scheme (the algorithm of `SimpleEncrypt.dll` must be described or ported) and stop emailing or showing passwords, **or** move users to a hash on next sign-in (needs a column the database already has, since no column may be added) | Verify with the legacy scheme in Auth, never display or email a password, and send a reset link instead of a password |
| D5 | Two writes (portal + head office) without a shared transaction | Keep the order (portal first), compensate on failure, and log both outcomes | Keep the legacy order, report a partial failure clearly, and log it to the audit log |
| D6 | Execute Query, Delete Voucher, `DownloadFile.ashx` | Do not migrate / migrate with heavy controls | Phase 10 describes both menus. Do not migrate Execute Query (or only as a read-only, audited tool); keep Delete Voucher only if still needed, with a preview, a typed confirmation, an audit row and one transaction. `DownloadFile.ashx` is not migrated |
| D7 | The State pages | Drop them (they are Country), or build a real State screen on the `state` table | Drop them; build a real State screen only if the owner wants it |
| D8 | Data sync (Upload Voucher, Clear Log, Acme Service) | Keep the Windows service `AcMEDS` and the `DataSyncLocation` folder, and AcMECloud only writes `datasync_task` and the file / redesign as a background worker | Phase 09 last, after the owner describes where `AcMEDS` will run |
| D9 | Files (software builds, templates, manuals, licence keys) | Each service's own `ApplicationFilePath:Doc_BasePath` (no FTP) | Use the service's own file folder and drop FTP |

## 6. Phase plan and order

| Phase | Folder | Depends on |
|---|---|---|
| 01 | `01-SignIn` | D1, D4 |
| 02 | `02-Users-Roles-Rights` | 01 |
| 03 | `03-HeadOffice` | 02, D2, D3, D5 |
| 04 | `04-BranchOffice-License` | 03 |
| 05 | `05-Dashboard-Monitoring` | 03, 04 (read only) |
| 06 | `06-Country` | 02 (can run in parallel with 03) |
| 07 | `07-Ticketing` | 02 |
| 08 | `08-Software-Templates-Help` | 02, D9 |
| 09 | `09-DataSync-Tools` | 04, D8 |
| 10 | `10-Voucher-Database-Tools` | 04, D2, D6 |

Each phase folder holds a `PHASE.md` with **Status: Draft**. The owner checks it, settles its open questions, and sets it to **Ready**. Claude then implements it (`.claude/skills/migration/SKILL.md`).

## 7. What to do next

1. Settle D1 to D4 and give a **schema dump of `admin_portal`** (structure only, no data), plus confirmation of which existing database each name in AcMECloud stands for.
2. Rotate the credentials found in `Web.config`, `UIBase.cs` and `head_office` (section 4 item 4).
3. Record D1 to D3 as ADRs in `Doc/Decisions/README.md`, and update `Platform/database.md` / `Platform/backend.md` (head-office connection resolver).
4. Make phase 01 Ready. A small platform phase ("00b") is needed for the head-office connection resolver if D2 = (a), since phases 03, 04 and 09 rely on it.
