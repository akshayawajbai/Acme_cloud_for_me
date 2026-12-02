# ADR-007: Migration from the existing system on its existing databases

- **Date:** 2026-11-25
- **Decided by:** the owner
- **Status:** Accepted. Supersedes in part ADR-006 (the parts on creating tables and procedures by numbered scripts, the naming rules for new objects, the script folders and the open key-type / shared-table questions) and, through it, what was left of ADR-004 on the database.
- **Source:** the owner's instruction to change the project from "we own the database and write numbered scripts" to "we migrate from an existing system and use its existing databases exactly as they are".

## Context

The skeleton assumed AcMECloud would design its own MySQL tables and procedures and keep them as numbered scripts in `Source/Database` (ADR-006). AcMECloud is in fact the migration of an existing system: the databases `admin_portal` and `AcmeCloud_SDB` already exist, with the existing system's tables, stored procedures, functions, views and queries, and the new code must work on them as they are while the system is moved over module by module.

## Decision

1. **Existing databases, used as they are.** `admin_portal` (used by `Auth` only) and `AcmeCloud_SDB` (used by the other fourteen services) are the existing system's. AcMECloud does **not** create, alter, drop or fix anything in them: no table, column, index, procedure, function, view or seed row; it does not review their design. The new code uses the existing objects exactly as they are (their names, parameters, result columns), through EF Core entities scaffolded from the existing databases and Dapper calling the existing procedures and the existing query text.
2. **No SQL scripts in the repository.** `Source/Database/1.GoLiveScript/` and `Source/Database/2.Script/` (with `001_Setup_CreateDatabases.sql`) are deleted; `Source/Database/README.md` is a short note. A missing, wrong or slow existing object is reported to the owner, never created or changed.
3. **Names.** The names of existing objects are the existing system's, copied exactly into `StoredProcedure.cs`, `Params.cs` and `QueryText.cs`. Our conventions apply only to our C# constants and to `AcmeCloud_AuditLog`.
4. **`AcmeCloud_AuditLog` is AcMECloud's**: only the logger (`MySqlLogSink` in `AcMECloud.Core`) creates its `{logname}_audit_log` / `*_logs` tables, on its first write. Unchanged.
5. **Module-by-module migration.** The owner writes each phase in `Doc/Migration/` (the phase folders and their content are the owner's: which legacy project, pages or module are migrated and how). Claude implements one phase at a time in the new structure, only what the phase document says, and writes the phase log.

## Consequences

- backend-api-standards rules 0.24, 0.25 and 0.28 are rewritten with their numbers kept (rules that no longer apply are marked so, kept for numbering); the `database-change` skill and the `/new-db-change` command are replaced by the `existing-database` and `migration` skills; the database rule file, the agents, the architecture notes, `CLAUDE.md`, the root `README.md` and the `Doc/` pages follow; the XML comments of `StoredProcedure.cs`, `QueryText.cs` and `Params.cs` of the fifteen services are rewritten (no behaviour change).
- Every existing object a feature uses is recorded in that service's `.claude/architecture/{S}/database.md`.
- Lists use the paging the existing objects offer; one that does not page is reported, and paging in the repository is allowed only when the phase document allows it.
- No longer open (they are the existing system's): the key type, table prefixes, shared SDB tables, audit columns, money and date types.
- Newly open: how the existing system stores and checks passwords; where the SSO one-time code lives, since no table may be added to `admin_portal` (`.claude/architecture/Platform/database.md` section 5).
- Risks accepted: the new code inherits the existing objects' behaviour and performance; the scaffold of a large existing database produces many entities.
