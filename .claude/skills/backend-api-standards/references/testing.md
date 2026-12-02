# Backend tests: where they go, how they are written (rule 0.23 and section 17)

Kept out of `SKILL.md` of the `backend-api-standards` skill so that `SKILL.md` stays short. The text and the section numbers are unchanged, so every document that cites a section number still points to the right text. The `SKILL.md` stub of each section says when to read this file.

### 0.23 Tests are created in the same change as the code, in the mirrored folder structure (MUST)
Whenever a change adds a **controller, a controller action, a service class or a service method** (and a validator, which is part of the API), the tests for it are written **in the same change**, never "later". A change that adds or changes such a member without its tests is not done. The test projects already exist for every service (`tests/Services/{S}/`, section 17); the folders inside them **mirror the source project** so a test is found where the code is:

| Code | Test project | Test file |
|---|---|---|
| `{ApiProject}/Controllers/{Feature}/{Feature}Controller.cs` | `AcMECloud.{S}.API.Tests` | `Controllers/{Feature}/{Feature}ControllerTests.cs` |
| `{ApiProject}/Validators/{Feature}/{Dto}Validator.cs` | `AcMECloud.{S}.API.Tests` | `Validators/{Feature}/{Dto}ValidatorTests.cs` |
| `{AppProject}/Services/{Feature}/{Feature}Service.cs` | `AcMECloud.{S}.Application.Tests` | `Services/{Feature}/{Feature}ServiceTests.cs` |
| a shared helper added to `AcMECloud.Unified` / `AcMECloud.Core` | `tests/Shared/AcMECloud.Unified.Tests` or `tests/Shared/AcMECloud.Core.Tests` (they exist; a new `tests/Shared/AcMECloud.{Project}.Tests` project for another shared project) | `{Class}Tests.cs` |
| a gateway change (`AcMECloud.Gateway`) | `tests/Gateway/AcMECloud.Gateway.Tests` | `{Class}Tests.cs` |

- One test class per class under test; the namespace equals the folder (`AcMECloud.Masters.Application.Tests.Services.Currency`, IDE0130); the class is `{Class}Tests`.
- A test method is named `{Method}_{Scenario}_{ExpectedResult}` (`GetCurrencyListAsync_RepositoryThrows_ReturnsInternalServerError`) and has one reason to fail.
- **Cover per member:** a new **action** is tested for its verb and `APIHttpType`, that it calls the service once with the bound DTO, and that the status in the `ResultArgs` becomes the right HTTP answer; a new **service method** for success, `NoRecordFound`, every business-rule failure (409 / 422 / 403) and the exception path (`InternalServerError`, logged); a new **validator rule** for a valid value and for each failing rule with its message; a changed rule changes its test in the same change.
- The service tests use a hand-written fake of the repository interface (no mocking library is referenced yet); the repository (EF / SQL) is covered by tests against a test database, or by the service tests until that exists. No test hits the real `AcMECloud` database or sends real mail.
- Create the folders with the first member of the feature, never ahead of it (no empty folders, no placeholder test).
- If a test project is missing for a new service, `microservice-scaffold` creates it with the service.
- Before finishing: `dotnet test AcMECloud.slnx` passes (section 16 of the checklist).


## 17. TESTS

Each service has `AcMECloud.{S}.API.Tests` and `AcMECloud.{S}.Application.Tests` (xUnit 2.9.3, Microsoft.NET.Test.Sdk 18.11.0, xunit.runner.visualstudio 4.0.1, `FrameworkReference Microsoft.AspNetCore.App`, a project reference to the project under test); the gateway has `AcMECloud.Gateway.Tests` and the shared code has `tests/Shared/AcMECloud.Unified.Tests`, `tests/Shared/AcMECloud.Core.Tests` and `tests/Shared/AcMECloud.Persistence.Tests`. **Fourteen services are skeletons: each API test project holds five tests, the Swagger documentation check of rule 0.22 and the four `ServiceExtensionTests` of its registrations, and each Application test project is empty** (Auth holds the tests of phases Admin 01 and 02 and Administration those of phase Admin 07, written with hand-written fakes in `Support/`; `.claude/architecture/Auth/backend.md` and `.claude/architecture/Administration/backend.md` section 6); the shared and gateway projects hold the tests copied with the shared code (`tests/Shared/AcMECloud.Persistence.Tests` checks the two contexts and `DapperHandler` without a database). No mocking library is referenced: until one is agreed, use hand-written fakes of the repository interface. **Tests are written together with the code they test (rule 0.23)** and the folders inside a test project mirror the source project:
```
tests/Services/{S}/
  AcMECloud.{S}.API.Tests/
    Controllers/{S}/{S}ControllerSwaggerDocsTests.cs      (exists in every service; rule 0.22)
    Controllers/{Feature}/{Feature}ControllerTests.cs
    Validators/{Feature}/{Dto}ValidatorTests.cs
  AcMECloud.{S}.Application.Tests/
    Services/{Feature}/{Feature}ServiceTests.cs
tests/Gateway/AcMECloud.Gateway.Tests/{Class}Tests.cs
```
The namespace of a test file is the project root namespace plus the folder (`AcMECloud.Masters.API.Tests.Controllers.Currency`); each project's `GlobalUsings.cs` carries `global using Xunit;` and the namespaces of the code under test with its first test file.
- **Application.Tests:** every service method: success, NoRecordFound, each business-rule failure (409 / 422 / 403) and the exception path (`InternalServerError`, logged). Business rules get table-driven tests here, written from the business rules, not from a frontend preview.
- **API.Tests:** every validator (valid, each failing rule with its message), and controller-level behaviour that needs the pipeline (401 without a token, 400 body shape). Use `WebApplicationFactory` only with a test database or a replaced `IDapperHandler`.
- Run `dotnet test AcMECloud.slnx`; new code is not done until its tests pass.

---

