# Migration

AcMECloud replaces an **existing system**, module by module and phase by phase: each phase moves a set of legacy pages (and the code behind them) into the new structure, a backend service with its endpoints (`Source/Backend`) and pages in one of the four frontend apps (`Source/Frontend`). This folder is about migrating the legacy system; it is not the `Migration` service (`AcMECloud.Migration`, port 5215). Decision: `Doc/Decisions/ADR-007-existing-database-migration.md`.

## The rule for the databases

The existing databases `admin_portal` (used by `Auth` and, since phase Admin 07, `Tickets`) and `AcmeCloud_SDB` (used by the other fourteen services) **are used exactly as they are and never changed**: no table, column, index, procedure, function, view or seed row is created, altered, dropped or "fixed", and their design is not reviewed. The new code uses the existing objects under their existing names, parameters and result columns. A missing, wrong or slow object is reported to the owner. Only `AcmeCloud_AuditLog` is AcMECloud's (the logger creates its tables). How the code does this: `.claude/skills/existing-database/SKILL.md`.

## Who does what

- **The owner creates and owns the phase folders and their content.** Each phase states which legacy project, pages or module are migrated and how.
- **Claude implements one phase at a time, only what its phase document says** (`.claude/skills/migration/SKILL.md`), then writes the phase log. It never starts a phase on its own, never goes beyond the phase's scope and never edits the owner's phase document except the status or log section it provides.

## Layout

Phases are grouped **per project** (one folder per legacy portal or module being migrated: `Admin`, later `HeadOffice`, `BranchOffice`, ...). Every project folder has the same shape:

```
Doc/Migration/
  README.md                       this file
  {Project}/                      one folder per project, for example Admin
    HISTORY.md                    the project's change history: one line per change of any phase, newest first, pointing to the phase's HISTORY.md (Claude)
    00-Analysis/ANALYSIS.md       the analysis of the legacy pages of the project: inventory, databases, defects, owner decisions, phase order
    {NN}-{Phase}/                 one folder per phase, numbered from 01 inside the project, for example Admin/03-HeadOffice
      PHASE.md                    the phase document (owner)
      API.md                      the API contract of the phase, when it has endpoints (Claude)
      LOG.md                      the phase log: what was built, the objects used, the checks and their results (Claude)
      DECISIONS.md                every question Claude asked during the phase and the owner's answer (Claude, the moment it is answered)
      HISTORY.md                  every change made to the phase, dated, newest first (Claude, with every change)
      SUMMARY.md                  the summary of the phase, written when the phase is complete (Claude)
      ...                         anything else the owner adds: screenshots, legacy notes, sample data descriptions
```

`Doc/Migration/Admin/02-Users-Roles-Rights` is the example of a complete phase folder.

**The phase records (MUST, kept by Claude in every phase folder):**

- **`DECISIONS.md`: the questions and the answers.** Every question asked of the owner while a phase is worked on (a choice between options, a clarification, a confirmation) is written down **as soon as it is answered**: the date, the question, the options offered, the answer **in the owner's words** (quoted, not reworded), and what it changed (code, database, documents, a decision record such as ADR-016). A question not answered yet is listed under "Open" with the date it was asked. Earlier answers are never edited: a later change of mind is a new entry that names the one it replaces.
- **`HISTORY.md`: the change history.** One entry per change, newest first: the date, what changed (backend, frontend, database, documents), why (the owner's request in their words, or the decision it follows), and the checks run with their results. Every change after the phase was built goes here too (a fix, a redesign, a new rule), so the folder always tells what the phase is today and how it got there. The same change gets one line in the project's `{Project}/HISTORY.md`.
- **`SUMMARY.md`: the phase summary.** Written when the phase is built and checked, and kept current until the owner accepts it: the status, what the phase delivers (pages, endpoints, database objects, rights), the checks and their results, the decisions that shaped it (pointing to `DECISIONS.md`), what is open or not tested, and how to use it. When the owner accepts the phase, the status and the date of acceptance are written in it.

A phase is named by its project and number, for example "Admin 03". A phase document (`PHASE.md`) has these sections; copy the shape of an existing one:

- a header with **Status** (Draft | Ready | In progress | Done) and **Owner**;
- **1. Source:** the legacy system, project and the pages / screens / modules migrated (paths in the legacy source);
- **2. Target:** the service(s) and the frontend app(s) and modules the pages move to;
- **3. Existing database objects:** the tables, procedures, functions, views and queries the pages use, with exact names (and, where known, parameters and result columns);
- **4. Endpoints and pages to build:** what each does, who may use it (the legacy `ModuleCode/ActivityCode`), and any behaviour that must differ from the legacy one (otherwise the legacy behaviour is kept);
- **5. Out of scope** and **6. Acceptance checks:** what is not part of the phase, and how the owner will accept it.

The phase log (`LOG.md`) records:

- what was built (endpoints, pages, tests);
- the existing objects used;
- the checks run and their results (a check that was not run is listed as not run);
- deviations;
- open questions for the owner.

## Projects and phases

### Admin (the legacy site-admin portal)

Analysis folder `Admin/00-Analysis/`: `ANALYSIS.md` (inventory, defects, owner decisions, phase order), `MENU.md` (every menu and its processes), `SERVICES.md` (**maintained**: per service, the menus, processes and endpoints with their status Planned / Built), `DATABASE-CHECK.md` (check of the local database). All phases are **Draft** until the owner sets them to Ready.

| Phase | Folder | Legacy pages | Target service(s) | App |
|---|---|---|---|---|
| Admin 01 | `Admin/01-SignIn` | portal sign-in, forgot password, logout | Auth | admin (`sso-login` was built, then put back to its earlier pages: `LOG.md` section 8) |
| Admin 02 | `Admin/02-Users-Roles-Rights` | User, User Role, User Rights, Change Password, My Account | Auth (ADR-012) | admin |
| Admin 03 | `Admin/03-HeadOffice` | Head Office list / add | Office | admin |
| Admin 04 | `Admin/04-BranchOffice-License` | Branch Office, Generate Licence, Download Key, Import Branches | Office | admin |
| Admin 05 | `Admin/05-Dashboard-Monitoring` | admin home, Branch Logged History, Branch Location Logged History, HO wise Branch List / Details / Count | Reports | admin |
| Admin 06 | `Admin/06-Country` | Country (State pages are copies of Country) | Masters | admin |
| Admin 07 | `Admin/07-Ticketing` | Reply Ticket | Tickets | admin |
| Admin 08 | `Admin/08-Software-Templates-Help` | Upload Product, Acme.erp Template, Help manuals | Tools | admin |
| Admin 09 | `Admin/09-DataSync-Tools` | Upload Voucher (Off-line) and Status, Clear Log, Acme Service | Tools | admin |
| Admin 10 | `Admin/10-Voucher-Database-Tools` | Delete Voucher, Execute Query (owner decides whether they are migrated) | Tools | admin |

Not migrated: `DownloadFile.ashx` (analysis D6).

### HeadOffice (the legacy head-office portal)

Legacy source: `D:\Bharath\Source\Back up\Sept\git portal\git portal 10-09` (owner, 2026-12-01). Analysis folder `HeadOffice/00-Analysis/`:
- `ANALYSIS.md`: the legacy head-office sign-in, the AcMECloud gaps, the proposed ADR-020 to ADR-022, and owner decisions HO-Q1 to HO-Q12.
- `DATABASE-CHECK.md`: the local `admin_portal` / `sdbinm` check and the gap analysis.
- `MENU.md`: the 148 head-office menu nodes, hide rules and rights catalogue.
- `SERVICES.md`: **maintained**.

| Phase | Folder | Legacy pages | Target service(s) | App |
|---|---|---|---|---|
| HeadOffice 01 | `HeadOffice/01-SignIn` | head-office sign-in, session, menu, change / forgot password, logout | Auth (+ shared resolver and portal claim) | `sso-login`, `head-office` |

Status of HeadOffice 01: **Ready, built**, waiting for the owner's live acceptance (`HeadOffice/01-SignIn/SUMMARY.md`). Later phases are written by the owner after phase 01 (proposal in `ANALYSIS.md` section 9).
