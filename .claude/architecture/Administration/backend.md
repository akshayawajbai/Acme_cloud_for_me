# Administration Service - Backend

> **Scope:** How the Administration microservice (AcMECloud.Administration, port 5218, gateway prefix /administration) is built today - projects, namespaces, the Reply Ticket feature of phase Admin 07, registrations, settings, endpoints, tests, how to run it and its open items. Read it before adding or changing anything in the Administration API; update it in the same change.

The notes of **this one service**. How the whole backend works (gateway, shared projects, request flow, `ResultArgs`, JWT, logging, settings) is `.claude/architecture/Platform/backend.md`; the coding rules are `.claude/skills/backend-api-standards/SKILL.md`; the SQL side of this service is `database.md` next to this file; the apps that call it are in `frontend.md`.

## 1. Identity

| Item | Value |
|---|---|
| Service `{S}` | `Administration` (display name "Administration") |
| Port | **5218** (`http://localhost:5218`; `http` and `https` launch profiles on the same number plus IIS Express) |
| Gateway prefix | `/administration` -> `http://localhost:5200/administration/api/v1/{Controller}/{Action}` (the prefix is stripped before forwarding) |
| Swagger document / `SwaggerModuleDoc` | `Administration` (`GET http://localhost:5218/swagger/docs.json` returns `["Administration"]`); `TicketController` is grouped under `SwaggerModuleDoc.Administration` |
| Log name / `LogName` | `Administration` -> `serilogs/Administration_.log` and the audit tables in `AuditLogDB` (see `database.md`) |
| Action names | `ApiActionName.Administration` in `AcMECloud.Unified/ApiActionName.cs` (the seven actions of section 4) |
| Database | `admin_portal` (the existing system's database, used as it is; ADR-018: Auth, Administration and Masters use it; objects in use: `database.md` section 2); audit and log in `AcmeCloud_AuditLog` |
| Own file folder | `ApplicationFilePath:Doc_BasePath` = `D:\AcMECloudData\Administration\` in Development (check `appsettings.Development.json`); empty in Pilot, Staging and Live until the real folder is provided |

## 2. Projects and namespaces

```
Source/Backend/src/Services/Administration/
  AcMECloud.Administration.API/             host        namespace AcMECloud.Administration.API
  AcMECloud.Administration.Application/     business    namespace AcMECloud.Administration.Application
  AcMECloud.Administration.Infrastructure/  data layer  namespace AcMECloud.Administration.Infrastructure
Source/Backend/tests/Services/Administration/
  AcMECloud.Administration.API.Tests/            namespace AcMECloud.Administration.API.Tests
  AcMECloud.Administration.Application.Tests/    namespace AcMECloud.Administration.Application.Tests
```

References: API -> Application, `AcMECloud.Core`; Application -> Infrastructure, `AcMECloud.Unified`; Infrastructure -> `AcMECloud.Persistence`. Never a reference to another service's project.

## 3. What exists

The empty skeleton feature `Administration` of the service template was removed (`AdministrationController`, `AdministrationDTOValidator`, `IAdministrationService`/`AdministrationService`, `IAdministrationRepository`/`AdministrationRepository`, `AdministrationDTO`, `AdministrationResult`, `Params.Administration`). Phase Admin 07 (Reply Ticket: `Doc/Migration/Admin/07-Ticketing/PHASE.md`, contract `API.md`, log `LOG.md`, decisions `DECISIONS.md` there; first built in the `Tickets` service, moved here by the owner, ADR-018) is built as the feature `Ticket` and the access check `Access`, each in the usual folders of each layer (`Controllers/{Feature}`, `Validators/{Feature}`, `Contracts` / `Services/{Feature}`, `Interfaces` / `Repositories` / `Models/{Input,Output}/{Feature}`):

| Part | What it is |
|---|---|
| `TicketController` | the seven actions of section 4; the class carries `[Authorize]` (no action is anonymous), `[PortalAccess(PortalName.Admin)]` (ADR-021: a token of another portal gets 403, one without a known `Portal` claim 401, before the action runs), `[ApiExplorerSettings(GroupName = SwaggerModuleDoc.Administration)]` and `[SwaggerTag]` |
| `ITicketService` -> `TicketService` (`Services/Ticket`) | the legacy rules of `TroubleTicketingView.aspx`; each method checks its own right first; the only try/catch; logs with `AdministrationLogMessages`. The poster, user name, head office and branch code written on a reply or an edit are the session values (`UserDetails` of `UserContextData`). The rules and the differences from the legacy (server paging D-07.5, poster-only edit and delete also on the server D-07.3, a completed ticket's posts locked, an edit keeps the row's ticket and priority, a reply's subject `Re: ` + the ticket's subject cut to 250, no mail and no attachments D-07.4) are the phase's `API.md` and `LOG.md` section 4; this note does not repeat them |
| `IAccessRightService` -> `AccessRightService` (`Services/Access`), `IAccessRightRepository` -> `AccessRightRepository` | the server-side right check, after Auth's (services never reference each other) but on the **session values** (ADR-018): `CheckRightAsync(moduleCode, activityCode)` takes the user and the role from `UserContextData` (no token or no session user -> 401 without a database call; `user_info` is not read again), answers 403 to a token of another portal than `Admin` before the role is looked at (ADR-021: a head-office role 1 is never the admin portal's Admin, so the ADR-018 trust in the session role holds only with `Portal` `Admin`), lets the session role Admin (`TicketLimits.AdminRoleId` 1) through, and otherwise needs the right of `Ticketing.ReplyTicket` in AcMECloud's menu tables (ADR-016, `MenuRightCheckByRole`, read on every call; none -> 403) |
| `ITicketRepository` -> `TicketRepository` | Dapper on `QueryText.cs` and `Params.Ticket` (`database.md` section 2); returns Result DTOs, never an entity |
| Validators (`Validators/Ticket/`) | `TicketListQueryDTOValidator` (includes the shared paging rules), `TicketIdDTOValidator`, `TicketReplyDTOValidator`, `TicketStatusDTOValidator`, `TicketUpdateDTOValidator` |
| Constants | `AdministrationMessageCatalog.cs` (`AdministrationErrorCodes`, `AdministrationMessages`, `AdministrationLogMessages`), `TicketLimits` (Application: the menu and right codes, the Admin role, the reply prefix), `TicketCodes` and `TicketColumnLengths` (Infrastructure: status, priority and portal values; the lengths of the `admin_portal` columns passed as parameters) |
| Swagger | `AdministrationSwaggerOperationDocs` (`TicketControllerDescription` and a summary / description pair per action) |

`AddDIServicesSetup` registers: `AcMECloudSsoDbContext` (EF Core, `ConnString` on `admin_portal`, ADR-018; no entity is in use), `IDapperHandler`, `ITicketRepository`, `IAccessRightRepository`, `TimeProvider.System`, `IAccessRightService`, `ITicketService`, the FluentValidation validators of the assembly, the mail service (`SMTPMailConfig`, sending off; no mail is sent, D-07.4) and the file handler (`ApplicationFilePath`; no attachment, D-07.4). Check the real files when this matters: the code wins.

## 4. Endpoints

7 actions of `TicketController` under `/administration/api/v1/Ticket/{Action}` (phase Admin 07), action constants `ApiActionName.Administration.*`. Every action needs a bearer token of portal `Admin` and can also answer 400 (validator), 401 (no token, no session user, or no known `Portal` claim), 403 (another portal, or the session role lacks the action's right) and 500. The request and answer fields, the validation rules and every message are the phase contract `Doc/Migration/Admin/07-Ticketing/API.md`; this table does not repeat them. No stored procedure and no `ActionId`: the queries are in `database.md` section 2.

| Action | Verb | Request (validator) | Response | Right (`Ticketing.ReplyTicket/...`) | Queries |
|---|---|---|---|---|---|
| `GetTickets` | GET | `TicketListQueryDTO` (`TicketListQueryDTOValidator`) | `PagedResult<TicketResult>`, each ticket with its replies | `View` | `TicketCount`, `TicketFetchPage`, `TicketFetchRepliesOfTickets` |
| `GetTicketHeadOffices` | GET | none | `TicketHeadOfficeResult[]` | `View` | `TicketHeadOfficeFetch` |
| `GetTicketById` | GET | `TicketIdDTO` (`TicketIdDTOValidator`) | `TicketResult` with its replies; 404 | `View` | `TicketFetchById`, `TicketFetchRepliesOfTickets` |
| `SaveReply` | POST | `TicketReplyDTO` (`TicketReplyDTOValidator`) | message only; 201, 404 | `Reply` | `TicketFetchState`, `TicketAdd` |
| `UpdateTicketStatus` | PUT | `TicketStatusDTO` (`TicketStatusDTOValidator`) | message only; 200, 404 | `Status` | `TicketFetchState`, `TicketUpdateStatus` |
| `UpdateTicket` | PUT | `TicketUpdateDTO` (`TicketUpdateDTOValidator`) | message only; 200, 403 not the poster (D-07.3), 422 ticket completed, 404 | `Edit` | `TicketFetchState`, `TicketUpdate` |
| `DeleteTicket` | DELETE | `TicketIdDTO` (`TicketIdDTOValidator`) | message only; 200, 403, 422, 404 as `UpdateTicket` | `Delete` | `TicketFetchState`, `TicketDelete` |

Every action first runs the right check (`MenuRightCheckByRole` with the session role, unless it is Admin). Tests: `API.Tests/Controllers/Ticket/TicketControllerTests.cs`, `API.Tests/Validators/Ticket/{Dto}ValidatorTests.cs`, `Application.Tests/Services/Ticket/TicketServiceTests.cs`, `Application.Tests/Services/Access/AccessRightServiceTests.cs`.

## 5. Settings

`appsettings.json` (`Environment`, `Logging`, `AllowedHosts`; never published) and `appsettings.{Development,Pilot,Staging,Live}.json` (`ConnectionStrings` `ConnString` and `AuditLogDB`, `JWTSetting`, `SMTPMailConfig`, `ApplicationFilePath`). `ConnString` names `admin_portal` in every environment file (ADR-018). The JWT section is the same in every service: copy it from another service, never invent a key. **Development (ADR-013, as the Auth service):** `appsettings.Development.json` holds the local values of the Auth Development file for `ConnectionStrings:ConnString` (`admin_portal`) and `ConnectionStrings:AuditLogDB`, so it holds a database password and must not be pushed to a shared remote; its `SMTPMailConfig` credentials stay `<set-locally>`. In Pilot, Staging and Live the server, user and password of the connection strings, the SMTP credentials and the JWT key are placeholders until supplied from the environment or user secrets. No `Cors` section: CORS is on the gateway only (ADR-014). Details: `.claude/architecture/Platform/backend.md` section 2.8.

## 6. Tests

`API.Tests` (44 tests): `Controllers/Ticket/TicketControllerSwaggerDocsTests.cs` (fails when a controller or action has no Swagger text), `Controllers/Ticket/TicketControllerPortalAccessTests.cs` (fails when an action is neither anonymous nor portal-declared, ADR-021), `Controllers/Ticket/TicketControllerTests.cs`, `Validators/Ticket/{TicketIdDTO,TicketListQueryDTO,TicketReplyDTO,TicketStatusDTO,TicketUpdateDTO}ValidatorTests.cs` (one class per validator) and `ServiceExtensionTests.cs` (the registrations: `AcMECloudSsoDbContext` on MySQL, no other database context, the Dapper handler, the missing `ConnString` named, the `Ticket` and `Access` repositories and services registered scoped, the system clock); the fake service is in `Support/`. `Application.Tests` (40 tests): `Services/Access/AccessRightServiceTests.cs` (including a head-office role 1, or no portal, answering 403 without a right check) and `Services/Ticket/TicketServiceTests.cs`, with the fake repositories and a fake `TimeProvider` in `Support/`. A new controller, action, service or validator gets its tests in the same change (`API.Tests/Controllers/{Feature}`, `API.Tests/Validators/{Feature}`, `Application.Tests/Services/{Feature}`).

## 7. Run

```powershell
# from Source/Backend
dotnet run --project src/Services/Administration/AcMECloud.Administration.API --launch-profile https   # https://localhost:5218 (start page: /swagger or /scalar)
dotnet run --project src/Gateway/AcMECloud.Gateway --launch-profile https      # then https://localhost:5200/administration/swagger/docs.json (ADR-015)
```

## 8. Open items

- Which further legacy pages move to this service is set by the owner's phase documents in `Doc/Migration/`; phase Admin 07 (Reply Ticket) is built, nothing else is invented here. By ADR-018 the `admin_portal` work goes into the three `admin_portal` services, mostly this one.
- **Settled (ADR-018):** the service connects to `admin_portal`, not `AcmeCloud_SDB` (with Auth and Masters); this settles the ADR-010 question of which services besides Auth may connect to `admin_portal`.
- **Users, user roles, user rights and My Profile (phase Admin 02) are not here:** by ADR-012 they are built in the `Auth` service (`../Auth/backend.md` section 4.2).
- **Settled:** the `Auth` service issues every token (ADR-002, phase Admin 01, `../Auth/backend.md`); this service validates them with the shared key, `UserContextData` is filled from their claims (including `HeadOfficeCode` and `BranchCode`, ADR-018, and `Portal`, ADR-021), and `TicketController` carries `[Authorize]` and `[PortalAccess(PortalName.Admin)]`.
- **Settled (ADR-021, phase HeadOffice 01):** a head-office token (its role ids come from its own head-office database) is refused with 403 by the portal declaration and again by `AccessRightService`, so a head-office role 1 never passes as the admin portal's Admin.
- **Open (accepted consequence of ADR-018):** the access check trusts the session values and no longer re-reads `user_info`, so a user deactivated (or given another role) after sign-in keeps access to the Administration endpoints until the token expires. The right of the role is still read from the `acme_` menu tables on every call, so a right taken from a role applies at once. Closed only by a shorter token life, refresh or revocation (`../Platform/backend.md` section 7 item 3).
- **Open (ADR-013, `Doc/Migration/Admin/07-Ticketing/LOG.md`):** the owner's question whether the Development connection values may stay in git covers this service's `appsettings.Development.json` too.
- **Copied code:** the access check (`AccessRightService`, `AccessRightRepository`, `MenuRightCheckByRole`) follows Auth's, except that Auth re-reads the caller from `user_info` and this service uses the session values; a change to the right rules (ADR-016) is made in both services until a shared home is decided (`../Platform/backend.md` section 7 item 3).
- **Reported to the owner (legacy defects, not changed):** `database.md` section 5.

## 9. Keep this note current

Change it in the same change as the code: a new or changed endpoint (section 4), registration, setting, port, route, dependency, test, or an open item that is settled or new. **Also update the Platform note**: `../Platform/service-index.md` (endpoint count, tests) for an endpoint or test, `../Platform/backend.md` sections 0, 1.2 and 1.4 for a port or route, sections 1.2 and 2.8 for a setting or registration, and `Doc/README.md`, `Doc/Backend/README.md` and the port tables when a port or prefix changes (the full table is "Updating together" in `../README.md`). If the code and this note disagree, the code wins: fix the note.
