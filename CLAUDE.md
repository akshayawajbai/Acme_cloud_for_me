# AcMECloud

A .NET 10 microservice backend (`Source/Backend`: a YARP gateway and sixteen services - Auth, Masters, Finance, Investments, Budget, Assets, Payroll, Reports, Utilities, Office, Migration, Tools, Tickets, Administration, Common, Mapping - on MySQL 8.x with database-first EF Core entities for simple CRUD and Dapper with stored procedures for lists and heavy queries; three databases: `admin_portal` for Auth, Administration and Masters (ADR-018) and `AcmeCloud_SDB` for the other thirteen, which are the **existing system's databases, used exactly as they are and never changed**, and `AcmeCloud_AuditLog`, AcMECloud's own, for audit and log tables; fourteen are empty skeletons today, Auth holds the sign-in and user management of phases Admin 01 and 02, Administration the Reply Ticket page of phase Admin 07) and four React apps (`Source/Frontend/{app}`: `sso-login`, `admin`, `head-office`, `branch-office`; Vite, TypeScript, Tailwind 4, TanStack Query and Table) that share one copy of the app code and may call any service through the gateway. **AcMECloud migrates an existing system module by module:** the owner writes each phase in `Doc/Migration/{Project}/`, and Claude implements one phase at a time, only what its document says. No SQL script lives in the repository, except the owner's exception of ADR-016 (`Source/Database/admin_portal/001-acme-menu.sql`: AcMECloud's own `acme_` menu and access-level tables inside `admin_portal`). Documents are in `Doc`, everything for Claude Code in `.claude`. This is the only `CLAUDE.md`; there is none in a sub-folder.

## Layout

```
Doc/                 documents of the frontend and the backend (Doc/README.md is the index, with the ports table; Doc/Decisions/README.md the decisions; Doc/Migration/ the owner's migration phases)
.claude/skills/      backend-api-standards, frontend-standards, existing-database, migration, security-review, microservice-scaffold (each: SKILL.md + references/ read only when needed)
.claude/rules/       short path-scoped rules (backend, database, frontend, security), loaded when a matching file is opened
.claude/agents/      standards-reviewer, security-reviewer, doc-sync: run them on a diff, they read the heavy standards in their own context
.claude/commands/    /new-endpoint, /pre-release-check
.claude/architecture/  knowledge base: the overall notes in `Platform/{backend,database,frontend}`, plus one folder per service ({S}/{backend,database,frontend}.md)
Source/Frontend/     four apps: sso-login (the sign-in app of head-office and branch-office), admin (reference app of the shared code; signs in by itself, ADR-012), head-office, branch-office; each with src/app shared and src/modules features
Source/Backend/      AcMECloud.slnx   src/{Gateway/AcMECloud.Gateway, Services/{S}/AcMECloud.{S}.{API,Application,Infrastructure}, Shared/AcMECloud.{Core,Persistence,Unified}}, tests/{Gateway,Shared,Services/{S}}
                     src/Shared/AcMECloud.Persistence/Entities/{Data (AcMECloudSdbDbContext, AcMECloudSsoDbContext + .Config.cs), Models/{Sdb,Sso}} (scaffolded from the existing databases, never hand-edited), Handlers/ (Dapper)
                     tools/scaffold-db.ps1 (re-scaffolds the entities of the tables in tools/scaffold-tables/{sdb,sso}.txt)   .config/dotnet-tools.json (local dotnet-ef 10)
Source/Database/     README.md, and admin_portal/001-acme-menu.sql (ADR-016: AcMECloud's own acme_ menu and access-level tables) and 002-acme-menu-head-office.sql (ADR-022: the head-office menu, PORTAL 1, and its visibility rules); the only scripts
Source/Tests/        E2E/{S}/{feature}/*.ps1, Database/{S}/{feature}/*.sql (read-only checks), Performance/ (test assets that are not xUnit; the xUnit tests are in Source/Backend/tests)
scripts/             setup-graphify.ps1 (installs Graphify and builds the local code graph graphify-out/, ignored by Git; what it indexes: .graphifyignore)
```

`AcMECloud.Common` (`src/Services/Common`, port 5219, database `AcmeCloud_SDB`) is an **ordinary microservice**, not one of the shared projects `AcMECloud.Core`, `AcMECloud.Persistence`, `AcMECloud.Unified` (`src/Shared`).

## Mandatory standards (read before writing code)

| When you are about to... | First load and follow |
|---|---|
| Add or change **any backend endpoint, controller, service, repository, DTO, validator, query, stored procedure call or test** | `.claude/skills/backend-api-standards/SKILL.md` |
| **Create, rename or delete a backend service** | `.claude/skills/microservice-scaffold/SKILL.md` |
| Add or change **anything in the frontend** | `.claude/skills/frontend-standards/SKILL.md` |
| Use **any table, view, stored procedure, function or query** of `admin_portal` / `AcmeCloud_SDB`, or **re-scaffold the EF Core entities** (never create or alter anything in them) | `.claude/skills/existing-database/SKILL.md` (it names the phase document, `.claude/architecture/Platform/database.md`, the service's `.claude/architecture/{S}/database.md` and `Doc/Backend/ScaffoldCommand.md`) |
| **Implement a migration phase** (a legacy module or pages described in `Doc/Migration/{Project}/{NN}-{Phase}`) | `.claude/skills/migration/SKILL.md` (and `Doc/Migration/README.md`) |
| Touch **sign-in, tokens, the SSO hand-over, access checks, files, secrets, input handling or rich text**, or review a diff for security | `.claude/skills/security-review/SKILL.md` |
| Work on **anything in a layer** (structure, settings, auth, data layer, open items) | `.claude/architecture/Platform/{backend,database,frontend}.md` (overall: gateway, shared projects, database rules, the four React apps) |
| Work on **one service** (Auth, Masters, Finance, Investments, Budget, Assets, Payroll, Reports, Utilities, Office, Migration, Tools, Tickets, Administration, Common, Mapping): its endpoints, the existing objects it uses, settings, the screens that call it | `.claude/architecture/{S}/{backend,database,frontend}.md` first, then the `Platform` note it feeds. Platform indexes: `service-index.md`, `schema-index.md` (databases and existing objects in use), `api-usage.md` |
| Look for a **document** (stack, commands, ports), a **decision** or a **migration phase** | `Doc/README.md`, `Doc/Decisions/README.md`, `Doc/Migration/README.md` |

Read the skill before writing the first line and use it as the checklist; re-check it before declaring the work done. If a rule conflicts with an established pattern in the repo, mirror the existing code and tell the user about the conflict instead of silently picking one. Where a standard lists this repo's own decision (backend-api-standards section 19), that decision wins.

## Commands

```powershell
# backend (from Source/Backend)
dotnet build AcMECloud.slnx --no-incremental     # 0 errors and 0 warnings (warnings fail the build)
dotnet test AcMECloud.slnx
dotnet run --project src/Services/Auth/AcMECloud.Auth.API --launch-profile https    # services: https://localhost:5205 (Auth) to 5220 (Mapping); Development is https end to end (ADR-015)
dotnet run --project src/Gateway/AcMECloud.Gateway --launch-profile https           # https://localhost:5200 (start page: pick /swagger or /scalar)
dotnet test AcMECloud.slnx --filter "FullyQualifiedName~ClassOrTestName"          # one class or test: filter on its name
dotnet tool restore                                                                 # once per clone: the local dotnet-ef 10 tool
./tools/scaffold-db.ps1 [-Database all|sdb|sso] [-Connection "..."]                # re-scaffold the EF Core entities from the existing databases (Doc/Backend/ScaffoldCommand.md)

# frontend (from Source/Frontend/{app}; each app is independent, there is no root package.json)
npm run dev                  # Vite dev server: 5201 sso-login, 5202 admin, 5203 head-office, 5204 branch-office
npm run check                # tsc -b + eslint --max-warnings 0 + vite build (the frontend has no tests: no vitest, no test files, no npm run test)
npm run lint:fix             # eslint --fix

# database: none. admin_portal and AcmeCloud_SDB are the existing system's (never changed); AcmeCloud_AuditLog tables are created by the logger
```

Ports: gateway 5200, apps 5201 to 5204, services 5205 to 5220 (full table in `Doc/README.md`); next free port 5221.

## Finding code (Graphify graph)

If `graphify-out/graph.json` exists, use it before grepping `Source/` (check or build it with `scripts/setup-graphify.ps1 -Status`; every call takes a few seconds):

- Who uses a class: `graphify affected "usercontextdata" --depth 1 | head -40` (lowercase class name). A method: `graphify affected "ConversionHelper.ToSafeRichText()"`.
- Where a feature lives: `graphify query "<identifier words>" --budget 1500`. One symbol and its links: `graphify explain "<path>::<Symbol>"`.
- Exit code 3 means the name is ambiguous: retry with the lowercase name or the `path::Symbol` form.

The graph holds no tests, documents, configuration or `Program.cs` wiring, holds no SQL (none lives in the repository), and can be behind the code. It is a map, not the truth: open the real file before editing, trust the source when they disagree, grep when the graph is missing. Skip it for a change in one known file. Rules and decisions are in `.claude/architecture`, not in the graph. Details: `Doc/Tooling/Graphify.md`.

## Working agreements (all code)

- **Zero warnings, zero errors, no suppression, always (MUST).** Every change leaves the backend build (tests included) with no warning and no error, and the editor Problems panel empty for the files touched. Fix the cause: never add `#pragma warning disable`, `[SuppressMessage]`, `<NoWarn>`, or lower a rule severity, to get green. A warning or error you find in a file you did not touch is fixed or reported, not carried forward. Rule: `backend-api-standards` 0.16.
- **Never commit build output or IDE state:** `dist/`, `bin/`, `obj/`, `node_modules/`, `.vs/`, `.idea/`, `serilogs/`, `*.user`. The root `.gitignore` covers them in every folder. If `git status` lists one of them, extend an ignore file; never `git add` it.
- Do not commit, push or run destructive git commands unless asked. Do not put secrets in code, docs, settings or `.env*`: connection strings, SMTP and JWT values for real environments come from user secrets or environment variables. The committed Development JWT key is a generated development default; do not add more secrets.
- Prefer changing existing patterns minimally; match surrounding style, comment density and naming. If a document and the code disagree, the code wins: fix the document and say so.
- **Update the architecture notes in both places, in the same change** (`.claude/architecture/README.md`, "Updating together"). A change to a service (a new endpoint, an existing table, stored procedure or query it starts to use, a re-scaffold, setting, port, route, environment value, dependency, test, a screen that calls it, or an open item that is settled or new) goes in that service's own notes, `.claude/architecture/{S}/{backend,database,frontend}.md`, **and** in the matching `.claude/architecture/Platform/{backend,database,frontend}.md` or its index (`service-index.md`, `schema-index.md`, `api-usage.md`). A change to shared code (gateway, `AcMECloud.Core`/`Unified`/`Persistence`, shared frontend components, database rules) goes in the `Platform` note **and** in every service note that restates it. Update the matching document in `Doc/` as well (and the phase log in `Doc/Migration/{Project}/{NN}-{Phase}/` when the change belongs to a phase), and record a new decision in `Doc/Decisions/README.md`. Search `.claude/architecture` for the thing you changed and fix every hit. Nothing enforces this automatically, so check it before you finish.
- A document that explains a part of the system lives in `Doc/Frontend/` or `Doc/Backend/`, not beside the code.
- Visual Studio or another IDE may be open on the folder and can lock directories while files are renamed: create files under their final names rather than renaming folders.

## Backend agreements

- Layers: Controller (one return line) -> Service (the only try/catch, `ResultArgs`, `AppLogger`) -> Repository (the EF Core context of its database, `AcMECloudSdbDbContext` or `AcMECloudSsoDbContext` in Auth, for simple CRUD on one entity; Dapper through `IDapperHandler` with stored procedures or `QueryText.cs` for lists, paging, reports and heavy queries; returns Result DTOs, never an entity) -> MySQL (`ActionId` from `DefaultNumber`); FluentValidation runs before the action and is authoritative.
- **EF Core is database first, on the existing databases.** The contexts and entities in `AcMECloud.Persistence/Entities` are generated by `tools/scaffold-db.ps1` from the existing tables of `admin_portal` / `AcmeCloud_SDB`: never hand-edit a generated file (model settings go in `{Context}.Config.cs` through `OnModelCreatingPartial`), never add an EF Core migration, never an `OnConfiguring` with a connection string, never scaffold `AcmeCloud_AuditLog` (`Doc/Backend/ScaffoldCommand.md`).
- **Data layer files** (each service's Infrastructure project): `QueryText.cs` holds the existing system's query text (copied unchanged), `StoredProcedure.cs` the existing procedure names (copied exactly) and `Params.cs` their parameter names exactly as the procedures declare them, in nested classes (`Params.Common` for the shared ones, ActionId and paging; `Params.{Controller}` per API controller; in the `Common` service the skeleton `CommonController` uses `Params.Common`). A repository never writes SQL text, a procedure name or a parameter name inline.
- **Tests with the code:** a new controller, action, service or validator gets its tests in `Source/Backend/tests/` in the same change, in folders that mirror the source (`API.Tests/Controllers/{Feature}`, `API.Tests/Validators/{Feature}`, `Application.Tests/Services/{Feature}`). Run `dotnet test`.
- **Messages:** a constant goes into `AcMECloud.Unified/MessageCatalog.cs` only when the code that uses it is shared by all services; otherwise into that service's own `Application/Constants/{S}MessageCatalog.cs`.
- **Conversions:** use `ConversionHelper` / `CommonMethods` in `AcMECloud.Unified`. If a conversion is needed and none exists, add it there: a general one to `ConversionHelper.cs`, one for a distinct type or topic in its own file (`ConversionHelper.{Topic}.cs`), with only the methods needed and a caller in the same change. Never convert inline in a feature.
- **User context:** when a feature needs the signed-in user (audit columns, role checks, scope), it uses `AcMECloud.Unified/Models/UserContextData.cs` and processes the values from it (user id, role, user name, head office code and branch code are session values from the token; outside Auth they are not read again from `user_info`, ADR-018); never a second current-user class and never user values from the request.
- **Sign-in:** the `Auth` service issues every token. `Authentication/SignIn` takes head-office code, user name and password (as the legacy portal) and answers a one-time code that is exchanged for the session (`Authentication/ExchangeSsoCode`, phase Admin 01). The `admin` app does both from its own `/login` (ADR-012; no `/sso` route). `sso-login` signs head-office users in with the same three fields and hands the code to the `head-office` app's `/sso` (phase HeadOffice 01): the head office's own database is chosen per request from `admin_portal.head_office.DB_NAME` with the server-side `HeadOfficeDatabase` account (ADR-020), and every token carries a `Portal` claim that each endpoint checks with `[PortalAccess]` (ADR-021). Passwords are checked with the existing system's encryption (`AcMECloud.Unified/LegacyPassword`, ADR-011); its key comes only from secrets. Every other service only validates tokens.
- **Files:** each service has its own `ApplicationFilePath:Doc_BasePath` folder, provided for that service; no default and never the gateway's `wwwroot`.
- **Queries are fast by design (backend 0.28):** lists use the paging of the existing procedure or query (`PagedQueryDTO` in, `PagedResult<T>` out); an existing object that does not page or is slow is reported to the owner, never changed; paging in the repository only when the phase document allows it; typed parameters, no N+1.
- **Database (MySQL 8.x; backend-api-standards 0.24, 0.25, `existing-database` skill):** `Auth`, `Administration` and `Masters` use `admin_portal` (ADR-018; the `admin_portal` work goes into them, mostly Administration), the other thirteen services use `AcmeCloud_SDB`; both are the **existing system's databases, used exactly as they are**: never create, alter, drop or fix a table, column, index, procedure, function, view or seed row in them, never write a script or an EF Core migration for them, and do not review their design. Use the existing objects under their existing names, parameters and result columns (copied exactly into `StoredProcedure.cs` / `Params.cs`, existing query text unchanged in `QueryText.cs`; a concatenated value is parameterised and reported). A missing, wrong or slow object: **stop and report to the owner.** The one exception is ADR-016: the owner had AcMECloud create its own `acme_menu`, `acme_menu_right`, `acme_role_menu` and `acme_role_menu_right` tables and the `acme_menu_activity_view` view in `admin_portal` (the dynamic menu as Module > Sub Module > Activity and the access levels per role; script `Source/Database/admin_portal/001-acme-menu.sql`); they are AcMECloud's, and the existing tables stay unchanged. Record every existing object a feature uses in the service's `.claude/architecture/{S}/database.md`. Only `AcmeCloud_AuditLog` is ours: the logger creates its `{logname}_audit_log`, `_error_logs`, `_warning_logs`, `_debug_logs` tables on first write. An action value passed to an existing procedure is always a `DefaultNumber` member (`AcMECloud.Unified.Enums`), never a literal.
- **XML comments on every member, never `/// <inheritdoc />`** (anywhere: API, Application, Infrastructure, shared, tests). An implementing member writes its own full comment (backend-api-standards 0.8).
- **ActionIds** are the values the existing procedure expects, always passed as `(int)DefaultNumber.X` (0.25).
- **DTOs and Results use inheritance:** shared columns once in a base class; a derived class inherits the narrowest base that has the columns it needs (0.26).
- **Message wording is Title Case** ("Saved Successfully.", "Deleted Successfully.", 0.27 item 7).
- **The API writes every user-visible message** (explicit `StatusCode` + `StatusMessage` from the catalog on every outcome, standard texts "Saved Successfully." / "Updated Successfully." / "Deleted Successfully."); the frontend shows it unchanged in a toast titled with the page name (0.27, frontend F-11).
- Business rules are authoritative on the server; any frontend copy is only a preview.

## Frontend agreements

- Four apps in `Source/Frontend/{app}`: `sso-login` (5201, the sign-in app of `head-office` and `branch-office`), `admin` (5202, signs in by itself at `/login`, ADR-012), `head-office` (5203), `branch-office` (5204). **They are not one app per API: any app may call any service** through the gateway, using the `API_PREFIX` keys of `src/app/config/apiRoutes.ts`. A portal app without a session sends the user to its sign-in page: `admin` to its own `/login`, `head-office` and `branch-office` to `sso-login` (`appConfig.signInPath`). Work in the app that shows the screen.
- **Shared code (`src/app`, `src/designSystem`, tooling) is duplicated in every app, so a change to it is made in all four apps in the same change and the shared files stay byte-identical (rule F-15; `admin` is the reference app).** Rules in `.claude/skills/frontend-standards/SKILL.md`, build notes in `.claude/architecture/Platform/frontend.md`.
- `npm run check` (from the app folder) must pass with zero warnings: typecheck, ESLint, build (the frontend carries no tests or mocks; its one demo page is the development-only Component Library at `/components`, F-5, where a new or changed shared component gets its demo). No lint or TypeScript suppression. Run it in every app you touched.
- Pages in `src/modules` compose shared components only (no `className`, `style` or raw HTML); shared UI lives in `src/app/components`.
- Server calls go page -> hook -> service -> `httpClient`; never inline URLs or secrets. Business rules stay on the server.
- **Use the shared loaders for every wait (F-13)** and **bind growing lists on the server (F-14):** `DataTable` `server` prop, `PageQuery` / `PagedResult<T>`, debounced search.
- **Labels are Title Case (F-12):** every control label, button text, tab, menu item, column header and page title ("First Name", "Save Changes", "Branch Details").
- **No message text is built in the UI (F-11):** a toast shows the page title and the API's `statusMessage` unchanged, for example "Branch Details" / "Saved Successfully.".
