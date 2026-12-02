---
paths:
  - "Source/Backend/src/Services/*/*.Infrastructure/**/*.cs"
  - "Source/Backend/src/Shared/AcMECloud.Persistence/**/*.cs"
  - "Source/Backend/tools/scaffold-db.ps1"
  - "Doc/Migration/**/*.md"
---

# Database rules (loaded when a repository, a data-layer constant file, a scaffolded entity or a migration phase is opened)

`admin_portal` and `AcmeCloud_SDB` are the existing system's databases, used **exactly as they are** (ADR-007). Before code needs data, load `.claude/skills/existing-database/SKILL.md`. The rules that fail a review first:

- **Never create, alter, drop or fix anything in `admin_portal` or `AcmeCloud_SDB`**: no DDL, no seed rows, no script file, no EF Core migration. A missing, wrong or slow object is reported to the owner. Only exception: the owner's ADR-016, AcMECloud's own `acme_menu`, `acme_menu_right`, `acme_role_menu`, `acme_role_menu_right` tables and the `acme_menu_activity_view` view in `admin_portal` (`Source/Database/admin_portal/001-acme-menu.sql`), extended by ADR-022 with `acme_menu_visibility` and two `acme_menu` columns for the head-office menu (`002-acme-menu-head-office.sql`, run on the development `admin_portal` on 2026-12-01; the DBA runs it on each other environment); a change to them goes in those scripts (idempotent), never into an existing table. The head-office databases (`head_office.DB_NAME`) are existing system databases too, used the same way.
- Existing names are copied exactly: the procedure name in `StoredProcedure.cs`, its parameter names in `Params.cs` as the procedure declares them, existing query text in `QueryText.cs` unchanged (a concatenated value becomes a parameter, and the owner is told). Never inline in a repository.
- Mirror how the legacy code reads and writes: a procedure it called is called, not replaced by EF Core writes (unless the phase document says so).
- Entities come only from `tools/scaffold-db.ps1` against the existing database; generated files are never hand-edited (`.Config.cs` for model settings); `AcmeCloud_AuditLog` is never scaffolded.
- Lists: use the existing paging; if the existing object does not page or is slow, report it; repository paging only when the phase document allows it (backend 0.28).
- Every existing object a feature uses is recorded in `.claude/architecture/{S}/database.md` section 2.
