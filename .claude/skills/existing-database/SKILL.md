---
name: existing-database
description: "How AcMECloud code uses the EXISTING MySQL databases admin_portal (Auth, Administration, Masters) and AcmeCloud_SDB (the other thirteen services) exactly as they are: find the existing table, procedure, function, view or query, use it unchanged through scaffolded EF Core entities or Dapper (StoredProcedure.cs, Params.cs, QueryText.cs), re-scaffold when an entity is missing, record it in the service's database note. Never write DDL/DML scripts for SSO/SDB. Use whenever code needs data, a procedure call, a query, an entity or a re-scaffold."
---

# Existing database (AcMECloud)

`admin_portal` and `AcmeCloud_SDB` belong to the existing system being migrated (ADR-007). Their tables, procedures, functions, views and queries are used **exactly as they are**: their names, parameters and result columns. Only `AcmeCloud_AuditLog` is AcMECloud's, and only the logger (`MySqlLogSink`) creates its tables. This skill is a checklist; the detail lives in the files it names.

## Read first

1. The phase document in `Doc/Migration/{Project}/{NN}-{Phase}/` (it names the legacy pages and the existing tables, procedures and queries the phase uses) and `Doc/Migration/README.md`.
2. The service's `.claude/architecture/{S}/database.md` (existing objects already in use) and `.claude/architecture/Platform/database.md`.
3. `.claude/skills/backend-api-standards/references/sql-objects.md` (rules 0.24, 0.25, 0.28 as they apply to existing objects).
4. For a missing entity: `Doc/Backend/ScaffoldCommand.md`.

## Checklist

1. **Find the existing object** that holds or returns the data: from the phase document, the legacy source it names, the scaffolded entities (`AcMECloud.Persistence/Entities/Models/{Sdb,Sso}`), the service's `database.md`, or by asking the owner. Never guess a name and never design a replacement.
2. **Use it the way the existing system does.** If the legacy code wrote through a procedure, call that procedure (Dapper); do not replace it with EF Core writes, which would skip its logic, unless the phase document says so. EF Core on a scaffolded entity is for simple reads and writes the legacy code also did on the table directly.
3. **Procedure:** its exact name in `StoredProcedure.cs` (one constant, PascalCase name of what it does, XML doc with what it does and the action values it handles); its parameters in `Params.cs` **exactly as the procedure declares them** (`Params.Common` when two or more controllers use one, otherwise `Params.{Controller}`); pass every parameter it declares (null for an empty value); an action value is a `DefaultNumber` member, never a literal.
4. **Query text:** copy the existing system's query into `QueryText.cs` **unchanged**. If it concatenated a value into the text, make that value a named parameter, change nothing else, and **tell the owner** (it is a change of the legacy code). Never write new SQL against SSO/SDB unless the phase document asks for it.
5. **Results:** map the columns the object returns, under their existing names, to a Result DTO (`MatchNamesWithUnderscores` maps snake_case; a column that does not map by name is mapped in the repository, never by adding an alias to a copied query). Entities never leave the repository.
6. **Entity missing?** Re-scaffold from the existing database: add the existing table name to `Source/Backend/tools/scaffold-tables/sdb.txt` (or `sso.txt` for Auth), then run `Source/Backend/tools/scaffold-db.ps1 -Database sdb|sso` (after `dotnet tool restore`), against a development copy the owner named. Never hand-edit a generated file; a hand-written model setting goes in `AcMECloud{Sdb|Sso}DbContext.Config.cs`. Never scaffold `AcmeCloud_AuditLog`.
7. **Lists (rule 0.28):** use the existing procedure or query as it pages (or does not). If it does not page, sort or search on the server, or is slow, report it; paging in the repository is allowed only when the phase document allows it.
8. **Record it** in `.claude/architecture/{S}/database.md` section 2 (object, kind, exact name, parameters, result columns used, the endpoint or repository that calls it, the phase) and the count in `Platform/schema-index.md`.

## Stop and report to the owner (never fix it yourself)

An existing object that is missing, has a different name or parameters than the phase document says, returns the wrong data, is slow, has no index the query needs, builds dynamic SQL from a value we pass, or would need a new column, table, procedure, index or seed row. Say what you found and what the feature would need; carry on only with what the owner answers.

## Must not

- Write, run or commit any `CREATE`, `ALTER`, `DROP`, `RENAME`, `TRUNCATE`, `GRANT` or seed `INSERT` against `admin_portal` or `AcmeCloud_SDB`, or a script file for them; add an EF Core migration, `EnsureCreated` or `Migrate`.
- Rename, "correct" or re-style an existing name (in SQL or in a `StoredProcedure.cs` / `Params.cs` value), review or comment on the existing database design, or change what a copied query does.
- Write SQL text, a procedure name or a parameter name inline in a repository.
