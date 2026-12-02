# Tickets Service - Database

> **Scope:** The MySQL side of the Tickets microservice - the existing database it uses (AcmeCloud_SDB), the existing tables, stored procedures, functions, views and queries its features use, its scaffolded entities, the QueryText.cs / StoredProcedure.cs / Params.cs files and its audit-log tables. Read it before code of Tickets uses any table, procedure or query; update it in the same change.

The notes of **this one service**. `AcmeCloud_SDB` is the existing system's database, used **exactly as it is**: nothing is created, altered, dropped or fixed in it, and no script for it exists in this repository (ADR-007). The overall rules are `.claude/architecture/Platform/database.md` and `.claude/skills/existing-database/SKILL.md`; the service code is `backend.md` next to this file.

## 1. Where the service stores data

| Item | Value |
|---|---|
| Database | `AcmeCloud_SDB` (existing system) through `ConnectionStrings:ConnString` (EF Core `AcMECloudSdbDbContext` for simple CRUD on an existing table, `IDapperHandler` for existing procedures and query text) |
| Existing objects | used under their existing names, parameters and result columns, as the phase documents in `Doc/Migration/` name them; never renamed, created or changed |
| Shared objects | an existing object of `AcmeCloud_SDB` may be used by several services; each records it in its own note |
| Entities | scaffolded from the existing database into `Source/Backend/src/Shared/AcMECloud.Persistence/Entities/Models/Sdb` by `Source/Backend/tools/scaffold-db.ps1`; never edited by hand |
| Missing, wrong or slow object | reported to the owner; never created or fixed here |

## 2. Existing objects this service uses

| Kind | Objects |
|---|---|
| Tables, views | none yet |
| Stored procedures, functions | none yet |
| Queries (`QueryText.cs`) | none yet |

Add a row per existing object when a feature starts to use it: exact name, kind, parameters (exactly as declared), the columns used, the action values passed (as `DefaultNumber` members), the entity it scaffolds to, the repository that calls it and the migration phase. Note anything reported to the owner (a concatenated value parameterised, a list that does not page, a slow plan).

## 3. Data-layer files (Infrastructure project)

| File | State |
|---|---|
| `QueryText.cs` (`AcMECloud.Tickets.Infrastructure.QueryText`) | empty; the existing system's query text, copied unchanged |
| `StoredProcedure.cs` | empty; existing procedure names, copied exactly, without the database name |
| `Params.cs` | `Params.Common` (the skeleton's defaults `ActionId`, `PageNumber`, `PageSize`, `Search`, `SortBy`, `SortDescending`) and an empty `Params.Tickets`; values are the parameter names exactly as the existing procedures declare them |

A repository never writes SQL text, a procedure name or a parameter name inline, and never returns an entity (it maps to a Result DTO). Lists use the paging of the existing procedure or query; an existing object that does not page is reported, and paging in the repository is allowed only when the phase document allows it (backend-api-standards 0.28).

## 4. Audit and log tables

In `AcmeCloud_AuditLog` (owned by AcMECloud) through `ConnectionStrings:AuditLogDB` (not yet verified against a real MySQL instance): `tickets_audit_log`, `tickets_error_logs`, `tickets_warning_logs`, `tickets_debug_logs`, created by the log sink on its first write. Written by Serilog and Dapper, never scaffolded and never read by the application.

## 5. Open items

- Which legacy pages move to this service, and so which existing objects it uses, is set by the owner's phase documents in `Doc/Migration/`; none yet. The ticket table of the admin portal (`trouble_ticket`, in `admin_portal`) is used by the `Administration` service, not this one (ADR-018; `../Administration/database.md` section 2).

## 6. Keep this note current

Update it in the same change as the code: an existing table, procedure, function, view or query a feature starts (or stops) using, a re-scaffolded entity, something reported to the owner, or a settled or new open item. **Also update the Platform note**: `../Platform/schema-index.md` (counts and phases of this service) and, for a new rule, `../Platform/database.md`.
