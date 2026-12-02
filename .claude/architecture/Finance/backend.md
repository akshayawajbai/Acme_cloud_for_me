# Finance Service - Backend

> **Scope:** How the Finance microservice (AcMECloud.Finance, port 5207, gateway prefix /finance) is built today - projects, namespaces, feature skeleton, registrations, settings, endpoints, tests, how to run it and its open items. Read it before adding or changing anything in the Finance API; update it in the same change.

The notes of **this one service**. How the whole backend works (gateway, shared projects, request flow, `ResultArgs`, JWT, logging, settings) is `.claude/architecture/Platform/backend.md`; the coding rules are `.claude/skills/backend-api-standards/SKILL.md`; the SQL side of this service is `database.md` next to this file; the apps that call it are in `frontend.md`.

## 1. Identity

| Item | Value |
|---|---|
| Service `{S}` | `Finance` (display name "Finance") |
| Port | **5207** (`http://localhost:5207`; `http` and `https` launch profiles on the same number plus IIS Express) |
| Gateway prefix | `/finance` -> `http://localhost:5200/finance/api/v1/{Controller}/{Action}` (the prefix is stripped before forwarding) |
| Swagger document / `SwaggerModuleDoc` | `Finance` (`GET http://localhost:5207/swagger/docs.json` returns `["Finance"]`) |
| Log name / `LogName` | `Finance` -> `serilogs/Finance_.log` and the audit tables in `AuditLogDB` (see `database.md`) |
| Action names | `ApiActionName.Finance` in `AcMECloud.Unified/ApiActionName.cs` (empty) |
| Database | `AcmeCloud_SDB` (the existing system's database, used as it is; objects in use: `database.md` section 2); audit and log in `AcmeCloud_AuditLog` |
| Own file folder | `ApplicationFilePath:Doc_BasePath` = `D:\AcMECloudData\Finance\` in Development (check `appsettings.Development.json`); empty in Pilot, Staging and Live until the real folder is provided |

## 2. Projects and namespaces

```
Source/Backend/src/Services/Finance/
  AcMECloud.Finance.API/             host        namespace AcMECloud.Finance.API
  AcMECloud.Finance.Application/     business    namespace AcMECloud.Finance.Application
  AcMECloud.Finance.Infrastructure/  data layer  namespace AcMECloud.Finance.Infrastructure
Source/Backend/tests/Services/Finance/
  AcMECloud.Finance.API.Tests/            namespace AcMECloud.Finance.API.Tests
  AcMECloud.Finance.Application.Tests/    namespace AcMECloud.Finance.Application.Tests
```

References: API -> Application, `AcMECloud.Core`; Application -> Infrastructure, `AcMECloud.Unified`; Infrastructure -> `AcMECloud.Persistence`. Never a reference to another service's project.

## 3. What exists (skeleton, no business code)

One feature named after the service, in every layer, all empty classes with no constructor parameters:

| Layer | Files |
|---|---|
| API | `Controllers/Finance/FinanceController.cs` (`[ApiExplorerSettings(GroupName = SwaggerModuleDoc.Finance)]`, `[SwaggerTag]`, derives from `BaseController`), `Validators/Finance/FinanceDTOValidator.cs`, `Constants/FinanceSwaggerOperationDocs.cs`, `ServiceExtension.cs`, `Program.cs`, `GlobalUsings.cs` |
| Application | `Contracts/Finance/IFinanceService.cs`, `Services/Finance/FinanceService.cs`, `Constants/FinanceMessageCatalog.cs` (`FinanceErrorCodes`, `FinanceMessages`, `FinanceLogMessages`, empty) |
| Infrastructure | `Interfaces/Finance/IFinanceRepository.cs`, `Repositories/Finance/FinanceRepository.cs`, `Models/Input/Finance/FinanceDTO.cs`, `Models/Output/Finance/FinanceResult.cs`, `QueryText.cs`, `StoredProcedure.cs`, `Params.cs` (`Params.Common` and `Params.Finance`) |

`AddDIServicesSetup` registers: `AcMECloudSdbDbContext` (EF Core, `ConnString`), `IDapperHandler`, `IFinanceRepository`, `IFinanceService`, the FluentValidation validators of the assembly, the mail service (`SMTPMailConfig`, sending off) and the file handler (`ApplicationFilePath`). Check the real files when this matters: the code wins.

## 4. Endpoints

None yet. Add a row per action when it is built (controller, action constant, route, verb, request DTO, result, stored procedure, `ActionId`, validator, tests):

| Controller | Action | Route | Verb | Request | Response | Procedure / ActionId | Tests |
|---|---|---|---|---|---|---|---|
| - | - | - | - | - | - | - | - |

## 5. Settings

`appsettings.json` (`Environment`, `Logging`, `AllowedHosts`; never published) and `appsettings.{Development,Pilot,Staging,Live}.json` (`ConnectionStrings` `ConnString` and `AuditLogDB`, `JWTSetting`, `SMTPMailConfig`, `ApplicationFilePath`). The JWT section is the same in every service: copy it from another service, never invent a key. Connection strings, SMTP credentials and the non-Development JWT keys are placeholders until supplied from the environment or user secrets. No `Cors` section: CORS is on the gateway only (ADR-014). Details: `.claude/architecture/Platform/backend.md` section 2.8.

## 6. Tests

`API.Tests` (6 tests) holds `Controllers/Finance/FinanceControllerSwaggerDocsTests.cs` (fails when a controller or action has no Swagger text), `Controllers/Finance/FinanceControllerPortalAccessTests.cs` (fails when an action is neither `[AllowAnonymous]` nor portal-declared, ADR-021; `PortalAccessInspector` of `AcMECloud.Core`) and `ServiceExtensionTests.cs` (four tests of the registrations: `AcMECloudSdbDbContext` on MySQL, no other database context, the Dapper handler, the missing `ConnString` named). `Application.Tests` is empty until the first service member exists. A new controller, action, service or validator gets its tests in the same change (`API.Tests/Controllers/{Feature}`, `API.Tests/Validators/{Feature}`, `Application.Tests/Services/{Feature}`).

## 7. Run

```powershell
# from Source/Backend
dotnet run --project src/Services/Finance/AcMECloud.Finance.API --launch-profile http   # http://localhost:5207 (start page: /swagger or /scalar)
dotnet run --project src/Gateway/AcMECloud.Gateway --launch-profile http      # then http://localhost:5200/finance/swagger/docs.json
```

## 8. Open items

- The purpose, features and endpoints of this service are to be supplied by the owner; nothing is invented here.
- Token issuing: the `Auth` service issues every token (ADR-002, phase Admin 01, `../Auth/backend.md`); every service validates them with the shared key, and `UserContextData` is filled from their claims. `[Authorize]` and the portal declaration `[PortalAccess(...)]` (ADR-021; `../Platform/backend.md` section 2.5) are added with the first endpoint; a token without a known `Portal` claim is refused.

## 9. Keep this note current

Change it in the same change as the code: a new or changed endpoint (section 4), registration, setting, port, route, dependency, test, or an open item that is settled or new. **Also update the Platform note**: `../Platform/service-index.md` (endpoint count, tests) for an endpoint or test, `../Platform/backend.md` sections 0, 1.2 and 1.4 for a port or route, sections 1.2 and 2.8 for a setting or registration, and `Doc/README.md`, `Doc/Backend/README.md` and the port tables when a port or prefix changes (the full table is "Updating together" in `../README.md`). If the code and this note disagree, the code wins: fix the note.
