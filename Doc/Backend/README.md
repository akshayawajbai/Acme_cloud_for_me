# AcMECloud - Backend

.NET 10 microservices behind a YARP gateway (code in `Source/Backend`), on MySQL 8.x, with database-first EF Core entities for simple CRUD and Dapper with stored procedures for lists and heavy queries. **Fourteen services are empty skeletons**: they start, show their Swagger and Scalar pages and pass their documentation test, but have no endpoint yet; the **Auth** service has the sign-in of phase Admin 01 and the head-office sign-in of phase HeadOffice 01 (see "Sign-in") and the users, user roles, user rights and My Profile of phase Admin 02 (see "Users, roles and rights"), and the **Administration** service the Reply Ticket of phase Admin 07 (see "Reply Ticket"). Their features come from the owner's migration phases (`Doc/Migration/README.md`), on the existing databases used as they are.

Related documents: `Doc/Frontend/README.md` (the apps that call this API), `.claude/architecture/Platform/backend.md` (how the system works in detail), `.claude/architecture/Platform/database.md` (the data layer), `ScaffoldCommand.md` next to this file (re-scaffolding the entities), `.claude/skills/backend-api-standards/SKILL.md` (how code must be written) and `.claude/skills/microservice-scaffold/SKILL.md` (adding a service).

## Layout

```
Source/Backend/
  AcMECloud.slnx          solution
  .editorconfig           code style, enforced by the build
  Directory.Build.props   analyzers on (EnforceCodeStyleInBuild), warnings are errors
  src/Gateway/            AcMECloud.Gateway - YARP reverse proxy + start page + Swagger UI + Scalar API reference
  src/Services/{Name}/    AcMECloud.{Name}.API / .Application / .Infrastructure, for the sixteen services:
                          Auth, Masters, Finance, Investments, Budget, Assets, Payroll, Reports, Utilities, Office,
                          Migration, Tools, Tickets, Administration, Common, Mapping
  src/Shared/             AcMECloud.Core (web/JWT/Swagger/FluentValidation/Serilog setup)
                          AcMECloud.Persistence (EF Core contexts and scaffolded entities in Entities/, Dapper handlers)
                          AcMECloud.Unified (constants, ResultArgs, AppEnvironment, helpers, mail, files)
  tests/                  xUnit projects: tests/Services/{Name}/AcMECloud.{Name}.{API,Application}.Tests,
                          tests/Shared/AcMECloud.{Core,Unified,Persistence}.Tests, tests/Gateway/AcMECloud.Gateway.Tests
  tools/scaffold-db.ps1   re-scaffolds the EF Core contexts and entities (ScaffoldCommand.md)
  .config/dotnet-tools.json  local dotnet-ef 10 (dotnet tool restore)
Source/Database/          README.md and admin_portal/001-acme-menu.sql and 002-acme-menu-head-office.sql (run on the development `admin_portal` on 2026-12-01; the DBA runs it on each other environment), the only SQL scripts: AcMECloud's menu tables in admin_portal (ADR-016, ADR-022)
```

**`AcMECloud.Common` is an ordinary microservice** (`src/Services/Common`, port 5219, prefix `/common`, database `AcmeCloud_SDB`), not one of the shared projects under `src/Shared`. Code that every service uses goes into the shared projects.

The legacy-integration code of the reference project (clients and sync jobs of outside systems, the sign-in transfer between portals, the public portal settings) and its group libraries were not copied (`Doc/Decisions/README.md`, ADR-001).

## Ports

| Service | Port | Gateway prefix |
|---|---|---|
| AcMECloud.Gateway | 5200 | - (`/` start page, `/swagger`, `/scalar`) |
| AcMECloud.Auth | 5205 | `/auth` |
| AcMECloud.Masters | 5206 | `/masters` |
| AcMECloud.Finance | 5207 | `/finance` |
| AcMECloud.Investments | 5208 | `/investments` |
| AcMECloud.Budget | 5209 | `/budget` |
| AcMECloud.Assets | 5210 | `/assets` |
| AcMECloud.Payroll | 5211 | `/payroll` |
| AcMECloud.Reports | 5212 | `/reports` |
| AcMECloud.Utilities | 5213 | `/utilities` |
| AcMECloud.Office | 5214 | `/office` |
| AcMECloud.Migration | 5215 | `/migration` |
| AcMECloud.Tools | 5216 | `/tools` |
| AcMECloud.Tickets | 5217 | `/tickets` |
| AcMECloud.Administration | 5218 | `/administration` |
| AcMECloud.Common | 5219 | `/common` |
| AcMECloud.Mapping | 5220 | `/mapping` |

Ports 5201 to 5204 are the frontend apps. Requests go through the gateway: `http://localhost:5200/{prefix}/api/v1/{Controller}/{Action}`. **CORS is on the gateway only (ADR-014):** no service registers CORS, so a browser cannot call a service port directly; to restrict the browser origins, set `Cors:AllowOrigin` (comma-separated) in the gateway's settings (without it, any origin is allowed only in Development). The next free port is 5221. Keep this table, the table in the scaffold skill, `Doc/README.md`, the root `README.md` and `.claude/architecture/Platform/backend.md` in step when a service is added or removed.

## Build, run and test

```
cd Source/Backend
dotnet build AcMECloud.slnx --no-incremental
dotnet run --project src/Services/Auth/AcMECloud.Auth.API --launch-profile https
dotnet run --project src/Gateway/AcMECloud.Gateway --launch-profile https
dotnet test AcMECloud.slnx
```

The gateway and every service open a start page at `/` (every launch profile has `"launchUrl": ""`): choose **Swagger UI** (`/swagger`) or **Scalar** (`/scalar`). The build must show 0 errors and 0 warnings: warnings are treated as errors and every analyzer rule in `.editorconfig` is an error. `net10.0` needs Visual Studio 2026 or the .NET 10 SDK.

## Settings

Every `appsettings.{Environment}.json` (Development, Pilot, Staging, Live) carries the MySQL connection strings `ConnString` (database `admin_portal` in the Auth, Administration and Masters services, ADR-018, `AcmeCloud_SDB` in every other service) and `AuditLogDB` (`AcmeCloud_AuditLog`), the JWT issuer (`AcMECloud`), audience (`AcMECloud.Clients`) and signing key, `SMTPMailConfig` and `ApplicationFilePath:Doc_BasePath`. Server, user and passwords are `<set-locally>` placeholders; Development has a generated development JWT key, the other environments `<set-from-environment>` (the host refuses to start until the key is supplied). Supply real values through user secrets or environment variables: `ConnectionStrings__ConnString`, `ConnectionStrings__AuditLogDB`, `JWTSetting__SecurityKey`, `SMTPMailConfig__MPassword`, `SMTPMailConfig__SendMailFlag`, and in the Auth service `LegacyPassword__Salt` and `LegacyPassword__InitVector` (the committed `LegacyPassword` section holds placeholders in Pilot, Staging and Live). Never commit them. **One exception (ADR-013):** the Auth API's `appsettings.Development.json` holds the real local `ConnectionStrings:ConnString` (`admin_portal`), `ConnectionStrings:AuditLogDB` and `LegacyPassword:Salt` / `InitVector`, so the owner can run and sign in without extra setup. That file holds a database password and the key to every `user_info` password: do not push it to a shared remote. Auth's Pilot, Staging and Live keep `<set-from-environment>`. Since phase HeadOffice 01 the Auth API also has a `HeadOfficeDatabase` section (`Server`, `Port`, `User`, `Password`, `SslMode`: the one account for the head-office databases, ADR-020) with placeholders in all four files, Development included; its real values come from the Auth API's user secrets (the project now has a `<UserSecretsId>`; commands in `Doc/Migration/HeadOffice/01-SignIn/PHASE.md` section 7) or `HeadOfficeDatabase__*`, and the account is a dedicated least-privilege one, never `root`. Since phase Admin 07 the Administration API's `appsettings.Development.json` holds the same local `ConnString` (`admin_portal`) and `AuditLogDB` values (no `LegacyPassword`); do not push it either.

## Sign-in

The **Auth** service issues every token: a sign-in page calls `POST /auth/api/v1/Authentication/SignIn` (head-office code, user name and password) and gets a one-time code that the portal exchanges for its session (`Authentication/ExchangeSsoCode`; single use, 120 seconds, kept in Auth's memory, so one Auth instance). The `admin` app does both from its own Login page (ADR-012) and has no `/sso` route. For `head-office` (and later `branch-office`), `sso-login` signs in and sends the user to the portal's `/sso` with the code. With the head-office code `portal` the users are the existing system's portal users in `admin_portal` (ADR-010) and the portal is `Admin`. **Since phase HeadOffice 01** any other code is a head office: Auth looks it up in `admin_portal.head_office` (only an activated one), opens that head office's own database (`DB_NAME`) per request with the server-side `HeadOfficeDatabase` account (ADR-020; never a fallback to `admin_portal`), checks the user there, refuses a branch user, and issues a session of portal `HeadOffice` with the PORTAL 1 menu and the legacy rights of that database (ADR-022). An unknown or not activated head office answers 401 "Invalid User Name And Password.", a head office whose database is not configured or not answering 503 "Sign-In Is Not Available Yet.". The head-office menu needs `Source/Database/admin_portal/002-acme-menu-head-office.sql`, which is run on the development `admin_portal` on 2026-12-01; the DBA runs it on each other environment (owner confirmation pending). Forgot password (admin portal only: a 4-digit code by e-mail, cleared after 5 wrong tries; SMS not available yet), change password and the role switch are actions of the same controller; the full list is `.claude/architecture/Auth/backend.md` section 4. The token carries the user's id, name, e-mail, first and last name, role, head office code and branch code (ADR-018; for a head-office session the head-office code is the one signed in to) and the **`Portal`** (`Admin` or `HeadOffice`, ADR-021); every service reads them through `UserContextData`. **Every endpoint that takes a token declares the portals it serves** (`[PortalAccess(...)]`, ADR-021): a token of another portal gets 403, a token without a known `Portal` claim (any token issued before this) 401, so every user signs in again once; a test in each API test project fails for an action that declares none. Logout is client-side only (no server-side revocation yet).

## Users, roles and rights

Phase Admin 02 is built in the **Auth** service, not in Administration, because only Auth then connected to `admin_portal`, where the users, roles and rights are (ADR-012; since ADR-018 Administration and Masters connect to it too). Twenty actions of the controllers `User`, `Role`, `UserRights` and `Profile` (`/auth/api/v1/{Controller}/{Action}`; contract `Doc/Migration/Admin/02-Users-Roles-Rights/API.md`) run the existing system's queries unchanged for users and roles. The menu and the rights per role are AcMECloud's own tables in `admin_portal` (`acme_menu`, `acme_menu_right`, `acme_role_menu`, `acme_role_menu_right` and the view `acme_menu_activity_view`, created and seeded by `Source/Database/admin_portal/001-acme-menu.sql`; ADR-016): the menu is Module > Sub Module > Activity, and a role has an access level per module and page (Deny, Read Only, Read/Write; a module is Deny or Read/Write) plus the activities it is allowed, which apply only on a Read/Write page. The session carries the role's menu and rights from them, and the User Rights screen edits them (`UserRights/GetMenuRights`, `GetRightsByRole`, `SaveRightsByRole`; a save sends every module and page with its level and the allowed activities, and replaces the role's rights in one transaction). Every action needs a token; on every call the user and role are read again from the database (an inactive user gets 401), the Admin role passes every right, and any other role needs the action's own right, a menu code and a right code such as `User.Users` / `Add` (else 403): `View` needs the page at Read Only or Read/Write, any other code the page at Read/Write and the activity. My Profile needs only a signed-in, active user. The endpoint list is `.claude/architecture/Auth/backend.md` section 4.2; the queries are `.claude/architecture/Auth/database.md` section 2. Passwords are checked with the existing system's encryption (ADR-011), whose salt and IV come from user secrets or environment variables: `LegacyPassword__Salt`, `LegacyPassword__InitVector`. Every service validates tokens with the shared key and fills `UserContextData` from their claims.

## Reply Ticket

Phase Admin 07 (Reply Ticket) is built in the **Administration** service, on `admin_portal`, where the tickets (`trouble_ticket`) and the menu tables are (ADR-018: only Auth, Administration and Masters use `admin_portal`; the `Tickets` service is an empty skeleton on `AcmeCloud_SDB`). Seven actions of the controller `Ticket` (`/administration/api/v1/Ticket/{Action}`; contract `Doc/Migration/Admin/07-Ticketing/API.md`) list the tickets paged on the server with their replies, read one ticket, reply, change the status, and edit or delete one's own posts. Every action needs a token of the admin portal (`[PortalAccess(Admin)]`, ADR-021: a head-office token gets 403) and checks its right of the page `Ticketing.ReplyTicket` (`View`, `Reply`, `Status`, `Edit`, `Delete`) on the server, after Auth's check (Administration cannot call Auth's code), but with the **session values**: the user id, role, user name, head office code and branch code come from the token (`UserContextData`), not from `user_info` again, while the role's rights are read from the menu tables on every call. So a user deactivated after sign-in keeps access to these actions until the token expires (open item, ADR-018). The endpoint list is `.claude/architecture/Administration/backend.md` section 4; the queries are `.claude/architecture/Administration/database.md` section 2.

## Shared helpers (`AcMECloud.Unified`)

`ApiActionName`, `CommonMethods`, `ConversionHelper`, the Excel helpers, `HashEncryption`, `LegacyPassword` (the existing system's password encryption and random password), `UserContextData`, `AppLogger`, `HttpBearerTokenCache`, `DbDataType`, `DefaultNumber` and `DefaultValues`, the SMTP `MailService` and the file handler service. Swagger texts live in each service's `Constants/{Name}SwaggerOperationDocs.cs`; messages and log templates in each service's `Application/Constants/{Name}MessageCatalog.cs`.

## Mail and files

Every service has the `SMTPMailConfig` section; sending is off (`SendMailFlag` `"0"`). Every service has `ApplicationFilePath:Doc_BasePath`, **that service's own upload folder** (Development: `D:\AcMECloudData\{Name}\`); the other environments are empty until provided, and a service whose `Doc_BasePath` is empty throws on the first file operation.

## Database access

MySQL 8.x, three databases (`Source/Database/README.md`). `admin_portal` and `AcmeCloud_SDB` are the **existing system's databases, used exactly as they are**: nothing is created, altered or dropped in them (ADR-007); `AcmeCloud_AuditLog` is AcMECloud's own. The one exception (ADR-016) is AcMECloud's four menu tables and one view inside `admin_portal` (`acme_menu`, `acme_menu_right`, `acme_role_menu`, `acme_role_menu_right`, `acme_menu_activity_view`), created and seeded by `Source/Database/admin_portal/001-acme-menu.sql`; ADR-022 adds the head-office menu (`acme_menu` PORTAL 1 with two legacy-code columns, and `acme_menu_visibility`) with `002-acme-menu-head-office.sql`, written but **run on the development `admin_portal` on 2026-12-01; the DBA runs it on each other environment** (owner confirmation pending). Auth reads and writes them with its own queries in `QueryText.cs` ("Users, roles and rights", "Sign-in"), and Administration reads them for its right check ("Reply Ticket"). **The head-office databases** (one per head office, named by `admin_portal.head_office.DB_NAME`, for example `sdbinm`) are existing system databases too, used as they are; only Auth opens one, per request, for a head-office session (ADR-020; `AcMECloud.Persistence/HeadOffice`), through Dapper with no EF Core context.

| Database | Used by | EF Core context (`AcMECloud.Persistence/Entities/Data`) | Entities |
|---|---|---|---|
| `admin_portal` | Auth, Administration, Masters (ADR-018) | `AcMECloudSsoDbContext` | `Entities/Models/Sso` |
| `AcmeCloud_SDB` | the other thirteen services | `AcMECloudSdbDbContext` | `Entities/Models/Sdb` |
| `AcmeCloud_AuditLog` | every service (Serilog `MySqlLogSink` only) | none, never scaffolded | none |

Two tools, one rule for choosing (backend-api-standards 0.4):

- **EF Core** for simple CRUD on one entity (insert, update, delete, get by id, an exists check). The contexts and entities are **generated** from the existing database (`ScaffoldCommand.md`); hand-written model settings go in `{Context}.Config.cs`. Entities never leave the repository: it returns Result DTOs.
- **Dapper** (`IDapperHandler`) for the existing procedures and the existing query text: lists (with the paging the existing object offers, rule 0.28), reports, multi-table writes and heavy queries. Each service's Infrastructure project has `QueryText.cs` (the existing system's query text, copied unchanged), `StoredProcedure.cs` (the existing procedure names, copied exactly) and `Params.cs` (their parameter names exactly as the procedures declare them, in nested classes: `Params.Common`, with `ActionId` and the paging parameters, and `Params.{Controller}` per API controller); an action value is taken from `DefaultNumber`.

The names of the existing objects are the existing system's, copied exactly. No script for them and no EF Core migration exist; a missing entity is re-scaffolded from the existing database, and a missing, wrong or slow object is reported to the owner (`.claude/skills/existing-database/SKILL.md`). The existing objects each service uses are listed in `.claude/architecture/{S}/database.md`.

## Logging

Serilog writes to the console and to `serilogs/{Name}_.log` in each host folder (git-ignored); when `AuditLogDB` is reachable it also writes the audit, error, warning and debug tables of the host in `AcmeCloud_AuditLog` (`{logname}_audit_log`, `_error_logs`, `_warning_logs`, `_debug_logs`, created by the MySQL sink of `AcMECloud.Core` on its first write). That database is never scaffolded.

## Tests

Each service has `AcMECloud.{Name}.API.Tests` (the Swagger documentation check and the registration tests `ServiceExtensionTests`; Auth and Administration also their controllers and validators) and `AcMECloud.{Name}.Application.Tests` (empty, except the service tests of Auth and Administration); the shared code has `tests/Shared/AcMECloud.Unified.Tests`, `AcMECloud.Core.Tests` and `AcMECloud.Persistence.Tests`; the gateway has `AcMECloud.Gateway.Tests`. A new controller, action, service or validator comes with its tests in the same change (rule 0.23 of the `backend-api-standards` skill). The current count and build state are recorded in `.claude/architecture/Platform/backend.md` section 1.5.

## Adding a service

Follow `.claude/skills/microservice-scaffold/SKILL.md` (a new service gets no frontend app of its own: its `API_PREFIX` key is added to the four apps). Coding rules for the code inside a service are in `.claude/skills/backend-api-standards/SKILL.md`.
