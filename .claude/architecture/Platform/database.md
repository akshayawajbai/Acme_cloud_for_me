# AcMECloud Database Reference

> **Scope:** How the AcMECloud MySQL data layer is set up today (two existing databases used as they are, one owned audit database, EF Core entities and Dapper) and what it still lacks.

AcMECloud is a module-by-module migration of an existing system (`Doc/Migration/README.md`, ADR-007). **`admin_portal` and `AcmeCloud_SDB` are the existing system's databases**: they already hold its tables, stored procedures, functions, views and queries, and AcMECloud uses them **exactly as they are**. None of their objects is created, altered, dropped or fixed, and their design is not reviewed; **no SQL script for them lives in this repository** (`Source/Database/README.md`). Only `AcmeCloud_AuditLog` is AcMECloud's database. **One exception (ADR-016):** AcMECloud's own menu tables `acme_menu`, `acme_menu_right`, `acme_role_menu` and `acme_role_menu_right` and the view `acme_menu_activity_view` live in `admin_portal` beside the existing tables, created and seeded by `Source/Database/admin_portal/001-acme-menu.sql` (idempotent, run by the DBA); they are AcMECloud's objects, not existing ones (section 2.2); ADR-022 adds `acme_menu_visibility` and two `acme_menu` columns by a second script, `002-acme-menu-head-office.sql`, **written but run on the development `admin_portal` on 2026-12-01; the DBA runs it on each other environment**. **The head-office databases** (one per head office, for example `sdbinm`, named by `admin_portal.head_office.DB_NAME`) are existing system databases too, used the same way; since phase HeadOffice 01 Auth opens one per request for a head-office session (ADR-020; section 1). Phases Admin 01 and Admin 02 are implemented in the Auth service (Admin 02 by ADR-012, when Auth alone connected to `admin_portal`), and phase Admin 07 (Reply Ticket) in the Administration service (ADR-018: only Auth, Administration and Masters connect to `admin_portal`; Masters is still a skeleton): both use existing tables and queries of `admin_portal` and the menu tables (`schema-index.md`); no service uses `AcmeCloud_SDB` yet. How the services call the database is in `.claude/architecture/Platform/backend.md`; the checklist for code that needs data is `.claude/skills/existing-database/SKILL.md`.

## 1. Databases

| Database | Owner | Connection key | Used by | Purpose | EF Core |
|---|---|---|---|---|---|
| `admin_portal` | the existing system | `ConnectionStrings:ConnString` of the `Auth`, `Administration` and `Masters` services | `Auth`, `Administration`, `Masters` (ADR-018) | the legacy portal database, under its own name (ADR-010): portal users, roles and rights, head offices, branch offices, licences, sign-in history, software builds, tickets, data-sync tasks, country, state | `AcMECloudSsoDbContext`, entities in `Entities/Models/Sso`, scaffolded from the existing database |
| `AcmeCloud_SDB` | the existing system | `ConnectionStrings:ConnString` of every other service | Finance, Investments, Budget, Assets, Payroll, Reports, Utilities, Office, Migration, Tools, Tickets, Common, Mapping | the main business data of the existing system | `AcMECloudSdbDbContext`, entities in `Entities/Models/Sdb`, scaffolded from the existing database |
| each head-office database (for example `sdbinm`) | the existing system | none: `HeadOfficeDatabase:*` of the Auth service (one server-side account) plus `head_office.DB_NAME` of an activated head office, built per request by `HeadOfficeDapperHandlerFactory` (`AcMECloud.Persistence/HeadOffice`, ADR-020); never a fallback to `admin_portal` | `Auth` only (phase HeadOffice 01) | the legacy head-office portal's users, roles and rights (`../Auth/database.md` section 2) | none: Dapper only, never scaffolded |
| `AcmeCloud_AuditLog` | AcMECloud | `ConnectionStrings:AuditLogDB` of every service (the gateway passes none, so it logs to console and file only) | Serilog sinks (`MySqlLogSink`) of the sixteen services | Audit and log tables (section 2.1). Never read by a screen | **never scaffolded**, no DbContext |

- MySQL 8.x. The servers, databases and application accounts are the owner's. The `admin_portal` and `AcmeCloud_SDB` accounts need only the rights the existing objects require (read, write, `EXECUTE`), no DDL right; the AuditLog account needs `CREATE` and `INSERT`, because the log sink creates its tables. The head-office account (HO-Q18) is a dedicated least-privilege MySQL account, never `root`: `SELECT` on the five tables Auth reads and `UPDATE (PASSWORD, PASSWORD_STATUS)` on `user_info` (`Doc/Migration/HeadOffice/01-SignIn/PHASE.md` section 7); created by the owner, not yet.
- Connection strings are MySQL format, with `<set-locally>` for the server, user and password in every environment, Development included, for example `Server=<set-locally>;Port=3306;Database=AcmeCloud_SDB;User=<set-locally>;Password=<set-locally>;SslMode=Required;CharSet=utf8mb4;` (the Auth, Administration and Masters services name `admin_portal`, ADR-018; `AuditLogDB` names `AcmeCloud_AuditLog`). Supply the real values with `dotnet user-secrets` or the environment variables `ConnectionStrings__ConnString` / `ConnectionStrings__AuditLogDB`. **Exception (ADR-013):** the Auth API's `appsettings.Development.json` holds the real local `admin_portal` and `AcmeCloud_AuditLog` connections, and the Administration API's Development file holds the same values (`../Administration/backend.md` section 5); Auth's Pilot, Staging and Live keep `<set-from-environment>`.
- The connection key names are the constants `DBConnectionName.ConnString` and `DBConnectionName.AuditLogDB` (`AcMECloud.Unified/Constant.cs`).

## 2. Existing objects in use

The existing objects a migrated feature uses (tables, procedures, functions, views, queries, with exact names, parameters and the columns used) are recorded in **section 2 of that service's own `database.md`**, written by the phase that starts to use them. Which objects a phase uses comes from its phase document in `Doc/Migration/`. A missing, wrong or slow object is reported to the owner, never created or changed.

### 2.0 Database index (keep in step with the service notes)

In `schema-index.md` next to this file: one row per database and service, with the count of existing objects in use and the phases that introduced them.

### 2.1 Audit and log tables (`AcmeCloud_AuditLog`)

`{logname}` is the lower-case log name of the host: `auth`, `masters`, ... `common`, `mapping` (the gateway has no database sinks). Four tables per service, 64 in total:

| Table | Receives |
|---|---|
| `{logname}_audit_log` | events carrying a `ChangeData` property (written with `BaseController.AuditSeriLog`): `id`, `message`, `level`, `timestamp`, `exception`, `user_id`, `controller_name`, `action_name`, `change_data` |
| `{logname}_error_logs` | level Error: `id`, `message`, `level`, `timestamp`, `exception`, `user_id`, `action_name` |
| `{logname}_warning_logs` | level Warning, same columns as error logs |
| `{logname}_debug_logs` | level Debug, same columns; **always empty**, because the minimum level is Information |

They are written by `MySqlLogSink` (`AcMECloud.Core/Extension`, a batched Serilog sink over Dapper and MySqlConnector; no maintained Serilog MySQL sink maps custom columns on .NET 10), one sink per table, which **creates its table on the first batch** (`CREATE TABLE IF NOT EXISTS`, InnoDB, `utf8mb4_0900_ai_ci`, `id BIGINT AUTO_INCREMENT`, `timestamp DATETIME(6)` in UTC with index `ix_{table}_timestamp`); so the audit account needs `CREATE` and `INSERT` on `AcmeCloud_AuditLog`, and no script exists for it. These and the `acme_` menu tables of section 2.2 are the only names AcMECloud chooses in MySQL. Nothing else reads or writes that database: there is no Dapper handler on `AuditLogDB` (the one `IDapperHandler` works on `ConnString` only). The tables are **never scaffolded**: no DbContext, no entity, no EF Core access. If the database cannot be reached within 3 seconds the host starts anyway with console and file logging only. **Not yet run against a real MySQL instance for AcMECloud.**

### 2.2 AcMECloud's menu tables in `admin_portal` (ADR-016)

The dynamic menu of each portal and the rights a role holds on it: `acme_menu` (the menu tree per portal, `PORTAL` 0 admin, 1 head office, 2 branch office), `acme_menu_right` (the activities of each page: Add, Edit, ...; no View row), `acme_role_menu` (a role's access level to a module or page: 0 Deny, 1 Read Only, 2 Read/Write; a module is 0 or 2; no row = Deny) and `acme_role_menu_right` (a row = the role is allowed the activity, which applies only on a page at Read/Write; the Admin role is Read/Write everywhere without rows), plus the view `acme_menu_activity_view` (the tree by name: Module, Sub Module, Activity). The seed is the admin portal's menu (19 entries, 22 activities). **ADR-022 (amends ADR-016):** the Head Office menu is `PORTAL` 1 (147 entries from the legacy sitemap, up to four levels, each with its legacy codes in the new nullable columns `acme_menu.LEGACY_MODULE_CODE` / `LEGACY_ACTIVITY_CODE`), and the legacy per-head-office menu rules are rows of the new table `acme_menu_visibility`; both come from `Source/Database/admin_portal/002-acme-menu-head-office.sql` (idempotent, run after 001), which is dry-run but **not run on `admin_portal` yet** (section 6). Head-office rights are not in these tables: they stay in `rights_user` of each head-office database, `acme_role_menu(_right)` stay PORTAL 0, and no `acme_` object is created in a head-office database. The Branch Office portal (`PORTAL` 2) has no menu yet. Auth reads and writes them (session menu and rights, the per-action check, the User Rights page), through AcMECloud's own queries in its `QueryText.cs` (`Params.Menu`); columns, queries and seed: `../Auth/database.md` section 2. Administration only reads them, for its own per-action check, with a copy of Auth's `MenuRightCheckByRole` (`../Administration/database.md` section 2). A new page of the admin menu, or a new activity, is added to `Source/Database/admin_portal/001-acme-menu.sql` (a head-office entry to `002-acme-menu-head-office.sql`); these two scripts are the only SQL in the repository, and the exception covers these `acme_` objects only. The legacy rights tables `rights_activities` and `rights_user` of `admin_portal` stay for the legacy portal and are no longer used by AcMECloud; those of a head-office database are read for its sessions (ADR-022).

## 3. Data access: EF Core entities and Dapper

### 3.1 The two tools and when to use which

| Use | For | How |
|---|---|---|
| **EF Core** (`AcMECloudSdbDbContext` / `AcMECloudSsoDbContext`) | simple CRUD on one existing table that the legacy code also read or wrote directly: insert, update, delete, get by id, an exists check | the repository injects the context of its service's database; reads with `AsNoTracking()`; maps the entity to the Result DTO before it returns (entities never leave the repository, backend-api-standards 0.5) |
| **Dapper** (`IDapperHandler`) with existing procedures or `QueryText.cs` | every call of an existing procedure (a procedure the legacy code called is called, not replaced by EF Core writes, unless the phase document says so), existing query text, lists, reports, multi-table writes; and every write to `AcmeCloud_AuditLog` | `CommandType.StoredProcedure` with a name from `StoredProcedure.cs`, or a `QueryText.cs` constant; parameters from `Params.cs` |

A repository may use both. EF Core never runs raw SQL (`FromSqlRaw`, `ExecuteSqlRaw`): raw SQL belongs in `QueryText.cs` and goes through Dapper.

### 3.2 Persistence project (`Source/Backend/src/Shared/AcMECloud.Persistence`)

```text
Entities/Data/AcMECloudSdbDbContext.cs          generated (scaffold of the existing AcmeCloud_SDB), never edited by hand
Entities/Data/AcMECloudSdbDbContext.Config.cs   hand-written partial: OnModelCreatingPartial (query filters, conversions, ...)
Entities/Data/AcMECloudSsoDbContext.cs          generated (scaffold of the existing admin_portal)
Entities/Data/AcMECloudSsoDbContext.Config.cs   hand-written partial
Entities/Models/Sdb/*.cs                        generated entities of AcmeCloud_SDB
Entities/Models/Sso/*.cs                        generated entities of admin_portal
Handlers/{IDapperHandler,DapperHandler}         Dapper on ConnString (admin_portal or AcmeCloud_SDB); GetConnectionString() protected virtual
HeadOffice/{IHeadOfficeDapperHandlerFactory,HeadOfficeDapperHandlerFactory,HeadOfficeDapperHandler}
                                                Dapper on one head-office database per request (ADR-020; Platform/backend.md section 2.5)
```

- Regenerate from the existing database with `Source/Backend/tools/scaffold-db.ps1 [-Database all|sdb|sso] [-Connection ...]` from `Source/Backend`, after `dotnet tool restore` (local `dotnet-ef` 10 in `Source/Backend/.config/dotnet-tools.json`), when an entity a feature needs is missing. It scaffolds the tables listed in `Source/Backend/tools/scaffold-tables/{sdb,sso}.txt` (add the table there first; every run regenerates the context from the whole list; an empty list scaffolds every table). It always passes `--no-onconfiguring`; details and the rules in `Doc/Backend/ScaffoldCommand.md`.
- No EF Core migrations exist or are added; nothing is created or changed in SSO/SDB.
- Each service registers the context of its database with `ConnectionStrings:ConnString` (Auth: `AcMECloudSsoDbContext`; the others: `AcMECloudSdbDbContext`), next to `IDapperHandler`.

### 3.3 Dapper, QueryText, StoredProcedure and Params

- `IDapperHandler` / `DapperHandler` (`AcMECloud.Persistence/Handlers`, registered `Scoped` in every `ServiceExtension`): `QueryAsync<T>`, `QueryFirstOrDefaultAsync<T>`, `QuerySingleAsync<T>`, `ExecuteScalarAsync<T>`, `ExecuteAsync`, `QueryMultipleAsync` (the callback reads the grids while the connection is open). Each call opens and disposes its own MySQL connection on `ConnString` (the head-office handler on the connection its factory built instead); `DefaultTypeMap.MatchNamesWithUnderscores = true`, so snake_case columns map to PascalCase properties. Pass `CommandType.StoredProcedure` to call a procedure.
- Each service's Infrastructure project has three static classes of `const string` next to its repository, all empty today except `Params.Common` (and, in Auth, `QueryText` and the `Params` classes of its controllers, `../Auth/database.md` section 3):
  - `StoredProcedure.cs`: the **existing** procedure names, copied exactly, without the database name.
  - `Params.cs`: the parameter names **exactly as the existing procedures declare them**, grouped in nested static classes: `Params.Common` (the skeleton's defaults `ActionId`, `PageNumber`, `PageSize`, `Search`, `SortBy`, `SortDescending`, which take the existing names when the first procedure that uses them says otherwise, and any parameter two or more controllers of the service share) and one `Params.{Controller}` per API controller (`Params.Currency` for `CurrencyController`). In the `Common` service the skeleton `CommonController` uses `Params.Common` (backend-api-standards section 20).
  - `QueryText.cs`: the existing system's query text, **copied unchanged** (or a query the phase document asks for, or, in Auth and Administration, a query of AcMECloud's own menu tables, section 2.2); named parameters only (`@name`). A value the legacy query concatenated becomes a parameter, and the owner is told.

### 3.4 Databases, object names and ActionId (decided; backend-api-standards rule 0.25)

- **Database per service.** `Auth`, `Administration` and `Masters` (ADR-018) -> `admin_portal`; the other thirteen -> `AcmeCloud_SDB`; audit and log -> `AcmeCloud_AuditLog`.
- **Names are the existing system's**, whatever their convention, copied exactly into the C# constants, never renamed or re-styled. Which existing objects a service uses is set by the phase documents, not by a table prefix. The earlier naming rules for new objects (snake_case, `{service}_` prefixes, `usp_` / `p_` / `v_`) no longer apply to SSO/SDB; our conventions apply only to the C# constant names, to `AcmeCloud_AuditLog` (section 2.1) and to the `acme_` menu tables of ADR-016 (section 2.2).
- **ActionId.** If an existing procedure selects its branch by an action parameter, the repository passes the value it expects as a `DefaultNumber` member (`AcMECloud.Unified.Enums`), never a literal; the values and their meaning are the existing procedure's.

### 3.5 Query performance and server-side lists (decided; backend-api-standards rule 0.28)

- **Lists use the existing paging.** When the existing procedure or query pages, sorts and searches on the server, it is called that way (`PagedQueryDTO` in, `PagedResult<T>` out, `QueryMultipleAsync` when it returns the total as a second result set).
- **An existing object that does not page, or is slow, is not changed: it is reported.** Paging, sorting or search in the repository is allowed only when the phase document allows it.
- **Sorting and search.** `SortBy` is never concatenated into SQL text; it is validated against a whitelist and passed as a parameter the existing procedure accepts, or applied in the repository where allowed.

## 4. The domain the databases hold

The existing system's. The sixteen services are `Auth`, `Masters`, `Finance`, `Investments`, `Budget`, `Assets`, `Payroll`, `Reports`, `Utilities`, `Office`, `Migration`, `Tools`, `Tickets`, `Administration`, `Common` and `Mapping`; which legacy pages, and so which existing objects, move to which service is decided phase by phase in `Doc/Migration/`.

## 5. Open items (owner)

1. **Passwords** (Auth service): **settled** (ADR-011, phase Admin 01). `user_info.PASSWORD` holds the existing system's encrypted value; Auth encrypts the typed password the same way (`AcMECloud.Unified/LegacyPassword`) and compares it in the existing queries. The scheme and its secrets are the "Passwords" row of backend-api-standards section 19; the queries are in `../Auth/database.md` section 2. `HashEncryption.HashPassword` / `VerifyPassword` is not used for these users. No password, encrypted or not, is in any Result, log, URL or exception message.
2. **The SSO one-time code** (ADR-002): **settled for one Auth instance** (phase Admin 01): the codes (and the forgot-password codes) live in Auth's process memory, outside the existing databases; nothing is stored in `admin_portal`. Open again if Auth runs on several instances (a shared store outside the existing databases, such as a distributed cache; backend note, section 7 item 1).
3. **Development copies:** `admin_portal` is the local database of that name on the development server (ADR-010; checked 2026-11-26, `Doc/Migration/Admin/00-Analysis/DATABASE-CHECK.md`). Which copy of `AcmeCloud_SDB` (to be supplied by the owner) is used for scaffolding, tests and timing, and who refreshes them, is open. `AcmeCloud_AuditLog` exists, empty, on the development server.
4. **Scaffold scope:** settled 2026-11-26: `scaffold-db.ps1` scaffolds only the tables listed in `tools/scaffold-tables/{sdb,sso}.txt`, which grow phase by phase (`Doc/Backend/ScaffoldCommand.md`).
5. **Writes outside procedures:** whether EF Core may write to an existing table the legacy code wrote through a procedure (decided per phase document; the default is no).

## 6. Gotchas and open items

1. Committed connection strings hold placeholders in every environment (except the Development files of Auth and Administration, ADR-013); a service started without user secrets answers 500 on its first query.
2. `AuditLogDB` is optional for startup, so a missing database silently drops the audit rows; check the console for the `[Serilog] WARNING` line.
3. The audit tables have no retention. Daily log files keep 30 days; the database tables grow without limit.
4. TLS: real environments use `SslMode=Required` (or `VerifyFull`) with a trusted certificate. `AllowPublicKeyRetrieval=true` is only for a local server without TLS (MySQL 8 `caching_sha2_password`); never in Pilot, Staging or Live.
5. Names: an existing object's name is copied with its exact case. On a Linux server (`lower_case_table_names=0`) a table name in the wrong case is not found; on Windows (`=1`) it is, so a wrong case can pass locally and fail on Linux.
6. A generated file edited by hand is lost at the next scaffold; model settings go in the `.Config.cs` partial (`Doc/Backend/ScaffoldCommand.md`).
7. Phases Admin 01, Admin 02 and Admin 07 read and write `admin_portal` through Dapper and query text only (the existing queries and the menu queries of ADR-016), so the scaffolded contexts are still empty skeletons and no entity is in use.
8. A list whose existing query does not page is reported, not changed: the first one is the user list of phase Admin 02 (`User.FetchAll`, `../Auth/database.md` section 5), returned whole until the owner allows paging.
9. `tools/scaffold-db.ps1 -Database sdb` reads its default connection from the Common API's Development file (an `AcmeCloud_SDB` service; it read the Masters file until ADR-018 moved Masters to `admin_portal`). Its placeholders are refused, so pass `-Connection` or fill the value in locally (`Doc/Backend/ScaffoldCommand.md`).
10. **Waiting for the owner (phase HeadOffice 01):** `Source/Database/admin_portal/002-acme-menu-head-office.sql` and the dedicated head-office account are not run or created yet; each operation waits for the owner's confirmation (D-HO01.4; `Doc/Migration/HeadOffice/01-SignIn/PROPOSED-SQL.md`, `LOG.md` section 5). Until then Auth's `HeadOfficeMenuFetch` has no table to read and the head-office sign-in cannot be tested live.
11. **Head-office TLS:** `HeadOfficeDapperHandlerFactory` refuses `SslMode` `None` (in MySqlConnector `Disabled` is the same value), while `PHASE.md` section 7 sets `Disabled` in the Development user secrets; to be settled by the owner (`../Auth/backend.md` section 8).
