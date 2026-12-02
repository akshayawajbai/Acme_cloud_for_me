# Phase HeadOffice 01 History: every change, newest first

One entry per change: what changed, why (the owner's request or the decision, see `DECISIONS.md`), and the checks run. Format: `Doc/Migration/README.md`, "The phase records".

## 2026-12-01 · Database operations run, account created, one sign-in error, live checks
- **Request:** D-HO01.5 (quoted in `DECISIONS.md`).
- **Database:**
  - Operations 1 (`sdbinm` clean-up), 2 (central tables) and 3 (147 entries, 56 rules) ran separately, each with backup and target checks and full validation.
  - The account `acme_ho_auth` was created (least privilege, checked); the user secrets were written.
  - The temporary databases were dropped.
- **Backend:** a head-office sign-in refusal is always the generic 401. Tests adapted.
- **Documents:**
  - `PHASE.md` is Ready (SslMode `Required`, resolver name); `DECISIONS.md` D-HO01.5; `PROPOSED-SQL.md` "Executed"; `LOG.md`; `SUMMARY.md`.
  - The architecture notes and `CLAUDE.md` now say the sign-in and the scripts as they are.
- **Checks:**
  - Build 0 warnings, 0 errors; 1 801 tests passed.
  - Live checks through the gateway (`LOG.md` section 5).
  - The real-password sign-in is left to the owner.

## 2026-12-01 · Phase built: backend, frontend, tests, reviews (database operations waiting for confirmation)
- **Request:** "Approve Head Office Phase 01 and Start Implementation" (D-HO01.4).
- **Database:**
  - Dry run in `acme_dryrun_ho01_20261201` passed: 147 entries, 0 differences from the legacy sitemap, 56 rule rows, SDBINM sees 124; both rollbacks tested.
  - Backups made and verified: `D:\AcMECloudBackup\sdbinm-acme-objects-20261201.sql` (restored into `acme_restorecheck_sdbinm_20261201`) and `admin_portal-acme-before-002-20261201.sql`.
  - **Incident:** two rollback statements reached the real `admin_portal` during the dry run. Both failed harmlessly, and nothing changed (checked and recorded in `PROPOSED-SQL.md`).
  - `Source/Database/admin_portal/002-acme-menu-head-office.sql` is written from the dry-run-tested SQL, **not run**.
  - Nothing was run on `admin_portal` or `sdbinm`, and the account `acme_ho_auth` is not created.
- **Backend:**
  - The portal claim and the `[PortalAccess]` filter, its inspector, and a coverage test in all 16 API test projects.
  - The head-office connection factory: `DB_NAME` validated, reserved database names and SslMode None refused, no fallback.
  - The Auth head-office sign-in, session, rights, menu and Change Password.
  - Both access services refuse non-Admin portals (closes the RoleId 1 gap).
  - `UserSecretsId`, and `HeadOfficeDatabase` placeholders.
- **Frontend:**
  - Shared, in all four apps: four-level menus with folder trails, and `portal` / `organizationCode` in the session.
  - `sso-login`: Head Office Code, User Name and Password; the e-mail forgot / reset pages removed.
  - `head-office`: Change Password.
- **Documents:** `API.md`, `LOG.md`; the architecture notes are synced by the doc-sync agent.
- **Checks:**
  - `dotnet build --no-incremental`: 0 warnings, 0 errors.
  - `dotnet test`: 1 801 passed, 0 failed.
  - `npm run check` passes in all four apps.
  - F-15: the shared files are identical.
  - Security review: no weakness in the isolation. Two fixes made (reserved database names, SslMode None). Two items for the owner: the local secrets in `appsettings.Development.json`, and that the 503 answer reveals active head offices.
  - Standards review: eight findings. Fixed: the test summaries, the log templates, the SwitchRole tests, the unused `HeadOfficeExistsAsync`, the script now in the repository, and the notes. Kept and reported: the legacy rights rule sits in the repository, mirroring the admin portal, whose rights are evaluated in its SQL; and the sign-in page has no invalid-submit toast, as in the admin portal's login.
  - **Not run:** the live acceptance checks (they need the database operations and the user secrets).

## 2026-12-01 · The owner's architecture decisions recorded; SQL, ADRs and phase scope finalised for approval
- **Request:** the owner's decisions on HO-Q2, Q3, Q5, Q6, Q7, Q8, Q9, Q11 and Q12, and part of Q4 (D-HO01.3), with "Do not execute DROP, ALTER, INSERT or UPDATE statements until I explicitly approve the reviewed SQL."
- **Documents:**
  - `DECISIONS.md`: D-HO01.3, plus the open questions HO-Q4a, Q12a, Q15 to Q20.
  - `PHASE.md`: the final scope, user-secrets commands, implementation order. Still Draft.
  - `PROPOSED-SQL.md`: three operations, each with pre-checks, backup, validation and rollback. The per-code menu rules became data (`acme_menu_visibility`).
  - ADR-020, ADR-021, ADR-022: new files in `Doc/Decisions/`, status Proposed.
  - `ANALYSIS.md` sections 6, 7 and 10: decided architecture, inventory of the 38 protected actions, PASSWORD_STATUS.
  - `MENU.md` section 2: rule codes and exact conditions. **R3 corrected:** the Receipt Module is hidden only outside SDB/BOS. Section 4 updated, with the expected `sdbinm` result.
  - `SERVICES.md`: no head-office forgot password; Admin-only actions.
  - `DATABASE-CHECK.md` section 7: the `sdbinm` objects verified unused.
- **Database:** read-only checks only. On the `sdbinm` `acme_` objects: dependencies, data, timestamps; all unused. The Auth API is back on `admin_portal`.
- **Checks:**
  - The seed and rules were generated from `MENU.md`: 147 entries (10 / 43 / 86 / 8 by level; 129 pages, 18 folders), unique codes of at most 58 characters, 40 rules giving 56 rows on 42 entries.
  - A simulation of the legacy rules for SDBINM gives 124 visible and 23 hidden, matching the legacy code read line by line.
  - No `SELECT *` on `acme_menu` in any `QueryText.cs`.
  - **The SQL has not been executed** (HO-Q17 asks for a dry run).

## 2026-12-01 · Analysis rechecked against the owner's legacy source
- **Request:** "Use this folder as the primary legacy source reference ... Recheck any earlier findings that were based on a different source copy." (D-HO01.2)
- **Documents:** `ANALYSIS.md` (source, line numbers, accounting year, section 8 "Legacy source copies and the recheck"), `MENU.md` (source, hide-rule lines), `DATABASE-CHECK.md` (the owner's findings checked, mandatory vs business-only records), `PROPOSED-SQL.md` (new).
- **Checks:** a file-by-file comparison with whitespace ignored, and a method-by-method comparison of the menu and rights code. The SQL in `PROPOSED-SQL.md` was generated from `MENU.md` (147 entries, unique codes, at most 58 characters), but **not run**.

## 2026-12-01 · Head Office analysis and Phase 01 draft
- **Request:** the owner's Head Office migration brief (D-HO01.1): analysis only; no code, settings or database change.
- **Documents:** `Doc/Migration/HeadOffice/HISTORY.md`, `00-Analysis/{ANALYSIS,DATABASE-CHECK,MENU,SERVICES}.md`, `01-SignIn/{PHASE,DECISIONS,HISTORY}.md`; the project table in `Doc/Migration/README.md`; the open decisions in `Doc/Decisions/README.md`.
- **Database:** read-only queries on `admin_portal` and `sdbinm` (no password value read).
- **Found and reported:** the `acme_` objects that the earlier run of `001-acme-menu.sql` on `sdbinm` created there (`DATABASE-CHECK.md` section 7, HO-Q10). They are not removed yet.
- **Checks:** none on code (no code changed).
