# ADR-006: MySQL, three databases, EF Core database first next to Dapper

- **Date:** 2026-11-25
- **Decided by:** the owner
- **Status:** Accepted. Supersedes the engine and schema parts of ADR-004 (the fifteen services and the `Common` rule of ADR-004 stand). **Superseded in part by ADR-007** (`ADR-007-existing-database-migration.md`): `admin_portal` and `AcmeCloud_SDB` are the existing system's databases, used as they are, so decision items 4 (the "numbered script first" part), 6 (naming of new objects) and 7 (scripts), the consequences about script 001 and the scripts, and the open key-type and shared-table questions no longer apply. The engine, the three databases, EF Core next to Dapper, the scaffold tool and the connection strings stand.
- **Source:** the owner's instruction for the MySQL conversion of the backend, the scripts and the documentation.

## Context

The skeleton was set up with the engine of the reference project, one database `AcMECloud` with one schema per service, and Dapper only. The owner chose MySQL 8.x and wants generated entities for the simple CRUD work, while keeping hand-written SQL where performance matters. In MySQL a schema is a database, so "one schema per service" cannot be carried over as it was.

## Decision

1. **Engine:** MySQL 8.x, InnoDB, `utf8mb4` / `utf8mb4_0900_ai_ci`.
2. **Three databases:**
   - `admin_portal`: users and sign-in, used by the `Auth` service only; tables snake_case without prefix.
   - `AcmeCloud_SDB`: the main database, used by the other fourteen services; tables snake_case prefixed with the owning service (`masters_currency`, `finance_voucher`); tables shared by all of them without prefix.
   - `AcmeCloud_AuditLog`: the audit and log tables of every service (`{logname}_audit_log`, `{logname}_error_logs`, `{logname}_warning_logs`, `{logname}_debug_logs`), written by Serilog and Dapper, **never scaffolded**, no DbContext.
3. **Data access:** EF Core, database first, scaffolded (`AcMECloud.Persistence/Entities/Data/AcMECloudSdbDbContext.cs` and `AcMECloudSsoDbContext.cs`, generated and never hand-edited, each with a hand-written `.Config.cs` partial for `OnModelCreatingPartial`; entities in `Entities/Models/Sdb` and `Entities/Models/Sso`), **and** Dapper (raw SQL in `QueryText.cs`, procedure names in `StoredProcedure.cs`, parameter names in `Params.cs` of each service). EF Core for simple CRUD on one entity; Dapper with stored procedures or raw SQL for lists, paging, reports and heavy queries (rule 0.28 unchanged in intent: paging in SQL, total in the same call).
4. **Scaffolding:** `Source/Backend/tools/scaffold-db.ps1 [-Database all|sdb|sso] [-Connection ...]` with the local `dotnet-ef` 10 tool (`Source/Backend/.config/dotnet-tools.json`, `dotnet tool restore`). A table change is a numbered script first, applied, then a re-scaffold, in the same change. No EF Core migrations.
5. **Connection strings:** `ConnString` (Auth -> `admin_portal`, the others -> `AcmeCloud_SDB`) and `AuditLogDB` (-> `AcmeCloud_AuditLog`) in every service, MySQL format, `<set-locally>` placeholders.
6. **Names:** lower-case snake_case everywhere, because `lower_case_table_names` is `1` on Windows and `0` on Linux and only lower-case names resolve the same on both; procedures `usp_{service}_{feature}_manage` (selected by `p_action_id`, a `DefaultNumber` member) or `usp_{service}_{feature}_{purpose}`.
7. **Scripts:** one global number sequence for the three databases, `{NNN}_{Target}_{Topic}.sql` with `USE {database};` at the top (`Source/Database/README.md` rule 1).

## Consequences

- backend-api-standards rules 0.4, 0.5, 0.24, 0.25 and 0.28 are rewritten with their numbers kept; `database-change`, `security-review`, the database rule file, the commands and the agents follow.
- `Source/Database/2.Script/001_Setup_CreateDatabases.sql` creates the three databases and replaces the earlier schema script (deleted before it was applied anywhere).
- Risks accepted: two data-access tools in one repository (the convention in rule 0.4 says which one to use); generated code that must never be edited by hand; database names that are mixed case and so stored in lower case on Windows (`.claude/architecture/Platform/database.md` section 6).
- Still open: the key type (`BIGINT AUTO_INCREMENT`, or a UUID in `BINARY(16)` or `CHAR(36)`), the password scheme, the shared SDB tables (`Platform/database.md` section 5).
