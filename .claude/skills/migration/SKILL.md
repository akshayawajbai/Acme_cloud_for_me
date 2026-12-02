---
name: migration
description: "How to implement one migration phase of AcMECloud: read the phase document the owner wrote in Doc/Migration/{Project}/{phase}, read the legacy source it names, map its pages to a service, endpoints, a frontend app and pages, build them with the existing databases used as they are, update the notes and write the phase log. Use when asked to implement, continue or check a migration phase or module."
---

# Migration phase (AcMECloud)

AcMECloud replaces an existing system module by module. The owner writes each phase in `Doc/Migration/{Project}/{NN}-{Phase}/` (`Doc/Migration/README.md`); Claude implements **one phase at a time, and only what its document says**.

## Steps

1. **Read the phase document** (`Doc/Migration/{Project}/{NN}-{Phase}/PHASE.md`, with the project analysis in `Doc/Migration/{Project}/00-Analysis/ANALYSIS.md`, or the file the owner names) and `Doc/Migration/README.md`. If the document is missing, incomplete or contradicts itself (no target service, no list of pages, an existing object not named), ask the owner before writing code.
2. **Read the legacy source it names** (project, pages, code-behind, queries, procedures called). Note every existing table, procedure, function, view and query each page uses, with exact names and parameters.
3. **Map** each legacy page to: the target service and its endpoints (controller, actions, DTOs), the frontend app (`sso-login`, `admin`, `head-office`, `branch-office`) and its module and pages, and the existing database objects. Check the map against the phase document; anything outside it is out of scope.
4. **Build**, following the standards for each part:
   - data: `.claude/skills/existing-database/SKILL.md` (existing objects used as they are; never create or alter anything in `admin_portal` / `AcmeCloud_SDB`);
   - backend: `.claude/skills/backend-api-standards/SKILL.md` (with tests in the same change);
   - frontend: `.claude/skills/frontend-standards/SKILL.md`;
   - security-relevant parts: `.claude/skills/security-review/SKILL.md`.
   Keep the legacy behaviour (rules, messages' meaning, calculations) unless the phase document says otherwise; report a legacy bug instead of fixing it silently.
5. **Prove it:** `dotnet build AcMECloud.slnx --no-incremental` (0 warnings), `dotnet test AcMECloud.slnx`, `npm run check` in every app touched, then the acceptance checks of the phase document. A check that could not be run is reported as not run.
6. **Review and notes:** run the `standards-reviewer` agent (and `security-reviewer` when user data, sign-in or files are involved), then `doc-sync`, so the service notes (`.claude/architecture/{S}/{backend,database,frontend}.md`, existing objects in `database.md` section 2) and the Platform indexes match.
   Also set the status of the phase's endpoints in `Doc/Migration/{Project}/00-Analysis/SERVICES.md` (Planned → Built, with the real action name; Changed or Dropped with the reason) and add a row to its change log.
7. **Write the phase log** the phase document or `Doc/Migration/README.md` ("Layout") asks for (`LOG.md` next to the phase document): what was built, the endpoints and pages, the existing objects used, the checks and their results, deviations, open questions for the owner.
8. **Write the phase summary** (`SUMMARY.md` next to the phase document) when the phase is built and checked: status, what it delivers, the checks and results, the decisions (pointing to `DECISIONS.md`), what is open or not tested, how to use it. Keep it current until the owner accepts the phase, then write the acceptance date in it.

## Phase records (MUST, every phase, all the time)

Every phase folder keeps three records next to `PHASE.md` (the example is `Doc/Migration/Admin/02-Users-Roles-Rights`; the format is in `Doc/Migration/README.md`, "The phase records"):

- **`DECISIONS.md`:** write down **every question you ask the owner** while working on the phase (an `AskUserQuestion`, a clarification, a confirmation) **as soon as the owner answers**: the date, the question, the options offered, the answer **in the owner's words** (quoted), and what it changed. A question still unanswered goes under "Open" with its date. Never edit an earlier answer; a change of mind is a new entry that names the one it replaces.
- **`HISTORY.md`:** add an entry, newest first, **with every change** to the phase, including every fix, redesign or rule change after it was built: the date, what changed (backend, frontend, database, documents), why (the owner's request in their words, or the decision it follows), and the checks run with their results. Add the same change as one line to the project's `Doc/Migration/{Project}/HISTORY.md`.
- **`SUMMARY.md`:** step 8.

A change that belongs to no phase (a shell, theme or tooling change asked for while a phase is open) goes into the `HISTORY.md` of the phase being worked on and the project history, so nothing done for the owner goes unrecorded. Before you finish any piece of work, check that its question, its answer and its change are in these files.

## Must not

- Go beyond the phase's scope (no "while I'm here" pages, endpoints or refactors), start the next phase, or edit the owner's phase document other than a status or log section it provides.
- Create, alter or drop any object in `admin_portal` or `AcmeCloud_SDB`, or work around a missing object; stop and report instead.
- Commit unless asked.
