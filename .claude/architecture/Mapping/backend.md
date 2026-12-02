# Mapping Service - Backend

> **Scope:** How the Mapping microservice (AcMECloud.Mapping, port 5220, gateway prefix /mapping) is built today - projects, namespaces, feature skeleton, registrations, settings, endpoints, tests, how to run it and its open items. Read it before adding or changing anything in the Mapping API; update it in the same change.

The notes of **this one service**. How the whole backend works (gateway, shared projects, request flow, `ResultArgs`, JWT, logging, settings) is `.claude/architecture/Platform/backend.md`; the coding rules are `.claude/skills/backend-api-standards/SKILL.md`; the SQL side of this service is `database.md` next to this file; the apps that call it are in `frontend.md`.

## 1. Identity

| Item | Value |
|---|---|
| Service `{S}` | `Mapping` (display name "Mapping") |
| Port | **5220** (`http://localhost:5220`; `http` and `https` launch profiles on the same number plus IIS Express); the gateway's upstream is `https://localhost:5220` in Development (ADR-015) and `http://localhost:5220` in Pilot, Staging and Live |
| Gateway prefix | `/mapping` -> `https://localhost:5200/mapping/api/v1/{Controller}/{Action}` (the prefix is stripped before forwarding) |
| Swagger document / `SwaggerModuleDoc` | `Mapping` (`GET /swagger/docs.json` on port 5220 returns `["Mapping"]`) |
| Log name / `LogName` | `Mapping` -> `serilogs/Mapping_.log` and the audit tables in `AuditLogDB` (see `database.md`) |
| Action names | `ApiActionName.Mapping` in `AcMECloud.Unified/ApiActionName.cs` (empty) |
| Database | `AcmeCloud_SDB` (the existing system's database, used as it is; objects in use: `database.md` section 2); audit and log in `AcmeCloud_AuditLog` |
| Own file folder | `ApplicationFilePath:Doc_BasePath` = `D:\AcMECloudData\Mapping\` in Development; empty in Pilot, Staging and Live until the real folder is provided |

## 2. Projects and namespaces

```
Source/Backend/src/Services/Mapping/
  AcMECloud.Mapping.API/             host        namespace AcMECloud.Mapping.API
  AcMECloud.Mapping.Application/     business    namespace AcMECloud.Mapping.Application
  AcMECloud.Mapping.Infrastructure/  data layer  namespace AcMECloud.Mapping.Infrastructure
Source/Backend/tests/Services/Mapping/
  AcMECloud.Mapping.API.Tests/            namespace AcMECloud.Mapping.API.Tests
  AcMECloud.Mapping.Application.Tests/    namespace AcMECloud.Mapping.Application.Tests
```

References: API -> Application, `AcMECloud.Core`; Application -> Infrastructure, `AcMECloud.Unified`; Infrastructure -> `AcMECloud.Persistence`. Never a reference to another service's project.

## 3. What exists (skeleton, no business code)

One feature named after the service, in every layer, all empty classes with no constructor parameters:

| Layer | Files |
|---|---|
| API | `Controllers/Mapping/MappingController.cs` (`[ApiExplorerSettings(GroupName = SwaggerModuleDoc.Mapping)]`, `[SwaggerTag]`, derives from `BaseController`), `Validators/Mapping/MappingDTOValidator.cs`, `Constants/MappingSwaggerOperationDocs.cs`, `ServiceExtension.cs`, `Program.cs`, `GlobalUsings.cs` |
| Application | `Contracts/Mapping/IMappingService.cs`, `Services/Mapping/MappingService.cs`, `Constants/MappingMessageCatalog.cs` (`MappingErrorCodes`, `MappingMessages`, `MappingLogMessages`, empty) |
| Infrastructure | `Interfaces/Mapping/IMappingRepository.cs`, `Repositories/Mapping/MappingRepository.cs`, `Models/Input/Mapping/MappingDTO.cs`, `Models/Output/Mapping/MappingResult.cs`, `QueryText.cs`, `StoredProcedure.cs`, `Params.cs` (`Params.Common` and `Params.Mapping`) |

`AddDIServicesSetup` registers: `AcMECloudSdbDbContext` (EF Core, `ConnString`), `IDapperHandler`, `IMappingRepository`, `IMappingService`, the FluentValidation validators of the assembly, the mail service (`SMTPMailConfig`, sending off) and the file handler (`ApplicationFilePath`). Check the real files when this matters: the code wins.

## 4. Endpoints

None yet. Add a row per action when it is built (controller, action constant, route, verb, request DTO, result, stored procedure, `ActionId`, validator, tests):

| Controller | Action | Route | Verb | Request | Response | Procedure / ActionId | Tests |
|---|---|---|---|---|---|---|---|
| - | - | - | - | - | - | - | - |

## 5. Settings

`appsettings.json` (`Environment`, `Logging`, `AllowedHosts`; never published) and `appsettings.{Development,Pilot,Staging,Live}.json` (`ConnectionStrings` `ConnString` and `AuditLogDB`, `JWTSetting`, `SMTPMailConfig`, `ApplicationFilePath`). The JWT section is the same in every service: copy it from another service, never invent a key. Connection strings, SMTP credentials and the non-Development JWT keys are placeholders until supplied from the environment or user secrets. No `Cors` section: CORS is on the gateway only (ADR-014). Details: `.claude/architecture/Platform/backend.md` section 2.8.

## 6. Tests

`API.Tests` (6 tests) holds `Controllers/Mapping/MappingControllerSwaggerDocsTests.cs` (fails when a controller or action has no Swagger text), `Controllers/Mapping/MappingControllerPortalAccessTests.cs` (fails when an action is neither `[AllowAnonymous]` nor portal-declared, ADR-021; `PortalAccessInspector` of `AcMECloud.Core`) and `ServiceExtensionTests.cs` (four tests of the registrations: `AcMECloudSdbDbContext` on MySQL, no other database context, the Dapper handler, the missing `ConnString` named). `Application.Tests` is empty until the first service member exists. A new controller, action, service or validator gets its tests in the same change (`API.Tests/Controllers/{Feature}`, `API.Tests/Validators/{Feature}`, `Application.Tests/Services/{Feature}`).

## 7. Run

```powershell
# from Source/Backend
dotnet run --project src/Services/Mapping/AcMECloud.Mapping.API --launch-profile https   # https://localhost:5220 (start page: /swagger or /scalar)
dotnet run --project src/Gateway/AcMECloud.Gateway --launch-profile https      # then https://localhost:5200/mapping/swagger/docs.json and /mapping/swagger/Mapping/swagger.json
```

## 8. Open items

- The purpose, features and endpoints of this service are to be supplied by the owner; nothing is invented here.
- Token issuing: the `Auth` service issues every token (ADR-002, phase Admin 01, `../Auth/backend.md`); every service validates them with the shared key, and `UserContextData` is filled from their claims. `[Authorize]` and the portal declaration `[PortalAccess(...)]` (ADR-021; `../Platform/backend.md` section 2.5) are added with the first endpoint; a token without a known `Portal` claim is refused.

## 9. Keep this note current

Change it in the same change as the code: a new or changed endpoint (section 4), registration, setting, port, route, dependency, test, or an open item that is settled or new. **Also update the Platform note**: `../Platform/service-index.md` (endpoint count, tests) for an endpoint or test, `../Platform/backend.md` sections 0, 1.2 and 1.4 for a port or route, sections 1.2 and 2.8 for a setting or registration, and `Doc/README.md`, `Doc/Backend/README.md` and the port tables when a port or prefix changes (the full table is "Updating together" in `../README.md`). If the code and this note disagree, the code wins: fix the note.
