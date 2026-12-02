# AcMECloud Backend Architecture (how it actually works)

> **Scope:** End-to-end reference for how the AcMECloud .NET 10 backend is built today, written from the code in Source/Backend/AcMECloud.slnx.

A *reference of the running code* in `Source/Backend/`. It does not repeat the scaffold recipe (templates, checklists, step order): that is `.claude/skills/microservice-scaffold/SKILL.md`; nor the coding rules for a feature (one-line signatures, layer duties, validators, audit columns, XML comments): that is `.claude/skills/backend-api-standards/SKILL.md`. Database specifics are in `.claude/architecture/Platform/database.md`. The frontend note is `.claude/architecture/Platform/frontend.md`.

Conventions: paths are repo-relative; secrets are never reproduced here.

## 0. The system in one picture

```text
 Browser apps (Source/Frontend): sso-login :5201, admin :5202, head-office :5203, branch-office :5204
        |  http://localhost:5200/{prefix}/api/v1/{Controller}/{Action}   (any app may call any service)
        v
 AcMECloud.Gateway (YARP :5200)  --/auth-->            AcMECloud.Auth.API            :5205
   also serves /swagger,         --/masters-->         AcMECloud.Masters.API         :5206
   /scalar and a start page      --/finance-->         AcMECloud.Finance.API         :5207
                                 --/investments-->     AcMECloud.Investments.API     :5208
                                 --/budget-->          AcMECloud.Budget.API          :5209
                                 --/assets-->          AcMECloud.Assets.API          :5210
                                 --/payroll-->         AcMECloud.Payroll.API         :5211
                                 --/reports-->         AcMECloud.Reports.API         :5212
                                 --/utilities-->       AcMECloud.Utilities.API       :5213
                                 --/office-->          AcMECloud.Office.API          :5214
                                 --/migration-->       AcMECloud.Migration.API       :5215
                                 --/tools-->           AcMECloud.Tools.API           :5216
                                 --/tickets-->         AcMECloud.Tickets.API         :5217
                                 --/administration-->  AcMECloud.Administration.API  :5218
                                 --/common-->          AcMECloud.Common.API          :5219
                                 --/mapping-->         AcMECloud.Mapping.API         :5220

 Auth, Administration, Masters --EF Core + Dapper------> MySQL database "admin_portal"       (ConnString)
 Auth (head-office session only) --Dapper, per request--> each head office's own database   (head_office.DB_NAME + HeadOfficeDatabase, ADR-020)
 other 13      --EF Core + Dapper-----------------------> MySQL database "AcmeCloud_SDB"       (ConnString)
 every service --Serilog sinks + Dapper-----------------> MySQL database "AcmeCloud_AuditLog"  (AuditLogDB, optional)
 every service --SMTP---------------------------------> mail (SMTPMailConfig, sending off)
```

Facts that surprise newcomers:

- **Fourteen services are empty skeletons**: no endpoint, no table, no business code. Two have features: `Auth`, with the sign-in of migration phase Admin 01, the head-office sign-in of phase HeadOffice 01 (ADR-020 to ADR-022) and the users, roles, rights and profile of phase Admin 02, which live in Auth rather than `Administration` because Auth then alone connected to `admin_portal` (ADR-012; `.claude/architecture/Auth/backend.md`); and `Administration`, with the Reply Ticket of phase Admin 07 (ADR-018; `.claude/architecture/Administration/backend.md`). `Tickets` is an empty skeleton on `AcmeCloud_SDB`. Hosting, gateway routing, Swagger/Scalar, JWT validation, CORS, logging, mail and file helpers are in place (copied from the reference project at setup, `Doc/Decisions/README.md` ADR-001).
- **`AcMECloud.Common` is an ordinary microservice** (`src/Services/Common`, port 5219, database `AcmeCloud_SDB`). It is not one of the shared projects (`AcMECloud.Core`, `AcMECloud.Persistence`, `AcMECloud.Unified`) and not a group library.
- **The Auth service issues every token** (ADR-002): a sign-in page calls `Authentication/SignIn` (the legacy portal users of `admin_portal` for the code `portal`; for any other code the users of that head office's own database, ADR-020) and receives a one-time code, which the portal exchanges for its session (`Authentication/ExchangeSsoCode`). The `admin` portal does both from its own Login page (ADR-012; it has no `/sso` route); `sso-login` signs head-office users in and sends them to the `head-office` `/sso` hand-off (phase HeadOffice 01; the branch-office sign-in is a later phase); the token names its portal (`Portal` claim) and every authorized endpoint declares the portals it serves (ADR-021, section 2.5); `JwtTokenGenerator` (`AcMECloud.Core`) makes the JWT. Passwords use the existing system's encryption (ADR-011).
- **EF Core entities and Dapper, database first, on the existing databases.** `AcMECloud.Persistence` holds two contexts scaffolded from the existing system's databases (`Entities/Data/AcMECloudSdbDbContext.cs` for `AcmeCloud_SDB`, `AcMECloudSsoDbContext.cs` for `admin_portal`, each with a hand-written `.Config.cs` partial), the generated entities (`Entities/Models/Sdb`, `Entities/Models/Sso`) and `IDapperHandler` / `DapperHandler`. EF Core serves simple CRUD on one existing table; Dapper calls the existing procedures and query text (database note, section 3.1). `admin_portal` and `AcmeCloud_SDB` are used exactly as they are: no script, no EF Core migration, nothing created or changed in them (ADR-007); a missing entity is re-scaffolded with `tools/scaffold-db.ps1` (`Doc/Backend/ScaffoldCommand.md`).
- Services do **not** reference each other's projects and none calls another over HTTP. The thirteen services other than Auth, Administration and Masters share one existing database, `AcmeCloud_SDB`, each using the existing objects its migration phases name; Auth, Administration and Masters use `admin_portal` (ADR-018; the `admin_portal` work goes into them, mostly Administration).
- The gateway has no auth and no database; it only routes and aggregates API docs.

## 1. Solution map

`Source/Backend/AcMECloud.slnx`; target framework `net10.0` everywhere (needs Visual Studio 2026 or the .NET 10 SDK). Style is enforced by the build: `.editorconfig` (many `error` rules: block-scoped namespaces, no `var` for built-ins, `ArgumentNullException.ThrowIfNull` on public parameters, XML docs, naming) and `Directory.Build.props` (`EnforceCodeStyleInBuild`, `GenerateDocumentationFile`, `TreatWarningsAsErrors` **true**, no generated `web.config`). Every `.editorconfig` severity is `error`, `silent` or `none`, so the solution, tests included, builds with 0 warnings and any new one fails the build (backend-api-standards rule 0.16).

### 1.1 Shared projects (`src/Shared/`)

| Project | Purpose | Key contents |
|---|---|---|
| `AcMECloud.Unified` | Constants and helpers, no web hosting logic | `Constant.cs` (route template `api/v1/[controller]/[action]`, `DBConnectionName`, `ConfigSection`, `CorsPolicy`, `SwaggerDocs`, `SwaggerModuleDoc` (one constant per service), `LogName`, `LogProperty`, `JWTDocs`, `SessionField` (with `Portal`, ADR-021), `PortalName` (`Admin`, `HeadOffice`, `BranchOffice`, `All`), `Paging`), `ResultArgs.cs`, `MessageCatalog.cs` (`APIHttpType`, `ErrorCodes`, `ErrorMessages`, `ExceptionMessages`, `PortalAccessMessages`, ...), `HeadOffice/HeadOfficeDatabaseSetting` (section `HeadOfficeDatabase`, ADR-020), `ApiActionName.cs` (one nested class per service; only `ApiActionName.Auth` and `ApiActionName.Administration` have actions), `AppEnvironment`, `CorsExtension`, `AppLogger`, `CommonMethods`, `ConversionHelper` (+ topic files), `Excel/*`, `HashEncryption`, `LegacyPassword/*` (the existing system's password encryption, `ILegacyPasswordCipher` / `LegacyPasswordCipher` / `LegacyPasswordSetting`, and the legacy random password `LegacyRandomPassword`, used by Auth), `Enums/{DbDataType,DefaultNumber,DefaultValues}`, `MailService/*`, `Services/*` (file handler, remote bearer token cache, `IAccessTokenGenerator`), `Models/{UserContextData,BearerTokenRequest,PagedQueryDTO,PagedResult,FileDownloadResult}`. The legacy-integration code of the reference (clients and sync jobs of outside systems, the sign-in transfer between portals, the public portal settings) is not part of it |
| `AcMECloud.Persistence` | Database access shared by all services (EF Core with the MySQL provider, Dapper on a MySQL connection) | `Entities/Data/{AcMECloudSdbDbContext,AcMECloudSsoDbContext}.cs` (generated) + `.Config.cs` (hand-written `OnModelCreatingPartial`), `Entities/Models/{Sdb,Sso}/` (generated entities), `Handlers/{IDapperHandler,DapperHandler}` (`GetConnectionString()` protected virtual), `HeadOffice/{IHeadOfficeDapperHandlerFactory,HeadOfficeDapperHandlerFactory,HeadOfficeDapperHandler}` (the per-request head-office database, ADR-020, section 2.5; used by Auth only) |
| `AcMECloud.Core` | ASP.NET wiring for every host (FluentValidation, JwtBearer, Swashbuckle + Annotations, Scalar.AspNetCore, Serilog.AspNetCore + `Extension/MySqlLogSink` over MySqlConnector for `AuditLogDB`) | `BaseController`, `ResultArgsHandler`, `CommonServiceExtension`, `CommonAppExtension`, `FluentValidationExtension` + `FluentValidationFilter`, `ApiStartPage`, `JWTSetting`, `JwtTokenGenerator` (the `IAccessTokenGenerator` registered by Auth only), `PortalAccessAttribute` and `PortalAccessInspector` (ADR-021, section 2.5), `PagedQueryDTOValidator`, `SwaggerDocsInspector`, `Extension/SerilogExtension`, `Middlewares/{GlobalExceptionHandlerMiddleware,LoggingContextMiddleware}` |

**Group libraries (`src/Shared/Common/{G}Common/`): none.** Code that two or more services share would live in a group library (Application and Infrastructure projects only, no API, no port), registered through DI by each member host (`microservice-scaffold` section 2). Do not confuse one with the `Common` service.

The package versions are in the `.csproj` files; this note does not repeat them.

### 1.2 Services (`src/Services/{S}/`)

Each service also has its own notes, `.claude/architecture/{S}/{backend,database,frontend}.md`: identity, endpoints, settings, tests, SQL objects and the apps that call it. This note keeps what is common to all of them.

Each service has three projects: `AcMECloud.{S}.API` (host), `.Application` (business layer), `.Infrastructure` (data layer). **The project name, folder, assembly and namespace are the same and contain no `Service`** (`<RootNamespace>AcMECloud.{S}.{API|Application|Infrastructure}</RootNamespace>`).

| Service `{S}` | Port | Gateway prefix | Swagger doc / log name | Registrations in `AddDIServicesSetup` |
|---|---|---|---|---|
| `Auth` | 5205 | `/auth` | `Auth` | `AcMECloudSsoDbContext` (database `admin_portal`), Dapper handler, skeleton repository and service, validators, mail, file handler; plus the sign-in: `ISignInUserSource`, `ILegacyPasswordCipher` (`LegacyPassword` settings), memory cache with `ISsoCodeStore` / `IResetCodeStore`, `IAccessTokenGenerator`, `IAuthenticationService`; the head-office sign-in: `HeadOfficeDatabaseSetting`, `IHeadOfficeDapperHandlerFactory`, `IHeadOfficeSignInSourceFactory`; and the user management: `IAccessRightService`, the `User`, `Role`, `UserRights` repositories and services, `IProfileService` (`../Auth/backend.md` section 3) |
| `Masters` | 5206 | `/masters` | `Masters` | `AcMECloudSsoDbContext` (database `admin_portal`, ADR-018), Dapper handler, skeleton repository and service, validators, mail, file handler |
| `Finance` | 5207 | `/finance` | `Finance` | `AcMECloudSdbDbContext` (database `AcmeCloud_SDB`), Dapper handler, skeleton repository and service, validators, mail, file handler; so for every service below whose row says "same" |
| `Investments` | 5208 | `/investments` | `Investments` | same |
| `Budget` | 5209 | `/budget` | `Budget` | same |
| `Assets` | 5210 | `/assets` | `Assets` | same |
| `Payroll` | 5211 | `/payroll` | `Payroll` | same |
| `Reports` | 5212 | `/reports` | `Reports` | same |
| `Utilities` | 5213 | `/utilities` | `Utilities` | same |
| `Office` | 5214 | `/office` | `Office` | same |
| `Migration` | 5215 | `/migration` | `Migration` | same |
| `Tools` | 5216 | `/tools` | `Tools` | same |
| `Tickets` | 5217 | `/tickets` | `Tickets` | same |
| `Administration` | 5218 | `/administration` | `Administration` | `AcMECloudSsoDbContext` (database `admin_portal`, ADR-018), Dapper handler, validators, mail, file handler; plus the Reply Ticket of phase Admin 07: `ITicketRepository`, `IAccessRightRepository`, `TimeProvider.System`, `IAccessRightService`, `ITicketService` (`../Administration/backend.md` section 3) |
| `Common` | 5219 | `/common` | `Common` | same (an ordinary service, not a shared project) |
| `Mapping` | 5220 | `/mapping` | `Mapping` | same |

Files in each service (all empty classes except the registrations; `Auth` replaced its skeleton feature with its `Authentication`, `Access`, `User`, `Role`, `UserRights` and `Profile` features, and `Administration` with its `Ticket` and `Access` features, in the same folders by feature name):

```text
API              Program.cs  ServiceExtension.cs  GlobalUsings.cs  Constants/{S}SwaggerOperationDocs.cs
                 Controllers/{S}/{S}Controller.cs   Validators/{S}/{S}DTOValidator.cs
                 Properties/{launchSettings.json, PublishProfiles/FolderProfile.pubxml}   appsettings{,.Development,.Pilot,.Staging,.Live}.json
Application      Constants/{S}MessageCatalog.cs ({S}ErrorCodes, {S}Messages, {S}LogMessages)
                 Contracts/{S}/I{S}Service.cs   Services/{S}/{S}Service.cs
Infrastructure   QueryText.cs (MySQL text)  StoredProcedure.cs (existing procedure names, copied exactly)  Params.cs (SQL parameter names: Params.Common + Params.{Controller})
                 Interfaces/{S}/I{S}Repository.cs   Repositories/{S}/{S}Repository.cs
                 Models/Input/{S}/{S}DTO.cs   Models/Output/{S}/{S}Result.cs
```

The Application skeleton classes and the `I*` interfaces are empty on purpose (no constructor parameters until the first method uses them). In the `Common` service the skeleton `CommonController` has no `Params` class of its own: its parameters go into `Params.Common` (backend-api-standards section 20).

### 1.3 Gateway (`src/Gateway/AcMECloud.Gateway`)

`Microsoft.NET.Sdk.Web`, Yarp.ReverseProxy, Scalar.AspNetCore, references `AcMECloud.Core`. Files: `Program.cs`, `GatewayServiceCatalog` (reads `Gateway:Services`, builds routes/clusters), `GatewayMessages`, `GatewayDocsCatalog` (discovers each service's Swagger doc names at runtime), `GatewaySwaggerUi`, `GatewayScalarUi`, `GatewayOpenApiRewrite`, `GatewayStartPage`, `GatewayDocs` (title "AcMECloud API Gateway").

### 1.4 Ports table (keep in step with `README.md`, `Doc/README.md`, `Doc/Backend/README.md` and the microservice-scaffold skill)

Gateway 5200; frontend apps 5201 (`sso-login`), 5202 (`admin`), 5203 (`head-office`), 5204 (`branch-office`); services 5205 to 5220 as in 1.2. The next free port is **5221**. Each API host has `http` and `https` launch profiles on the same port number (one scheme per profile) plus an IIS Express profile; the gateway talks to services over `https` in Development (ADR-015, `UpstreamOrigin` `https://localhost:52xx`) and over `http` in Pilot, Staging and Live.

### 1.5 Tests

| Path | State |
|---|---|
| `tests/Services/{S}/AcMECloud.{S}.API.Tests` and `.Application.Tests` (16 pairs), `tests/Shared/AcMECloud.{Core,Unified,Persistence}.Tests`, `tests/Gateway/AcMECloud.Gateway.Tests` | xUnit, Microsoft.NET.Test.Sdk, xunit.runner.visualstudio, `FrameworkReference Microsoft.AspNetCore.App`, one `ProjectReference` to the project under test. Each service API test project holds the Swagger documentation check (`Controllers/{S}/{S}ControllerSwaggerDocsTests.cs`; in Auth `Controllers/AuthApiSwaggerDocsTests.cs`, in Administration `Controllers/Ticket/TicketControllerSwaggerDocsTests.cs`), the portal-declaration check (`Controllers/{S}/{S}ControllerPortalAccessTests.cs`; in Auth `Controllers/AuthApiPortalAccessTests.cs`, in Administration `Controllers/Ticket/TicketControllerPortalAccessTests.cs`; ADR-021, section 2.5) and `ServiceExtensionTests.cs` (its registrations); each Application test project is empty except Auth's (the tests of phases Admin 01, Admin 02 and HeadOffice 01, `../Auth/backend.md` section 6) and Administration's (phase Admin 07, `../Administration/backend.md` section 6). The shared and gateway test projects hold the tests copied with the shared code (`AcMECloud.Unified.Tests` also the `LegacyPassword` cipher and random-password tests, the legacy mail texts and `ConversionHelper.Text`). `AcMECloud.Persistence.Tests` checks the two contexts, `DapperHandler` and the head-office handler factory without a database (`Entities/Data/DbContextTests.cs`, `Handlers/DapperHandlerTests.cs`, `HeadOffice/`: unsafe and reserved names, missing or placeholder settings, SslMode None, never `ConnString`); `AcMECloud.Core.Tests` also `PortalAccessAttributeTests`, `PortalAccessInspectorTests` and the `Portal` round trip of `JwtTokenGeneratorTests`. **Measured after phase HeadOffice 01 (working tree):** `dotnet build AcMECloud.slnx --no-incremental` 0 warnings, 0 errors (phase log); `dotnet test AcMECloud.slnx` 1801 tests passing (Auth API.Tests 191, Auth Application.Tests 211, Administration API.Tests 44, Administration Application.Tests 40, Unified.Tests 821, Core.Tests 277, Persistence.Tests 28, Gateway.Tests 105, 6 in each of the other fourteen API.Tests, Tickets and Masters included; per-service counts in `service-index.md`). Tests are written with the code they test, in folders that mirror the source (`backend-api-standards` rule 0.23) |
| `Source/Tests/` | end-to-end, database and performance assets that are not xUnit; empty (`Source/Tests/README.md`) |

### 1.6 Project reference direction

```text
API -> Application -> Infrastructure -> AcMECloud.Persistence -> AcMECloud.Unified
API -> AcMECloud.Core -> AcMECloud.Unified
Gateway -> AcMECloud.Core
```

References are transitive, so the API host also sees Infrastructure, Persistence and Unified. Application cannot see `AcMECloud.Core` (no `BaseController`, no `JWTSetting` there: put shared types an Application class needs in `AcMECloud.Unified`). Never reference another service's projects.

## 2. Request flow and cross-cutting behaviour

### 2.1 Layers

```text
HTTP -> {Feature}Controller (BaseController; one return line: ApiResultArgs(await service.X(), APIHttpType.HttpY))
     -> I{Feature}Service   (business rules; builds ResultArgs; logs with AppLogger + {S}LogMessages)
     -> I{Feature}Repository (DbContext for simple CRUD, IDapperHandler + StoredProcedure / QueryText / Params for lists and heavy queries)
     -> MySQL (admin_portal for Auth, Administration and Masters, AcmeCloud_SDB for the others)
```

Route: `BaseController` has `[Route("api/v1/[controller]/[action]")]`, `[ApiController]`, `[Produces("application/json")]`; `[action]` resolves from `[ActionName(ApiActionName.{S}.X)]`, so a URL is `api/v1/{ControllerWithoutSuffix}/{ActionName}`, for example `api/v1/Currency/GetCurrencies`. Through the gateway: `http://localhost:5200/masters/api/v1/Currency/GetCurrencies` (the prefix is stripped before forwarding). Controllers carry `[ApiExplorerSettings(GroupName = SwaggerModuleDoc.{S})]`. Swagger text of an action is the `{Action}Summary` / `{Action}Description` constant pair in the service's `Constants/{S}SwaggerOperationDocs.cs`.

### 2.2 Validation

`AddFluentValidationSetup` adds `FluentValidationFilter` (AcMECloud.Core) to every controller: it runs the registered `IValidator<T>` of each action argument and answers an invalid model with HTTP **400** and a `ResultArgs` body (`StatusCode` 400, `StatusMessage` "Invalid Request.", `Errors[]` of `{field, message}`, `TraceId`) before the action runs. Validators live in the API project `Validators/{Feature}/` and are registered by `AddValidatorsFromAssembly`.

Rich text: a field edited with a rich-text editor is sanitised on the server with `ConversionHelper.ToSafeRichText` (`AcMECloud.Unified/ConversionHelper.RichText.cs`, allow-list) before the repository; no such field exists yet.

### 2.3 Result envelope and status mapping

- `ResultArgs` (`AcMECloud.Unified/ResultArgs.cs`): `StatusCode` (long, default **200**), `StatusMessage` (default "Success"), `ResultData`, `Errors`, `TraceId`, `Timestamp` (UTC), `RowUniqueId`. `ResultArgs<T>` has a typed `ResultData`.
- `BaseController.ApiResultArgs(result, APIHttpType)` runs `ResultArgsHandler.SetResultArgs`: a non-zero `StatusCode` is kept; only `StatusCode == 0` is derived from the verb. Because the envelope default is 200, a service that never sets `StatusCode` answers 200 for every verb (backend-api-standards 0.27 requires an explicit one). The code-to-HTTP table is in `backend-api-standards/references/templates.md` (section 9); a code with no case answers 400.
- `GlobalExceptionHandlerMiddleware` (first in the pipeline) turns an uncaught exception into HTTP 500 with `{StatusCode:500, StatusMessage, TraceId}`; the exception message is not sent, the trace id is logged with the exception.

### 2.4 Pipeline order (every service host)

`AppEnvironment.CreateBuilder` -> `AddSerilogConfiguration` -> `AddCommonServicesSetup` -> `AddFluentValidationSetup` -> `AddDIServicesSetup` -> `AddSwaggerGenSetup(doc, assembly)` -> `AddAuthenticationSetup` -> `Build` -> `UseCustomMiddlewareSetup` (exception handler) -> `UseCommonAppSetup` (serves `GET /swagger/docs.json`, Swagger, Swagger UI at `/swagger`, `UseAuthentication`, `LoggingContextMiddleware`, `UseAuthorization`) -> `MapControllers` -> `MapApiHomeSetup` (`GET /` start page and Scalar at `/scalar`). A service has no `/health` endpoint. **HTTPS redirection is not used in services** (TLS ends at the gateway or IIS). Check the real `Program.cs` when this order matters.

### 2.5 Authentication and authorization

- `AddAuthenticationSetup` reads `JWTSetting` (`Issuer`, `Audience`, `SecurityKey`), throws at startup when the section is missing or the key is shorter than 32 characters, and registers JWT bearer with a symmetric key, issuer and audience validated, `ClockSkew` zero.
- All sixteen hosts share the issuer `AcMECloud`, the audience `AcMECloud.Clients` and, per environment, the same signing key (Development: a generated development key; Pilot, Staging and Live: `<set-from-environment>`, so the host refuses to start until `JWTSetting__SecurityKey` is supplied). The gateway validates no token.
- Claim names are the constants of `SessionField` (`UserId`, `UserName`, `Email`, `FirstName`, `LastName`, `RoleId`, `HeadOfficeCode`, `BranchCode`, `Portal`; `HeadOfficeCode` and `BranchCode` since ADR-018, from `user_info.HEAD_OFFICE_CODE` / `BRANCH_CODE`, read as text, empty when absent, except that a head-office session's `HeadOfficeCode` is the code signed in to and resolved (ADR-021); `Portal` since ADR-021: `Constant.PortalName` `Admin`, `HeadOffice` or `BranchOffice`); `UserContextData` (with `Portal` and `HeadOfficeCode`, and `UserDetails.Portal`) is registered scoped by `AddCommonServicesSetup` and built per request by `UserContextData.FromClaims` from the validated token (an anonymous request gives `UserId` 0).
- **The Auth service issues the tokens** (ADR-002) with `JwtTokenGenerator` (`AcMECloud.Core`): the `SessionField` claims, valid for `JWTSetting:AccessTokenMinutes` (default 1440). The portal apps get their session through the one-time-code exchange (`../Auth/backend.md` section 4). Only the Auth controllers (`Authentication`, `User`, `Role`, `UserRights`, `Profile`) and the Administration `TicketController` carry `[Authorize]`; `BaseController` has none and there is no fallback policy, so the first endpoint of every other service must add it (backend-api-standards 0.21).
- **Portal isolation (ADR-021, phase HeadOffice 01).** User and role ids are unique only within one database (a head-office role 1 is not the admin portal's Admin), so every action that takes a token declares the portals it serves with `[PortalAccess(PortalName.X, ...)]` (`AcMECloud.Core/PortalAccessAttribute.cs`, an authorization filter on the class or the action; an action-level declaration replaces the class's; skipped for `[AllowAnonymous]`): a token without a known `Portal` claim (every token issued before ADR-021 included) answers **401** "Unauthorized Access.", a token of another portal **403** "You Do Not Have Permission To Perform This Action.", both logged with `PortalAccessMessages` and before any role, right or database check. The declarations are listed in `Doc/Migration/HeadOffice/01-SignIn/API.md` and in the service notes (Auth `Authentication` token actions: Admin and HeadOffice; Auth `Profile`, `Role`, `User`, `UserRights` and Administration `Ticket`: Admin; Masters and every later `admin_portal` endpoint: Admin). `PortalAccessInspector` lists the actions that are neither anonymous nor declared, and the `*PortalAccessTests` of each of the sixteen API test projects fail on one (section 1.5). Both `AccessRightService`s also answer 403 to any portal other than `Admin` before a lookup. No separate token audience per portal (HO-Q4a).
- **Head-office database per request (ADR-020).** `IHeadOfficeDapperHandlerFactory` (`AcMECloud.Persistence/HeadOffice`, scoped, registered by Auth only) gives an `IDapperHandler` on one head office's database: the name is `admin_portal.head_office.DB_NAME` of an activated head office (resolved by Auth from the sign-in code, later only from the token), checked against `^[A-Za-z0-9_]{1,64}$` and a list of reserved names (`admin_portal`, `AcmeCloud_SDB`, `AcmeCloud_AuditLog` and the MySQL system schemas); server, port, account and `SslMode` come from `HeadOfficeDatabaseSetting` (section 2.8), built with `MySqlConnectionStringBuilder`, nothing concatenated. It gives **no handler** (the caller answers 503, never a fallback to `admin_portal`) when the settings are missing or placeholders, `SslMode` is `None`, or the name fails a check; it never reads `head_office.HOST_NAME` / `USERNAME` / `PASSWORD` and never `ConnString` (`HeadOfficeDapperHandler` overrides `DapperHandler.GetConnectionString()`). The other services are not moved onto it.
- **Rights per request** (phase Admin 02): a valid token is not enough for a guarded action. Auth's `AccessRightService` reads the caller's user and role afresh from `user_info` (inactive -> 401), lets the Admin role (1) through, and otherwise needs the action's own right, a menu code and a right code (`CheckRightAsync(menuCode, rightCode)`, for example `User.Users` / `Add`), from AcMECloud's menu tables (ADR-016: `View` needs the page at access level Read Only or Read/Write in `acme_role_menu`, any other code the page at Read/Write plus the activity in `acme_role_menu_right`; none -> 403 `ErrorMessages.Forbidden`); the right of each action is in `../Auth/backend.md` section 4.2. It lives in Auth because the menu tables are in `admin_portal`. **Administration** (phase Admin 07, also on `admin_portal`, ADR-018) carries its own check (`AccessRightService`, `AccessRightRepository`, `MenuRightCheckByRole`) for `Ticketing.ReplyTicket` (`../Administration/backend.md` section 4), since services never reference each other. It differs in one point: the user id, role, user name, head office code and branch code are the **session values** (`UserContextData`), not read again from `user_info` (no session user -> 401; the session role Admin passes), so a user deactivated after sign-in keeps access until the token expires (section 7 item 3); since ADR-021 this trust in the session role holds only for a token of portal `Admin`. A change to the right rules is made in both copies. A head-office session's rights are not checked by either copy: its menu and rights come from its own head-office database (ADR-022, `../Auth/backend.md` section 3).

### 2.6 CORS

**CORS is on the gateway only (ADR-014):** browsers reach a service only through the gateway, which calls the service server to server. No service calls `AddCorsSetup` or `UseCors` (`UseCommonAppSetup` adds no CORS), so a browser preflight sent straight to a service port gets no CORS header. The gateway's `AddCorsSetup(configuration, environment)` (`CorsExtension`, `AcMECloud.Unified`) registers the policy `AllowSpecificOrigins`. A comma-separated `Cors:AllowOrigin` allows only those origins (with credentials); `*` allows any origin without credentials. With no setting any origin is allowed **only in Development**; in Pilot, Staging and Live set `Cors:AllowOrigin` on the gateway to the four app origins.

### 2.7 Logging (Serilog)

`AddSerilogConfiguration(contentRootPath, auditConnectionString, LogName.X)` in `AcMECloud.Core`: console and a daily rolling file `{ContentRoot}/serilogs/{LogName}_.log` (30 files kept; git-ignored); MySQL sinks only when `AuditLogDB` (`AcmeCloud_AuditLog`) answers within 3 seconds at startup (tables `{logname}_audit_log`, `_error_logs`, `_warning_logs`, `_debug_logs`, database note section 2.1). `LoggingContextMiddleware` adds `UserId` and `ActionName` to every event. Write log text with `AppLogger.LogX(logger, exception, {S}LogMessages.X, args)`, never `ILogger.LogX` directly (CA1848).

### 2.8 Configuration and the Environment key

`AppEnvironment.CreateBuilder` picks the environment: `ASPNETCORE_ENVIRONMENT` / `DOTNET_ENVIRONMENT` / `--environment`, else the `"Environment"` key of `appsettings.json` (committed value `Development`). It then layers `appsettings.{Environment}.json` (Development, Pilot, Staging, Live).

| Host | Keys (names only) |
|---|---|
| every service | `ConnectionStrings:ConnString` / `AuditLogDB` (MySQL format; database `admin_portal` for Auth, Administration and Masters (ADR-018) or `AcmeCloud_SDB` for the others / `AcmeCloud_AuditLog`; server, user and password `<set-locally>`, except in the Development files of Auth and Administration, ADR-013), `JWTSetting:Issuer/Audience/SecurityKey`, `SMTPMailConfig:*` (sending off; `LoginURL` the `sso-login` app), `ApplicationFilePath:Doc_BasePath` (the service's own folder, Development `D:\AcMECloudData\{S}\`); no `Cors` section (ADR-014) |
| Auth only | `LegacyPassword:Salt` / `InitVector` (the existing system's password encryption; `<set-from-environment>` in Pilot, Staging and Live, real values from `LegacyPassword__Salt` / `LegacyPassword__InitVector`); `HeadOfficeDatabase:Server` / `Port` / `User` / `Password` / `SslMode` (ADR-020: the one head-office account, no database name; placeholders in all four files, `<set-locally>` in Development; real values from the Auth API's user secrets, its `<UserSecretsId>` added by phase HeadOffice 01, or `HeadOfficeDatabase__*`; a dedicated least-privilege account, never `root`). **ADR-013 exception:** Auth's `appsettings.Development.json` holds the real local values of `ConnectionStrings:ConnString` (`admin_portal`), `ConnectionStrings:AuditLogDB` and `LegacyPassword:Salt` / `InitVector`; that file must not be pushed to a shared remote (`../Auth/backend.md` section 5) |
| Administration | no key of its own. **ADR-013 exception, as Auth (phase Admin 07):** Administration's `appsettings.Development.json` holds the same local `ConnectionStrings:ConnString` (`admin_portal`) and `ConnectionStrings:AuditLogDB` values; that file must not be pushed to a shared remote (`../Administration/backend.md` section 5). Masters' Development file keeps its `<set-locally>` placeholders |
| Gateway | `Gateway:SwaggerRoutePrefix`, `Gateway:Services:{kebab}:{Enabled,Label,PathPrefix,UpstreamOrigin,DangerousAcceptAnyServerCertificate}` (sixteen entries), optional `Cors:AllowOrigin` (the only CORS setting, section 2.6); no connection strings, no JWT |

Supply the real values with `dotnet user-secrets` or environment variables (`ConnectionStrings__ConnString`, `JWTSetting__SecurityKey`, `SMTPMailConfig__MPassword`, ...), never in a committed file. The exceptions are the `appsettings.Development.json` files of Auth and Administration (ADR-013).

### 2.9 Mail and files

- Mail: `AcMECloud.Unified.MailService` (`ISmtpMailService.SendMailAsync` with one retry; `MailContents` holds the bodies). `SendMailFlag` `"0"` is committed (sending is **off**).
- Files: `FileHandlerService` is rooted at `Doc_BasePath`, resolves every relative path against it and rejects anything that would leave it. Files leave a service only through its authenticated download action (`backend-api-standards` rule 0.18).
- Remote sign-in: `HttpBearerTokenCache` exists but is registered by no service.

## 3. Endpoints

Two services have endpoints: `Auth` (28: eight of the sign-in, twenty of users, roles, rights and profile; `../Auth/backend.md` section 4) and `Administration` (7 of the Reply Ticket, phase Admin 07, under `/administration/api/v1/Ticket`; `../Administration/backend.md` section 4); `ApiActionName.{S}` is empty in the other fourteen services.

### 3.1 Service index (keep in step with the service notes)

In `service-index.md` next to this file: the one-row-per-service index (endpoint counts, tests, state). A change of that kind is made there and in the service's own note.

## 4. Gateway

- Routes: for each enabled `Gateway:Services` entry, `{PathPrefix}/{**catch-all}` with the transform `PathRemovePrefix`, cluster `{name}-cluster` with one destination `UpstreamOrigin`. A route to a service that is not running answers 502.
- Docs: `GatewayDocsCatalog` reads `{UpstreamOrigin}/swagger/docs.json` of each service (cached, retried; last known docs kept when a service is down) and builds the Swagger UI (`/swagger`) and Scalar (`/scalar`) lists; `GatewayOpenApiRewrite` sets `servers` so "Try it" calls carry the prefix. A new service needs only a `Gateway:Services` entry in the four gateway settings files.
- Other behaviour: `UseForwardedHeaders`, HTTPS redirection outside Development, request body limit, `GET /` start page, and the one CORS policy of the system (`AddCorsSetup` / `UseCors`, section 2.6, ADR-014).

## 5. Build, run, test

```powershell
cd Source/Backend
dotnet build AcMECloud.slnx --no-incremental     # must show 0 errors, 0 warnings (warnings are errors)
dotnet run --project src/Services/Auth/AcMECloud.Auth.API --launch-profile https
dotnet run --project src/Gateway/AcMECloud.Gateway --launch-profile https
# then: http://localhost:5200/ (start page), /swagger, /scalar, http://localhost:5200/auth/swagger/docs.json
dotnet test AcMECloud.slnx
dotnet tool restore                               # once: local dotnet-ef 10 from .config/dotnet-tools.json
./tools/scaffold-db.ps1                           # re-scaffold both contexts from the existing databases (-Database sdb|sso for one)
```

The scaffold runs `dotnet tool restore` itself and reads `ConnectionStrings:ConnString` from the Development settings of the Auth API (`sso`) or the Common API (`sdb`, an `AcmeCloud_SDB` service since ADR-018 moved Masters to `admin_portal`) unless `-Connection` is given; it refuses the committed `<set-locally>` placeholders, a connection to `AcmeCloud_AuditLog` and a connection to the wrong database, so pass `-Connection` or fill the value in locally without committing it (`Doc/Backend/ScaffoldCommand.md`). For `sso` the Auth Development file already holds the local `admin_portal` connection (ADR-013), so no `-Connection` is needed on that machine. For `sdb` the Common Development file holds `<set-locally>` placeholders, so pass `-Connection` or fill it in locally.

Code graph (Graphify, optional navigation aid): `scripts/setup-graphify.ps1` builds `graphify-out/graph.json` from `Source/`; `.graphifyignore` decides what is indexed. The graph is never committed and never replaces the source or these notes: `Doc/Tooling/Graphify.md`.

Launch profiles open the start page `/` (every profile has `"launchUrl": ""`). A restore error that says the assets file has no target for `net10.0` means stale `obj` folders: `dotnet restore AcMECloud.slnx --force`. `FolderProfile.pubxml` (`PublishUrl` `C:\wwwroot\AcMECloud.{S}.API`) is the publish profile.

## 6. Identifier and data rules

The key types are the existing tables' (ADR-007); the scaffolded entities follow them (`long`, `int`, `byte[]`, `Guid` or `string`, depending on the column and the provider mapping). `UserContextData.UserId` is an `int`, the type the sign-in maps `user_info.USER_ID` of `admin_portal` to (phase Admin 01).

## 7. Gotchas and open items

1. **SSO one-time-code exchange: settled for one Auth instance** (phase Admin 01). `Authentication/ExchangeSsoCode` redeems a code issued by `SignIn`: single use, 120 seconds, bound to the portal, held in Auth's process memory (`MemorySsoCodeStore`; the forgot-password codes likewise, `MemoryResetCodeStore`), not in `admin_portal` (database note, section 5 item 2). **Open again** if Auth runs on several instances: the codes then need a shared store outside the existing databases.
2. **Endpoints only in Auth and Administration.** Fourteen services are skeletons (`Tickets` and `Masters` among them); their endpoints come from the owner's migration phases (`Doc/Migration/`).
3. **Sign-in, tokens, roles.** Built: the portal sign-in (called by `admin`'s own Login page, ADR-012), `JwtTokenGenerator`, the role switch, the session's `menu` and `rights` (from the menu tables, ADR-016), the limit on wrong confirmation codes (cleared after 5, owner decision), and the server-side rights check per request of the Auth user management (`AccessRightService`, section 2.5) (`../Auth/backend.md`); since phase HeadOffice 01 the head-office sign-in (ADR-020), the `Portal` claim with the portal declaration on every endpoint (ADR-021) and the head-office menu and legacy rights (ADR-022). Open: refresh token or **server-side revocation and a shorter token life, for both portals** (logout is client-side only, HO-Q16), lockout, **rate limiting of the anonymous Auth actions, `SignIn` first** (it now also opens head-office databases), the 503 "Sign-In Is Not Available Yet." of a head-office sign-in revealing to an anonymous caller that a code is a registered, activated head office (security review of phase HeadOffice 01), **`Source/Database/admin_portal/002-acme-menu-head-office.sql` run on the development `admin_portal` on 2026-12-01; the DBA runs it on each other environment** (owner confirmation per operation, D-HO01.4; database note, section 6), the branch-office sign-in and its menu (`PORTAL` 2, later phases), and how a service on `AcmeCloud_SDB` checks a right (the menu tables are in `admin_portal`; backend-api-standards 0.21). **Settled by ADR-018:** only Auth, Administration and Masters connect to `admin_portal`; Administration carries its own check on the session values (section 2.5); whether that check moves to a shared home instead of being copied per service is open. **Open (consequence of ADR-018):** because Administration trusts the session values, a user deactivated (or given another role) after sign-in keeps access to the Administration endpoints until the token expires (`JWTSetting:AccessTokenMinutes`, default 1440); the role's rights are still read from the menu tables on every call. A shorter token life, refresh or revocation would close it.
4. **Passwords: settled** (ADR-011): the existing system's encryption, reproduced in `AcMECloud.Unified/LegacyPassword` (backend-api-standards section 19 "Passwords"; database note, section 5 item 1).
5. **No `[Authorize]` fallback policy.** Decide whether a fallback policy replaces the class-level attribute before the first endpoint. The portal declaration (ADR-021) is enforced by the `*PortalAccessTests`, but `[Authorize]` itself is not: `PortalAccessAttribute` does nothing for an unauthenticated caller, so an action with `[PortalAccess]` and without `[Authorize]` would still be open.
6. **Test count and build state:** recorded in section 1.5; update it when a phase changes them.
7. **Swagger and Scalar** are served in every environment (as in the reference); decide whether Live hides them.
8. **Private methods in shared code** (backend-api-standards section 20).
