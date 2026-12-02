# Documentation

All documents of the frontend and the backend are kept in this folder. Claude Code files are in `.claude/` (the one instruction file is the root `CLAUDE.md`). AcMECloud migrates an existing system module by module: the owner's phase documents are in `Migration/`.

| Document | What it covers |
|---|---|
| `Backend/README.md` | Layout, ports, build and run, settings, shared helpers, mail and files, database access, logging, tests |
| `Backend/ScaffoldCommand.md` | How the EF Core contexts and entities are scaffolded from the existing `AcmeCloud_SDB` and `admin_portal`, and what never to do |
| `Frontend/README.md` | The four frontend apps (`sso-login`, `admin`, `head-office`, `branch-office`): folders, ports, sign-in flow, commands |
| `Decisions/README.md` | The decisions taken for this project (ADR list and template; ADR-006: MySQL, three databases, EF Core and Dapper; ADR-007: the existing databases used as they are, migration by phases) |
| `Migration/README.md` | The module-by-module migration from the existing system: the rule for the existing databases, the layout of the phase folders per project (`Migration/{Project}/{NN}-{Phase}/PHASE.md`, for example `Migration/Admin/`) |
| `Tooling/Graphify.md` | The local code graph (Graphify): what it indexes, how to build and query it, limits, how to update the pinned version |
| `../Source/Database/README.md` | The three databases (two existing, one owned); no SQL script lives in the repository except `admin_portal/001-acme-menu.sql` and `admin_portal/002-acme-menu-head-office.sql` (run on the development `admin_portal` on 2026-12-01; the DBA runs it on each other environment), AcMECloud's menu tables (ADR-016, ADR-022) |
| `../Source/Tests/README.md` | Test assets that are not xUnit: end-to-end scripts, database checks, performance plans |

## Stack

- **Backend** (`Source/Backend/AcMECloud.slnx`): .NET 10 microservices behind a YARP gateway; EF Core (database first, scaffolded entities) for simple CRUD and Dapper with stored procedures for lists and heavy queries, on MySQL; FluentValidation; Serilog; Swagger and Scalar; JWT bearer. Shared projects `AcMECloud.Core`, `AcMECloud.Persistence`, `AcMECloud.Unified`.
- **Frontend** (`Source/Frontend/{app}`): four React 19 apps with Vite, TypeScript, Tailwind CSS 4, TanStack Query and TanStack Table, react-hook-form and zod. They share one copy of the app code (rule F-15).
- **Database**: MySQL 8.x, three databases:
  - `admin_portal`: the existing system's user and sign-in database (also its tickets), used by the Auth, Administration and Masters services (ADR-018; EF Core context `AcMECloudSsoDbContext`), **used exactly as it is**.
  - `AcmeCloud_SDB`: the existing system's main database, used by the other thirteen services (`AcMECloudSdbDbContext`), **used exactly as it is**.
  - `AcmeCloud_AuditLog`: AcMECloud's own audit and log tables of every service (`{logname}_audit_log`, `_error_logs`, `_warning_logs`, `_debug_logs`), created and written by the logger, never scaffolded.

  No SQL script lives in the repository; nothing is created or altered in SSO/SDB (ADR-007). The one exception (ADR-016): AcMECloud's menu and role-rights tables (`acme_menu`, `acme_menu_right`, `acme_role_menu`, `acme_role_menu_right`, and the view `acme_menu_activity_view`) inside `admin_portal`, created and seeded by `Source/Database/admin_portal/001-acme-menu.sql`; ADR-022 adds the head-office menu (`acme_menu` PORTAL 1 with two legacy-code columns, `acme_menu_visibility`) with `002-acme-menu-head-office.sql`, written but run on the development `admin_portal` on 2026-12-01; the DBA runs it on each other environment (owner confirmation pending). Entities: `Backend/ScaffoldCommand.md`.

## Ports

| Host | Port | Gateway prefix / role |
|---|---|---|
| `AcMECloud.Gateway` | 5200 | `/` start page, `/swagger`, `/scalar`; routes every prefix below |
| `sso-login` app | 5201 | the sign-in app of the head-office and branch-office portals (calls the Auth API, sends the user to their portal; its pages do not match the API yet, `Frontend/README.md`); `admin` signs in by itself (ADR-012) |
| `admin` app | 5202 | administration portal (reference app for the shared frontend code) |
| `head-office` app | 5203 | head-office portal |
| `branch-office` app | 5204 | branch-office portal |
| `AcMECloud.Auth` | 5205 | `/auth` |
| `AcMECloud.Masters` | 5206 | `/masters` |
| `AcMECloud.Finance` | 5207 | `/finance` |
| `AcMECloud.Investments` | 5208 | `/investments` |
| `AcMECloud.Budget` | 5209 | `/budget` |
| `AcMECloud.Assets` | 5210 | `/assets` |
| `AcMECloud.Payroll` | 5211 | `/payroll` |
| `AcMECloud.Reports` | 5212 | `/reports` |
| `AcMECloud.Utilities` | 5213 | `/utilities` |
| `AcMECloud.Office` | 5214 | `/office` |
| `AcMECloud.Migration` | 5215 | `/migration` |
| `AcMECloud.Tools` | 5216 | `/tools` |
| `AcMECloud.Tickets` | 5217 | `/tickets` |
| `AcMECloud.Administration` | 5218 | `/administration` |
| `AcMECloud.Common` | 5219 | `/common` (an ordinary service, not the shared projects) |
| `AcMECloud.Mapping` | 5220 | `/mapping` |

Next free port: 5221. Requests go through the gateway: `https://localhost:5200/{prefix}/api/v1/{Controller}/{Action}`. Keep this table, `Backend/README.md`, the root `README.md`, `.claude/architecture/Platform/backend.md` section 1.4 and the `microservice-scaffold` skill in step.

## Commands

```powershell
# backend (from Source/Backend)
dotnet build AcMECloud.slnx --no-incremental     # 0 errors and 0 warnings
dotnet test AcMECloud.slnx
dotnet run --project src/Gateway/AcMECloud.Gateway --launch-profile https         # https://localhost:5200
dotnet run --project src/Services/Auth/AcMECloud.Auth.API --launch-profile https  # https://localhost:5205

# frontend (from Source/Frontend/{app}; each app is independent)
npm install
npm run dev       # 5201 sso-login, 5202 admin, 5203 head-office, 5204 branch-office
npm run check     # tsc -b + eslint --max-warnings 0 + vite build

# EF Core entities (from Source/Backend), scaffolded from the existing databases when an entity is missing
dotnet tool restore
./tools/scaffold-db.ps1                 # -Database sdb or sso for one, -Connection "..." to name the server
```

When code and a document disagree, the code wins: fix the document in the same change. A document that explains a part of the system belongs here (in `Frontend/` or `Backend/`), not next to the code.
