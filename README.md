# AcMECloud

AcMECloud: a .NET 10 microservice backend (YARP gateway + sixteen services) on **MySQL 8.x** (database-first EF Core entities for simple CRUD, Dapper and stored procedures for lists and heavy queries; three databases: `admin_portal` and `AcmeCloud_SDB`, the existing system's databases, used exactly as they are, and `AcmeCloud_AuditLog`, AcMECloud's own), and four React apps (one sign-in app and three portals) that call it through the gateway. AcMECloud migrates an existing system module by module, phase by phase (`Doc/Migration/README.md`). The structure, standards and tooling are in place and the features come with the migration phases; today two services have features, Auth (the sign-in, users, roles and rights of phases Admin 01 and 02) and Administration (the Reply Ticket of phase Admin 07), and the other fourteen are empty skeletons. `admin_portal` is used by Auth, Administration and Masters, `AcmeCloud_SDB` by the other thirteen (ADR-018).

## Layout

```text
Source/
  Backend/
    AcMECloud.slnx
    src/
      Gateway/AcMECloud.Gateway             YARP gateway, start page, Swagger UI and Scalar (port 5200)
      Services/{S}/                          Auth, Masters, Finance, Investments, Budget, Assets, Payroll, Reports,
                                             Utilities, Office, Migration, Tools, Tickets, Administration, Common, Mapping
        AcMECloud.{S}.API                    host: controller, validator, appsettings
        AcMECloud.{S}.Application            business layer: contract, service, message catalog
        AcMECloud.{S}.Infrastructure         data layer: repository, DTO/Result, QueryText.cs, Params.cs, StoredProcedure.cs
      Shared/
        AcMECloud.Core                       controller base, ResultArgs handling, JWT/Swagger/FluentValidation, Serilog
        AcMECloud.Persistence                EF Core contexts and entities scaffolded from the existing AcmeCloud_SDB and admin_portal
                                             (Entities/Data, Entities/Models/{Sdb,Sso}), Dapper handlers (MySqlConnector)
        AcMECloud.Unified                    constants, ResultArgs, helpers, mail, file handler
    tools/scaffold-db.ps1                    re-scaffolds the entities from the existing databases (local dotnet-ef 10: .config/dotnet-tools.json)
    tests/                                   xUnit projects mirroring src/
  Frontend/{sso-login,admin,head-office,branch-office}   React apps (shared code identical in the four)
  Database/README.md                         a note on the three databases; admin_portal/001-acme-menu.sql and 002-acme-menu-head-office.sql (run on the development `admin_portal` on 2026-12-01; the DBA runs it on each other environment) are the only SQL scripts (ADR-016, ADR-022: AcMECloud's own acme_ menu and access-level tables)
  Tests/                                     test assets that are not xUnit (E2E, database checks, performance)
Doc/                                         documents (index: Doc/README.md; decisions: Doc/Decisions/README.md; migration phases: Doc/Migration/)
.claude/                                     skills, rules, agents, commands and architecture notes for Claude Code
CLAUDE.md                                    working agreements and which standard to load for which task
```

`AcMECloud.Common` is an ordinary service (port 5219, database `AcmeCloud_SDB`), not one of the shared projects.

## Ports

| Host | Port | Prefix / role |
|---|---|---|
| Gateway | 5200 | |
| `sso-login` | 5201 | sign-in app (Auth API), sends the user to their portal |
| `admin` | 5202 | portal |
| `head-office` | 5203 | portal |
| `branch-office` | 5204 | portal |
| Auth | 5205 | `/auth` |
| Masters | 5206 | `/masters` |
| Finance | 5207 | `/finance` |
| Investments | 5208 | `/investments` |
| Budget | 5209 | `/budget` |
| Assets | 5210 | `/assets` |
| Payroll | 5211 | `/payroll` |
| Reports | 5212 | `/reports` |
| Utilities | 5213 | `/utilities` |
| Office | 5214 | `/office` |
| Migration | 5215 | `/migration` |
| Tools | 5216 | `/tools` |
| Tickets | 5217 | `/tickets` |
| Administration | 5218 | `/administration` |
| Common | 5219 | `/common` |
| Mapping | 5220 | `/mapping` |

Next free port: 5221.

## How to run

```powershell
# database: nothing to apply. admin_portal and AcmeCloud_SDB are the existing system's (a development copy from the owner);
# the AcmeCloud_AuditLog tables are created by the logger on its first write

# backend (connection strings and other secrets through dotnet user-secrets or environment variables)
cd Source/Backend
dotnet build AcMECloud.slnx
dotnet test AcMECloud.slnx
dotnet tool restore                                                               # local dotnet-ef, for ./tools/scaffold-db.ps1
dotnet run --project src/Gateway/AcMECloud.Gateway --launch-profile http          # http://localhost:5200/
dotnet run --project src/Services/Auth/AcMECloud.Auth.API --launch-profile http   # and any other service

# frontend (each app on its own)
cd Source/Frontend/admin
npm install
npm run dev      # http://localhost:5202
```

More: `Doc/README.md` (documents, stack, commands), `Doc/Backend/README.md`, `Doc/Frontend/README.md`.
