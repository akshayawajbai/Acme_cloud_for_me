# Masters Service - Backend

> **Scope:** How the Masters microservice (AcMECloud.Masters, port 5206, gateway prefix /masters) is built today - projects, namespaces, feature skeleton, registrations, settings, endpoints, tests, how to run it and its open items. Read it before adding or changing anything in the Masters API; update it in the same change.

The notes of **this one service**. How the whole backend works (gateway, shared projects, request flow, `ResultArgs`, JWT, logging, settings) is `.claude/architecture/Platform/backend.md`; the coding rules are `.claude/skills/backend-api-standards/SKILL.md`; the SQL side of this service is `database.md` next to this file; the apps that call it are in `frontend.md`.

## 1. Identity

| Item | Value |
|---|---|
| Service `{S}` | `Masters` (display name "Masters") |
| Port | **5206** (`http://localhost:5206`; `http` and `https` launch profiles on the same number plus IIS Express) |
| Gateway prefix | `/masters` -> `http://localhost:5200/masters/api/v1/{Controller}/{Action}` (the prefix is stripped before forwarding) |
| Swagger document / `SwaggerModuleDoc` | `Masters` (`GET http://localhost:5206/swagger/docs.json` returns `["Masters"]`) |
| Log name / `LogName` | `Masters` -> `serilogs/Masters_.log` and the audit tables in `AuditLogDB` (see `database.md`) |
| Action names | `ApiActionName.Masters` in `AcMECloud.Unified/ApiActionName.cs` (empty) |
| Database | `admin_portal` (the existing system's database, used as it is; ADR-018: Auth, Administration and Masters use it; objects in use: `database.md` section 2); audit and log in `AcmeCloud_AuditLog` |
| Own file folder | `ApplicationFilePath:Doc_BasePath` = `D:\AcMECloudData\Masters\` in Development (check `appsettings.Development.json`); empty in Pilot, Staging and Live until the real folder is provided |

## 2. Projects and namespaces

```
Source/Backend/src/Services/Masters/
  AcMECloud.Masters.API/             host        namespace AcMECloud.Masters.API
  AcMECloud.Masters.Application/     business    namespace AcMECloud.Masters.Application
  AcMECloud.Masters.Infrastructure/  data layer  namespace AcMECloud.Masters.Infrastructure
Source/Backend/tests/Services/Masters/
  AcMECloud.Masters.API.Tests/            namespace AcMECloud.Masters.API.Tests
  AcMECloud.Masters.Application.Tests/    namespace AcMECloud.Masters.Application.Tests
```

References: API -> Application, `AcMECloud.Core`; Application -> Infrastructure, `AcMECloud.Unified`; Infrastructure -> `AcMECloud.Persistence`. Never a reference to another service's project.

## 3. What exists (skeleton, no business code)

One feature named after the service, in every layer, all empty classes with no constructor parameters:

| Layer | Files |
|---|---|
| API | `Controllers/Masters/MastersController.cs` (`[ApiExplorerSettings(GroupName = SwaggerModuleDoc.Masters)]`, `[SwaggerTag]`, derives from `BaseController`), `Validators/Masters/MastersDTOValidator.cs`, `Constants/MastersSwaggerOperationDocs.cs`, `ServiceExtension.cs`, `Program.cs`, `GlobalUsings.cs` |
| Application | `Contracts/Masters/IMastersService.cs`, `Services/Masters/MastersService.cs`, `Constants/MastersMessageCatalog.cs` (`MastersErrorCodes`, `MastersMessages`, `MastersLogMessages`, empty) |
| Infrastructure | `Interfaces/Masters/IMastersRepository.cs`, `Repositories/Masters/MastersRepository.cs`, `Models/Input/Masters/MastersDTO.cs`, `Models/Output/Masters/MastersResult.cs`, `QueryText.cs`, `StoredProcedure.cs`, `Params.cs` (`Params.Common` and `Params.Masters`) |

`AddDIServicesSetup` registers: `AcMECloudSsoDbContext` (EF Core, `ConnString` on `admin_portal`, ADR-018), `IDapperHandler`, `IMastersRepository`, `IMastersService`, the FluentValidation validators of the assembly, the mail service (`SMTPMailConfig`, sending off) and the file handler (`ApplicationFilePath`). Check the real files when this matters: the code wins.

## 4. Endpoints

None yet. Add a row per action when it is built (controller, action constant, route, verb, request DTO, result, stored procedure, `ActionId`, validator, tests):

| Controller | Action | Route | Verb | Request | Response | Procedure / ActionId | Tests |
|---|---|---|---|---|---|---|---|
| - | - | - | - | - | - | - | - |

## 5. Settings

`appsettings.json` (`Environment`, `Logging`, `AllowedHosts`; never published) and `appsettings.{Development,Pilot,Staging,Live}.json` (`ConnectionStrings` `ConnString` and `AuditLogDB`, `JWTSetting`, `SMTPMailConfig`, `ApplicationFilePath`). The JWT section is the same in every service: copy it from another service, never invent a key. Connection strings, SMTP credentials and the non-Development JWT keys are placeholders until supplied from the environment or user secrets. No `Cors` section: CORS is on the gateway only (ADR-014). Details: `.claude/architecture/Platform/backend.md` section 2.8.

## 6. Tests

`API.Tests` (6 tests) holds `Controllers/Masters/MastersControllerSwaggerDocsTests.cs` (fails when a controller or action has no Swagger text), `Controllers/Masters/MastersControllerPortalAccessTests.cs` (fails when an action is neither `[AllowAnonymous]` nor portal-declared, ADR-021; `PortalAccessInspector` of `AcMECloud.Core`) and `ServiceExtensionTests.cs` (four tests of the registrations: `AcMECloudSsoDbContext` on MySQL, no other database context, the Dapper handler, the missing `ConnString` named). `Application.Tests` is empty until the first service member exists. A new controller, action, service or validator gets its tests in the same change (`API.Tests/Controllers/{Feature}`, `API.Tests/Validators/{Feature}`, `Application.Tests/Services/{Feature}`).

## 7. Run

```powershell
# from Source/Backend
dotnet run --project src/Services/Masters/AcMECloud.Masters.API --launch-profile http   # http://localhost:5206 (start page: /swagger or /scalar)
dotnet run --project src/Gateway/AcMECloud.Gateway --launch-profile http      # then http://localhost:5200/masters/swagger/docs.json
```

## 8. Open items

- The purpose, features and endpoints of this service are to be supplied by the owner; nothing is invented here. **Settled (ADR-018):** the service connects to `admin_portal` (with Auth and Administration), not `AcmeCloud_SDB`; it is still an empty skeleton.
- Token issuing: the `Auth` service issues every token (ADR-002, phase Admin 01, `../Auth/backend.md`); every service validates them with the shared key, and `UserContextData` is filled from their claims. `[Authorize]` and the portal declaration `[PortalAccess(...)]` (ADR-021; `../Platform/backend.md` section 2.5) are added with the first endpoint (here `[PortalAccess(PortalName.Admin)]`: Masters and every later `admin_portal` endpoint serve the admin portal only, ADR-021); a token without a known `Portal` claim is refused.

## 9. Keep this note current

Change it in the same change as the code: a new or changed endpoint (section 4), registration, setting, port, route, dependency, test, or an open item that is settled or new. **Also update the Platform note**: `../Platform/service-index.md` (endpoint count, tests) for an endpoint or test, `../Platform/backend.md` sections 0, 1.2 and 1.4 for a port or route, sections 1.2 and 2.8 for a setting or registration, and `Doc/README.md`, `Doc/Backend/README.md` and the port tables when a port or prefix changes (the full table is "Updating together" in `../README.md`). If the code and this note disagree, the code wins: fix the note.
