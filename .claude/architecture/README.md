# Architecture notes (knowledge base)

How the system is built today, written from the real code. They are the first thing to read before changing anything and **the last thing to update when you change it**. Every Claude file of this repository lives in this repository-root `.claude/` folder (skills and these notes), and the one instruction file is the root `CLAUDE.md`; the sub-projects (`Source/Frontend`, `Source/Backend`) have none of their own. Documents for people (stack, commands, ports) are in `Doc/`; the owner's migration phases are in `Doc/Migration/`.

There are two levels, the same way for every API:

1. **One folder per API service**, holding that service's own notes in three files: `backend.md`, `database.md`, `frontend.md`. They are reference notes, not skills: nothing auto-loads them, `CLAUDE.md` and the skills point to them.
2. **`Platform/`**, the overall notes of the whole system (`Platform/backend.md`, `Platform/database.md`, `Platform/frontend.md`), for what belongs to no single service: the gateway, the shared projects, the request flow, JWT, logging, the database plumbing and the rules for using the existing databases, and how the four React apps are built.

```
CLAUDE.md                       the one instruction file (backend and frontend): standards to load, commands, working agreements
Doc/                            README.md index, Frontend/README.md, Backend/README.md, Backend/ScaffoldCommand.md (EF Core scaffold of the two existing databases), Migration/README.md (the owner's phase folders), Decisions/README.md, Tooling/Graphify.md (the local code graph; `.graphifyignore` and `scripts/setup-graphify.ps1` at the repo root; it finds code, these notes hold the rules)
.claude/
  architecture/
    README.md                   this file
    Platform/backend.md         overall: .NET 10 microservices behind the YARP gateway, shared projects, request flow, ResultArgs, JWT, logging, settings, ports, open items
    Platform/database.md        overall: MySQL databases (existing admin_portal and AcmeCloud_SDB used as they are, owned AcmeCloud_AuditLog), EF Core entities (scaffolded from the existing databases) and Dapper with QueryText.cs / StoredProcedure.cs / Params.cs, audit tables, open items
    Platform/frontend.md        overall: the four React apps (sso-login, admin, head-office, branch-office): stack, layout, data layer, SSO, components, rules in force, open items
    Platform/service-index.md   one row per service: endpoint count, tests, state
    Platform/schema-index.md    one row per database and service: counts of the existing objects in use, phases
    Platform/api-usage.md       one row per service: which app calls it and for what
    Auth/            {backend,database,frontend}.md   port 5205  /auth            (issues the tokens; users, roles and rights, ADR-012; called by admin and sso-login)
    Masters/         {backend,database,frontend}.md   port 5206  /masters
    Finance/         {backend,database,frontend}.md   port 5207  /finance
    Investments/     {backend,database,frontend}.md   port 5208  /investments
    Budget/          {backend,database,frontend}.md   port 5209  /budget
    Assets/          {backend,database,frontend}.md   port 5210  /assets
    Payroll/         {backend,database,frontend}.md   port 5211  /payroll
    Reports/         {backend,database,frontend}.md   port 5212  /reports
    Utilities/       {backend,database,frontend}.md   port 5213  /utilities
    Office/          {backend,database,frontend}.md   port 5214  /office
    Migration/       {backend,database,frontend}.md   port 5215  /migration
    Tools/           {backend,database,frontend}.md   port 5216  /tools
    Tickets/         {backend,database,frontend}.md   port 5217  /tickets
    Administration/  {backend,database,frontend}.md   port 5218  /administration
    Common/          {backend,database,frontend}.md   port 5219  /common          (an ordinary service, not the shared projects)
    Mapping/         {backend,database,frontend}.md   port 5220  /mapping
  skills/                       each skill: SKILL.md (rules and checklist) + references/ (templates and detail, read only when needed)
    backend-api-standards/      coding rules for every backend change
    frontend-standards/         coding rules for the frontend
    existing-database/          using the existing tables, procedures, functions, views and queries as they are; re-scaffold
    migration/                  implementing one migration phase from its document in Doc/Migration
    security-review/            OWASP / API Top 10 checklist for this stack
    microservice-scaffold/      creates (and removes) a backend service, including its notes folder
  rules/                        short path-scoped rules, loaded only when Claude touches a matching file (backend, database, frontend, security)
  agents/                       subagents that read the heavy standards in their own context: standards-reviewer, security-reviewer, doc-sync
  commands/                     slash commands for recurring work: /new-endpoint, /pre-release-check
Source/Tests/                   test assets that are not xUnit: E2E/{S}/{feature}/*.ps1, Database/{S}/{feature}/*.sql, Performance/
```

The gateway (`AcMECloud.Gateway`, port 5200) has no folder of its own: it is covered by `Platform/backend.md`. The four frontend apps have no folder of their own either: they are not one app per API (any app calls any service), so they are covered by `Platform/frontend.md`, and each service's `frontend.md` says which app uses it.

## What each file of a service folder covers

| File | Covers (paths from the repo root) |
|---|---|
| `{S}/backend.md` | `Source/Backend/src/Services/{S}/` and `Source/Backend/tests/Services/{S}/`: identity (port, gateway prefix, Swagger document, log name, database, file folder), projects and namespaces, the feature skeleton, registrations, the endpoint table (section 4), settings, tests, run commands, open items |
| `{S}/database.md` | the MySQL side of the service: its existing database, the existing tables, stored procedures, functions, views and queries its features use, with exact names and parameters (section 2), `QueryText.cs` / `StoredProcedure.cs` / `Params.cs` of its Infrastructure project, its scaffolded entities, its audit and log tables, open items |
| `{S}/frontend.md` | which of the four apps call the service, with the `API_PREFIX` key, modules, pages, routes, services and gaps |
| `{S}/endpoints.md`, `{S}/tests.md`, `{S}/features.md`, `{S}/objects.md`, `{S}/pages.md` | **none yet.** When a catalogue section of a layer note grows large, move it to its own companion file (`endpoints.md` = section 4 of `backend.md`; `tests.md` = section 6; `features.md` = section 3; `objects.md` = section 2 of `database.md`; `pages.md` = section 2 of `frontend.md`), leave the numbered heading and a pointer in the layer note, and add the file to this table |
| `Platform/service-index.md`, `Platform/schema-index.md`, `Platform/api-usage.md` | the three per-service index tables of the Platform notes: the service index of `backend.md` section 3.1, the database index of `database.md` section 2.0, "API usage per service" of `frontend.md` |

| Platform (overall) layer | Code it covers (paths from the repo root) | Notes file |
|---|---|---|
| Backend | `Source/Backend/{src/Gateway,src/Shared,tests/Gateway,tests/Shared}/`, `Source/Backend/{.editorconfig,Directory.Build.props,AcMECloud.slnx}` | `Platform/backend.md` |
| Database | `Source/Database/README.md` (a pointer: no scripts), `Source/Backend/src/Shared/AcMECloud.Persistence/` (contexts, entities, Dapper handler), `Source/Backend/tools/scaffold-db.ps1`, `Source/Backend/src/Shared/AcMECloud.Core/Extension/SerilogExtension.cs` (audit tables) | `Platform/database.md` |
| Frontend | `Source/Frontend/{sso-login,admin,head-office,branch-office}/` (the shared app code that every app copies, reference app `admin`: components, data layer, tooling, and the list of apps and ports) | `Platform/frontend.md` |

The tests (`Source/Backend/tests/`; no frontend app has tests or mocks; the development-only Component Library is in `Platform/frontend.md`) are covered inside the note of the code they test.

## Updating together: a service note and the Platform note

A fact lives in two places: in the note of the service it belongs to (the detail) and in the `Platform` note that summarises all services (the index, the shared rule). **Change both in the same change, never only one.** The service notes are copies of one template, so a Platform change that touches what every service restates is made in all sixteen service notes the same way.

### A service changes -> its own note and the Platform note

| You change in service `{S}` | Update in `{S}/` | Also update in `Platform/` and elsewhere |
|---|---|---|
| An endpoint (controller, action, route, DTO, procedure it calls) | `backend` section 4 (endpoint table) | `Platform/service-index.md` (endpoint count of `{S}`); `Platform/backend.md` section 3 when it introduces a new pattern |
| Port, gateway prefix, Swagger document, log name, launch profile | `backend` section 1 | `Platform/backend.md` sections 0 (diagram), 1.2 and 1.4 (ports, next free port); `API_PREFIX` of the four apps; `Doc/README.md`, `Doc/Backend/README.md`, root `README.md`, the port tables of `microservice-scaffold` and `backend-api-standards` section 19 |
| A setting, environment value, dependency or DI registration | `backend` sections 3 and 5 | `Platform/backend.md` sections 1.2 and 2.8 when it differs from the other services or is new for all; the same line in every other service note that restates it |
| A test project or test | `backend` section 6 | `Platform/backend.md` section 1.5 and the test column of `Platform/service-index.md` |
| An existing table, view, procedure, function or query a feature starts (or stops) using, or a re-scaffold | `database` section 2 | `Platform/schema-index.md` (counts, phases) and, for a new rule, `Platform/database.md` sections 3 and 5; the phase log in `Doc/Migration/{Project}/{NN}-{Phase}/` |
| `QueryText.cs`, `StoredProcedure.cs` or `Params.cs` of `{S}` | `database` section 3 | `Platform/database.md` section 3 only when a convention changed |
| A frontend module, page, route, service or type that calls `{S}` | `frontend` section 2 | `Platform/api-usage.md` (the row of `{S}`), and `Platform/frontend.md` "Layout" when a new module appears |
| An open item is settled or raised | the item in `{S}/` | the same item in the Platform open-items list (`backend` section 7, `database` section 6, `frontend` "Open items") |
| A service is added or deleted | create or delete its folder | all of the above, see the `microservice-scaffold` skill |

### Platform changes -> every service note that restates it

| You change in `Platform/` | Update in `Platform/` | Also update in every `{S}/` |
|---|---|---|
| A shared backend project (`BaseController`, `ResultArgs`, middleware, `Params.Common` shape, message catalog, the standard `ServiceExtension` registrations) | `backend` sections 1.1, 2 | `backend` section 3 (what exists, registrations) |
| Settings keys, JWT, SMTP, file handler, CORS | `backend` sections 2.5 to 2.9 | `backend` section 5 |
| Logging or the audit tables | `backend` 2.7, `database` 2.1 | `database` section 4 |
| Database, existing-object, naming, scaffold or `ActionId` rules | `database` | `database` sections 1 to 3 |
| A shared frontend component, the data layer, a rule F-n, the environment files | `frontend` | `frontend` of each service whose screens use it |
| A new shared decision (for example the SSO code exchange) | the open-items list and `Doc/Decisions/` | the open item in each service note that mentions it |

### How to check before you finish

1. Search for the thing you changed: `grep -rn "<term>" .claude/architecture` (a port, a route, a setting name, an existing table or procedure, an `API_PREFIX` key) and make sure every hit still tells the truth.
2. The three index tables of `Platform` (`Platform/service-index.md`, `Platform/schema-index.md`, `Platform/api-usage.md`) must match the real code: endpoint counts, existing objects in use, and which app calls each service.
3. If a document in `Doc/` or a port table also states it, update that too (see the list at the end of this file).
4. If the code and a note disagree, the code wins: fix the note and say so.

## Rules

1. **Update the notes with the change, in both places.** A change to a service is recorded in that service's own `backend`, `database` or `frontend` note **and** in the matching `Platform` note (its index, ports, shared rule); a change to something shared (gateway, shared project, shared component, database rules) is recorded in the `Platform` note **and** in every service note that restates it. The tables in "Updating together" say which sections. Update the document in `Doc/` that describes it as well. If the code and a note disagree, the code wins: fix the note.
2. **Nothing enforces this automatically.** There is no hook and no CI check on the notes; it is a working agreement (root `CLAUDE.md`). Check it before you finish a change.
3. **A new service gets its folder in the same change** (`architecture/{S}/{backend,database,frontend}.md`), copied from an existing service folder and adapted; a deleted service loses its folder (`microservice-scaffold` skill). Add it to the tree above, to the port tables (`microservice-scaffold`, `backend-api-standards` section 19, `Platform/backend.md` section 1.2, `Doc/README.md`, `Doc/Backend/README.md`, the root `README.md`) and to `API_PREFIX` in the four apps.
4. To cover a new code folder that no note covers, add it to the tables above and to the matching note.
5. **Backend work comes with its tests and its notes** (`backend-api-standards` rules 0.23 and 0.24): a new controller, action, service or validator has its tests in `Source/Backend/tests/` in the same change, and every existing table, procedure or query it uses is recorded in the service's `database.md` in the same change. Nothing is ever created or altered in `admin_portal` / `AcmeCloud_SDB`.
6. **Nothing is invented.** A service note says "none yet" or "to be supplied by the owner" until the code or the owner says otherwise.

## Skills and documents

- `skills/backend-api-standards/SKILL.md`: coding rules for every backend change (controller, service, repository, validator, query, stored procedure call, tests), including the build-enforced `Source/Backend/.editorconfig`. Section 19 lists the decisions of this solution and section 20 the known deviations in existing code.
- `skills/frontend-standards/SKILL.md`: coding rules for every frontend change.
- `skills/microservice-scaffold/SKILL.md`: creates a new backend service (projects, ports, appsettings, solution and gateway entries, notes folder, `API_PREFIX` key). Its port table and the port tables in `Doc/README.md` and `Doc/Backend/README.md` must stay in step with `Platform/backend.md` section 1.2.
- `skills/existing-database/SKILL.md`: how code uses the existing databases as they are; `skills/migration/SKILL.md`: how one migration phase is implemented (`Doc/Migration/README.md`).
- `Source/Database/README.md`: a short note on the three databases (no scripts live in the repository).
- `Doc/Decisions/README.md`: the decisions taken for this project (ADR list).
