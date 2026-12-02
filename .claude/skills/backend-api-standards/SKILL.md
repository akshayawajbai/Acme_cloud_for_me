---
name: backend-api-standards
description: "Coding standards for ANY AcMECloud backend change (.NET 10, Controller > Service > Repository > EF Core entities or Dapper > MySQL, FluentValidation, ResultArgs). Use for a new or changed endpoint, controller, service, repository, DTO, validator, query, DbContext use, procedure call or test. New service: microservice-scaffold; existing database objects: existing-database; a migration phase: migration."
---

# Backend API Coding Standards (AcMECloud)

Layered architecture: **Controller -> Service -> Repository -> EF Core DbContext (simple CRUD) or Dapper `IDapperHandler` (stored procedures, `QueryText.cs`) -> MySQL**, with FluentValidation running before the controller action. The EF Core entities and the two contexts (`AcMECloudSdbDbContext` for `AcmeCloud_SDB`, `AcMECloudSsoDbContext` for `admin_portal`) are scaffolded from the database into `AcMECloud.Persistence` (database first, no migrations); `AcmeCloud_AuditLog` has no context.

Use this file as the checklist when adding or changing any API. Section 19 lists the decisions this solution has taken; those rules win. How the system is wired today (projects, pipeline, ports, settings) is in `.claude/architecture/Platform/backend.md`; creating a new service is `.claude/skills/microservice-scaffold/SKILL.md`.

**Where the detail lives (progressive disclosure; section numbers are unchanged, so "0.25" or "section 5" still means the same text).** This file holds the style rules 0.x, file placement, naming, the checklist, what each layer must not do and this solution's decisions. Read a reference only when the task needs it:

| Read | When |
|---|---|
| `references/templates.md` (sections 4 to 15, 18) | Writing a brand-new feature from scratch (constants, DTOs, repository, service, controller, validators, DI, usings, ResultArgs, XML comments) |
| `references/sql-objects.md` (0.24, 0.25, 0.28) | Any use of an existing table, procedure, function, view or query, `ActionId`, list or query |
| `references/testing.md` (0.23, 17) | Writing or changing any test |
| `references/editorconfig.md` (0.16) | A build analyzer or style error, or a change to `.editorconfig` |
| `references/known-deviations.md` (20) | Before copying an existing feature, so a known defect is not copied |

Example feature used throughout: **Currency** in the **Masters** service (reference data with list, save and delete). Replace `Currency` with the real feature. The data model is not decided yet, so every table, column and entity name in the examples is illustrative.

## Placeholders used in this skill

| Placeholder | Meaning | Example |
|---|---|---|
| `{S}` | Service name, PascalCase, without the word `Service` (folder, project, namespace) | `Masters` |
| `{Feature}` | The feature being built | `Currency` |
| `{Procedure}` | An **existing** stored procedure the feature calls, under its existing name copied exactly, and listed in `StoredProcedure.cs` (rules 0.24, 0.25) | the existing name, for example `usp_currency_manage` |
| `{Context}` | The EF Core context of the service's database: `AcMECloudSsoDbContext` (Auth, Administration, Masters: `admin_portal`, ADR-018) or `AcMECloudSdbDbContext` (every other service, `AcmeCloud_SDB`) | `AcMECloudSdbDbContext` |
| `{ApiProject}` | `AcMECloud.{S}.API` (controllers, validators, DI, `Program.cs`, appsettings) | `AcMECloud.Masters.API` |
| `{AppProject}` | `AcMECloud.{S}.Application` (service contracts, services, message catalog) | `AcMECloud.Masters.Application` |
| `{InfraProject}` | `AcMECloud.{S}.Infrastructure` (repositories, models, `QueryText`) | `AcMECloud.Masters.Infrastructure` |
| Namespace root | `AcMECloud.{S}.{API\|Application\|Infrastructure}`: **the word `Service` is dropped** | `AcMECloud.Masters.Application.Services.Currency` |
| Shared projects | `AcMECloud.Unified` (constants, `ResultArgs`, `ErrorCodes`, `AppLogger`, converters, mail, files), `AcMECloud.Persistence` (EF Core contexts and scaffolded entities, `IDapperHandler` / `DapperHandler`), `AcMECloud.Core` (`BaseController`, JWT, Swagger, Serilog, middleware). There is no group library yet (`src/Shared/Common/{G}Common`, `microservice-scaffold` section 2): add one only when two services need the same code | |

The result envelope is **`ResultArgs`** / **`ResultArgs<T>`** (`AcMECloud.Unified`), not `MSResultArgs`.

## Solution layout (what this repo has today)

One solution, `Source/Backend/AcMECloud.slnx`. Every service is three projects that mirror each other, plus two test projects, plus the shared projects and the gateway:

```
Source/Backend/
  .editorconfig  Directory.Build.props  AcMECloud.slnx     style + analyzers, enforced by the build (rule 0.16)
  src/Gateway/AcMECloud.Gateway                            YARP reverse proxy + start page, Swagger UI and Scalar
  src/Shared/
    AcMECloud.Unified        Constant.cs, ResultArgs.cs, MessageCatalog.cs (ErrorCodes, ErrorMessages, APIHttpType), ApiActionName.cs, AppLogger.cs,
                         CommonMethods.cs, ConversionHelper.cs, HashEncryption.cs, Enums/, MailService/, Services/ (files, remote token cache), Models/
    AcMECloud.Persistence    Entities/Data/{AcMECloudSdbDbContext,AcMECloudSsoDbContext}.cs (generated) + .Config.cs (hand-written), Entities/Models/{Sdb,Sso}/ (generated entities),
                         Handlers/{IDapperHandler,DapperHandler} (Dapper on a MySQL connection)
  tools/scaffold-db.ps1  .config/dotnet-tools.json                 re-scaffold the contexts and entities (local dotnet-ef 10; Doc/Backend/ScaffoldCommand.md)
    AcMECloud.Core           BaseController, ResultArgsHandler, CommonServiceExtension, CommonAppExtension, FluentValidationExtension, JWTSetting, Extension/SerilogExtension, Middlewares/
  src/Services/{S}/
    AcMECloud.{S}.API             Program.cs, ServiceExtension.cs, GlobalUsings.cs, Constants/{S}SwaggerOperationDocs.cs, Controllers/{Feature}/, Validators/{Feature}/,
                                     appsettings{,.Development,.Pilot,.Staging,.Live}.json, Properties/{launchSettings.json, PublishProfiles/FolderProfile.pubxml}
    AcMECloud.{S}.Application     Constants/{S}MessageCatalog.cs, Contracts/{Feature}/I{Feature}Service.cs, Services/{Feature}/{Feature}Service.cs, GlobalUsings.cs
    AcMECloud.{S}.Infrastructure  QueryText.cs, StoredProcedure.cs, Params.cs, Interfaces/{Feature}/, Repositories/{Feature}/, Models/Input/{Feature}/, Models/Output/{Feature}/, GlobalUsings.cs
  tests/Services/{S}/AcMECloud.{S}.API.Tests, AcMECloud.{S}.Application.Tests     xUnit
  tests/Shared/AcMECloud.Unified.Tests, AcMECloud.Core.Tests, AcMECloud.Persistence.Tests, tests/Gateway/AcMECloud.Gateway.Tests   xUnit (shared code and gateway)
```

Services today (16): `Auth` 5205, `Masters` 5206, `Finance` 5207, `Investments` 5208, `Budget` 5209, `Assets` 5210, `Payroll` 5211, `Reports` 5212, `Utilities` 5213, `Office` 5214, `Migration` 5215, `Tools` 5216, `Tickets` 5217, `Administration` 5218, `Common` 5219, `Mapping` 5220 (gateway 5200; `Common` is an ordinary service, not a shared project). Fourteen are empty skeletons: no controller action, no endpoint, no table yet; `Auth` has the sign-in of phase Admin 01 and the users, roles, rights and profile of phase Admin 02, `Administration` the Reply Ticket of phase Admin 07 (what each service holds is in its `.claude/architecture/{S}/backend.md`). Reference graph: `API -> Application, AcMECloud.Core`; `Application -> Infrastructure, AcMECloud.Unified`; `Infrastructure -> AcMECloud.Persistence -> AcMECloud.Unified`. Never reference another service's projects. a type named exactly like its service or feature (`Budget`, `Office`, `Common`) is hidden by that service's namespace inside its own code: name a row or helper type more specifically.

## Step 0 - Discover the host project's conventions FIRST

Before writing code, open the skeleton of the service you change (and, once one exists, a recently built feature) and mirror it:

- The real project, namespace and folder names (`Repositories`, correctly spelled; `Contracts` for service interfaces; `Interfaces` for repository interfaces).
- The `GlobalUsings.cs` of each of the three projects: a namespace a file needs is added there, never at the top of the file (rule 0.10).
- The shared helpers you must reuse before writing anything: `ResultArgs`, `ErrorCodes`, `AppLogger`, `ConversionHelper`, `CommonMethods`, `HashEncryption`, `IFileHandlerService`, `ISmtpMailService`, `IDapperHandler`, `IHttpBearerTokenCache` (rule 0.17 and 0.19).
- That the data layer has three files next to the repository, `QueryText.cs`, `StoredProcedure.cs` and `Params.cs`, and that a repository never contains SQL text, a procedure name or a parameter name literal (rule 0.4).

---

## 0. STYLE RULES (MUST FOLLOW)

### 0.1 No file header, no file-level `using`
Every `.cs` file starts directly with `namespace` (block-scoped). There is no copyright header and no `using` line (the 10 `Program.cs` files start with top-level statements; every file is UTF-8 without BOM). A namespace a file needs is a `global using` in its project's `GlobalUsings.cs` (rule 0.10).

> **Scope of rules 0.2, 0.3, 0.14, 0.15 and 0.17:** they are the standard for every new file and every file you touch in a service project. Shared and gateway code that differs (section 20) is not rewritten as a drive-by.

### 0.2 Primary constructor is ONE line (controller, service, repository, every class)
The whole primary constructor (class name, every injected parameter and the base or interface list) is on a single line, however many dependencies there are. Never one parameter per line. The `:` before the base list has no space in front of it (`...logger): ICurrencyService`), as `.editorconfig` requires (`csharp_space_before_colon_in_inheritance_clause = false`). A constructor that only stores its parameters is a primary constructor (IDE0290 is an error). A skeleton class has no constructor parameters until its first method uses one.
```csharp
// YES
public class CurrencyService(ICurrencyRepository repository, ILogger<CurrencyService> logger): ICurrencyService

// NO
public class CurrencyService(
    ICurrencyRepository repository,
    ILogger<CurrencyService> logger): ICurrencyService
```

### 0.3 Controller action body is ONE return line
The body of every action is exactly one `return ApiResultArgs(await service.XxxAsync(...), APIHttpType.Xxx);` on one line; never `var result = ...; return ...;`.
```csharp
return ApiResultArgs(await service.GetCurrencyListAsync(query), APIHttpType.HttpGet);
```
One exception (CA1062, rule 0.16): when the action dereferences one of its own parameters (for example `file.OpenReadStream()` on an `IFormFile`), `ArgumentNullException.ThrowIfNull(file);` goes on the line before the return. Nothing else goes before it. Invalid DTOs never reach the action: FluentValidation answers 400 first (rule 0.20).

### 0.4 Data access: EF Core for simple CRUD, Dapper for lists and heavy queries, three constant files, a data call is ONE line
- **Which tool.** **EF Core** (the injected `{Context}`) for simple CRUD on one entity: insert, update, delete, get by id, an exists check. **Dapper** (the injected `IDapperHandler`) with a stored procedure or a `QueryText.cs` query for every list (paging, sorting and search stay in SQL, rule 0.28), reports, exports, multi-table writes, batch and heavy queries, and every write to `AcmeCloud_AuditLog`. A repository may use both. The scaffolded entities (`AcMECloud.Persistence.Entities.Models.Sdb` / `.Sso`) never leave the repository: it maps them to Result DTOs (rule 0.5). EF Core reads use `AsNoTracking()`; no lazy loading; no `Include` chains that load more than the screen shows; EF Core never runs raw SQL (`FromSqlRaw`, `ExecuteSqlRaw`, `SqlQueryRaw`): raw SQL is a `QueryText.cs` constant run through Dapper. Audit columns are set from `UserContextData` before `SaveChangesAsync` (rule 0.9).
- **The data is the existing system's** (`admin_portal`, `AcmeCloud_SDB`, used exactly as they are, rule 0.24, `existing-database` skill). Mirror how the legacy code read and wrote it: a procedure the legacy code called is called, not replaced by EF Core writes, unless the phase document says so.
- **Stored procedures** are the existing ones. The repository calls them through `IDapperHandler` with `CommandType.StoredProcedure`. The procedure name is a constant of `{InfraProject}/StoredProcedure.cs` holding the **existing procedure's name, copied exactly**, without the database name (rules 0.24 and 0.25). If the procedure selects its branch by an action parameter, the repository passes it as `(int)DefaultNumber.X` (rule 0.25).
- **Parameter names** are constants of `{InfraProject}/Params.cs`, the only place where a SQL parameter name is written. `Params` groups them in nested static classes, the way the message catalog groups its texts: **`Params.Common`** holds the parameters every procedure of the service can take (`ActionId` and the paging parameters `PageNumber`, `PageSize`, `Search`, `SortBy`, `SortDescending`) and any parameter that two or more controllers of the service use; **`Params.{Controller}`** (named like the API controller without the `Controller` suffix, for example `Params.Currency` for `CurrencyController`) holds the parameters only that controller's procedures take. A parameter is declared once: in `Common` when two or more controllers use it, otherwise in its controller's class. Add the controller's class when the controller is added. Parameters are passed as a `DynamicParameters` built with those constants (`Params.Common.ActionId`, `Params.Currency.Name`), with the exact `DbType` (rule 0.28). The constant equals the parameter name **exactly as the existing procedure declares it** (rule 0.25), which MySqlConnector matches by name; the names in `Params.Common` are the skeleton's defaults and take the existing names when the first procedure that uses them says otherwise.
- **Raw MySQL text** is a `const string` in `{InfraProject}/QueryText.cs`: the existing system's query **copied unchanged** (or one the phase document asks for), with the existing table and column names and named parameters (`@name`), never concatenated; a value the legacy query concatenated becomes a parameter and is reported to the owner. One constant per query named `{Feature}{Purpose}`.
- Never write SQL text, a procedure name or a parameter name literal inside a repository: it uses `QueryText.X`, `StoredProcedure.X`, `Params.Common.X` and `Params.{Controller}.X`.
- A data call is ONE line:
```csharp
CurrencyResult? row = await dapperHandler.QueryFirstOrDefaultAsync<CurrencyResult>(StoredProcedure.CurrencyManage, parameters, CommandType.StoredProcedure);
bool exists = await dbContext.Currencies.AsNoTracking().AnyAsync(currency => currency.Code == code);
```
- No EF Core migrations, no `EnsureCreated`, no `OnConfiguring`: the tables are the existing database's and the connection comes from `ConnectionStrings:ConnString`. An action value passed to an existing procedure is always a `DefaultNumber` member (rule 0.25).

### 0.5 Repository results: typed Result DTOs; entities never leave Infrastructure
- Input -> `{InfraProject}/Models/Input/{Feature}/{Feature}DTO.cs` (class `{Feature}DTO`); output -> `{InfraProject}/Models/Output/{Feature}/{Feature}Result.cs` (class `{Feature}Result`); list/search input -> `{Feature}QueryDTO` in `Models/Input/{Feature}/` (rule 0.15). Never put a file directly in `Models/Input` or `Models/Output`.
- A repository returns `List<{Feature}Result>`, `{Feature}Result?`, `int` (new id or rows affected) or `bool`. It returns only Result DTOs: a change to a table or procedure column must not change the API. `dynamic` is not used in this solution.
- Dapper maps result columns to Result properties by name: the columns keep their existing names and `DapperHandler` maps snake_case to PascalCase (`created_at` -> `CreatedAt`, `MatchNamesWithUnderscores`); a column that does not map by name is mapped in the repository, never by changing a copied query. An EF Core entity (`AcMECloud.Persistence.Entities.Models.{Sdb|Sso}`) is mapped to a Result inside the repository (a `Select` projection for a read) and never returned, logged as a whole or bound from a request.

### 0.6 try/catch lives ONLY in the Service
- **Controller:** no try/catch, no logging, no data access.
- **Service:** business rules + try/catch + `AppLogger` + `ResultArgs`.
- **Repository:** data access only (`{Context}` and / or `IDapperHandler`, rule 0.4), no try/catch, no `ResultArgs`, no logging. An exception it throws is caught by the service; anything that still escapes is turned into a JSON 500 by `GlobalExceptionHandlerMiddleware` (the exception text is never sent to the client).
- Transactions: a unit of work that changes more than one table is one repository method, either one call of the existing procedure that makes the changes (the way the legacy code did it), or one EF Core `SaveChangesAsync` (which is one transaction), so the service never half-commits. Never mix a DbContext save and a Dapper call in one unit of work.

### 0.7 Regions by HTTP verb, only for the verbs the file uses (controller, service, repository and their interfaces)
Group methods in `#region GET Methods`, `POST Methods`, `PUT Methods`, `DELETE Methods`, in that order. Create a region only when the file has a method of that verb; never leave an empty region as a placeholder; a class with no methods has no region. When you add the first method of a verb, add its region in order; when you remove the last, remove the region. There is no `#region Private Helper Methods` (rule 0.17). If `StyleCop.Analyzers` is ever referenced, set `SA1124` to `none` in `.editorconfig` instead of dropping the verb regions (the file currently lists `SA1124 = error`, which does nothing until the package exists).
```csharp
#region GET Methods
/// ... GetCurrencyListAsync ...
#endregion GET Methods
```

### 0.8 XML comments are REQUIRED on everything, and `<inheritdoc />` is never used
- every class, interface, enum and record;
- **every method and property, in every layer and every project**: controller action, service method, repository method, validator, converter / helper method, DTO and Result property, interface member **and the class member that implements it**, using the template in section 15 (`<summary>`, `<remarks>` with Purpose / Request Flow / Validation Details / Business Logic / Repository or Service Interaction / Response Details, every `<param>`, `<typeparam>`, `<returns>`, `<exception>` where one is thrown, controller `<response>` tags);
- test helper classes and their members.

**`/// <inheritdoc />` (and `<inheritdoc cref="..." />`) is forbidden everywhere**: in the API, Application and Infrastructure projects, the shared projects, the gateway and the tests. An implementing member writes its own complete comment that says what *this* implementation does (the interface says what, the implementation says how: which procedure and ActionId, which rule, which message). Copy the interface comment and adjust it when the text is the same. A missing comment, an `inheritdoc` or a one-word summary is a defect. `CS1570`, `CS1572` and `CS1573` are errors (rule 0.16): a `<param>` for every parameter or none, well-formed XML (`&lt;` for a literal `<`). A missing comment is not reported by the build (`CS1591` is off) but this rule requires it; before finishing, `grep -rn "inheritdoc" Source` must find nothing. Swagger text is separate (rule 0.22).

### 0.9 The signed-in user comes from `UserContextData`; audit columns are never taken from the client
Whenever a feature needs to know who is signed in (creator / updater columns, a role check, a scope by branch or region, an audit entry), it uses **`AcMECloud.Unified/Models/UserContextData.cs`** and processes the values from it: `UserContextData.UserId` and the signed-in user's `UserDetails` row (`UserId`, `UserName`, `Email`, `FirstName`, `LastName`, `RoleId`, `RoleName`, `HeadOfficeCode`, `BranchCode`, `IsActive`; the first row of `UserDetails` is the signed-in user). Never a second current-user class or helper, never a user id, role or scope taken from the request body, a query string, a header the client controls or a method argument, and never a hard-coded value.

**How the context is filled.** The `Auth` service issues the tokens (`JwtTokenGenerator` in `AcMECloud.Core`, phase Admin 01) and writes the user's fields into the JWT claims named by `SessionField` (`UserId`, `UserName`, `Email`, `FirstName`, `LastName`, `RoleId`, `HeadOfficeCode`, `BranchCode`; the last two since ADR-018). Every service rebuilds the same object from the **validated token's claims** (never from a client-sent value), once per request, in one place in `AcMECloud.Core` (a scoped registration in `CommonServiceExtension` or a small middleware after `UseAuthentication`, beside `LoggingContextMiddleware`, which already reads the `UserId` claim). That one registration exists (`UserContextData.FromClaims`, registered scoped by `AddCommonServicesSetup`); it must not be duplicated per service or per feature. The id type of `UserContextData.UserId` (an `int` today) is fixed together with the database key decision (database note, open items).

**Using it:**
- The class that needs the user takes `UserContextData` on its one-line primary constructor and reads `userContext.UserId` / `userContext.UserDetails` (read only: no feature writes to it). Audit stamping is done in the **repository**; a role or scope check is done in the **service**; the controller never reads the user to pass it down.
- Tables with creator / updater columns (suggested names `created_by`, `created_at`, `updated_by`, `updated_at`, database note decision 4): **insert** sets `CreatedBy` / `CreatedAt` only; **update, status change and delete** set `UpdatedBy` / `UpdatedAt` only; never both on one save, never the other kind.
- `CreatedBy` / `UpdatedBy` are not properties of any Input DTO and never appear in a request body.
- A user whose `IsActive` is false, or a request with no user row, is answered `ErrorCodes.UnAuthorized` by the service before any data is touched.

### 0.10 No file-level `using` - every namespace is a global using in `GlobalUsings.cs`
A file has no `using` line (rule 0.1). Each of the three service projects has its own `GlobalUsings.cs` listing the namespaces its files use (section 13). Add a `global using` for a new namespace there together with the first file that needs it: a `global using` of a namespace that holds no type fails the build (CS0246), and an unused one fails it too (IDE0005 is an error; it is reported because `Directory.Build.props` generates the documentation file). Format: `System*` first, a blank line between root namespaces, alphabetical inside a group, `global using static` last. If two namespaces make a type name ambiguous (CS0104), fix it at the use site with the full name or a type alias in that one file, never by dropping the global using.

### 0.11 Configuration values come through a typed settings class
Never read `configuration["Section:Key"]` in a service or repository. Add a settings class and bind the section once, the way the shared ones are (`JWTSetting`, `SmtpMailConfig`, `ApplicationFilePathSetting`):
```csharp
public class CurrencyImportSetting
{
    /// <summary>Name of the configuration section.</summary>
    public const string SectionName = "CurrencyImport";

    /// <summary>Gets or sets the relative folder, under ApplicationFilePath:Doc_BasePath, for import templates.</summary>
    public string TemplateFolder { get; set; } = "Templates/Currencies";
}
// ServiceExtension: services.Configure<CurrencyImportSetting>(configuration.GetSection(CurrencyImportSetting.SectionName));
// consumer:         public class CurrencyService(IOptions<CurrencyImportSetting> options, ...): ICurrencyService
```
- Location: `AcMECloud.Unified` (the Application project can see it) in a folder named for the topic with the namespace equal to the folder (IDE0130 is an error); `AcMECloud.Core` only for settings that hosts alone use (`JWTSetting`).
- XML comments on the class and every property; defaults and trimming live in the property so callers never repeat them (C# 14 `field` keyword for a normalising setter, IDE0032).
- When you add a setting, add its key to **every** `appsettings.{Development,Pilot,Staging,Live}.json` of each host that reads it. Never copy credentials or connection strings into code, docs or a new file; the committed settings already hold real secrets (backend note, section 7).

### 0.12 Log and error text lives in catalogs, never inline
Each service has `Application/Constants/{S}MessageCatalog.cs` (for example `src/Services/Masters/AcMECloud.Masters.Application/Constants/MastersMessageCatalog.cs`) with three static classes: `{S}ErrorCodes` (service-specific `StatusCode` values in addition to the shared `ErrorCodes`), `{S}Messages` (user-facing `StatusMessage` text in addition to the shared `ErrorMessages`) and `{S}LogMessages` (log templates). A further feature may add `{Feature}MessageCatalog.cs` in the same folder.

**Which catalog gets a constant:** put it in `AcMECloud.Unified/MessageCatalog.cs` **only** when the code that uses it is shared by all (or several) services: an `ErrorCodes` / `ErrorMessages` value every service returns, or the log templates of a helper that itself lives in `AcMECloud.Unified` (`SmtpLogMessages` for the mail service, `HttpClientLogMessages` for `HttpBearerTokenCache`). Anything that one service (or one of its features) uses goes in **that service's own** `{S}MessageCatalog.cs`, even when another service may one day need something similar: move it to Unified in a separate change when the second service actually uses it, and then delete the copy. Never add a constant to Unified "in case". Log with `AppLogger`, never with the `ILogger.LogX` extension methods (CA1848, CA2253 and CA2254 are errors): named placeholders only, the number of arguments equals the number of placeholders (0 to 6), `null` as the exception when there is none. This includes warnings and the text of `throw new ...Exception(...)`.
```csharp
// YES
AppLogger.LogWarning(logger, null, MastersLogMessages.CurrencyNotFound, id);
throw new InvalidOperationException(MastersMessages.CurrencySettingMissing);

// NO
logger.LogWarning("Currency {Id} not found", id);
throw new InvalidOperationException("CurrencyImport:TemplateFolder is empty.");
```
Not covered: e-mail subjects and HTML bodies (content, kept in `MailContents`). Constants never go into `AcMECloud.Unified` for one service's use.

### 0.13 No magic numbers: named values only
- A `StatusCode` is a named constant (`ErrorCodes.NoRecordFound`, `CurrencyErrorCodes.NameExists`), never a bare number.
- Fixed defaults and flags use `DefaultNumber` / `DefaultValues` (`AcMECloud.Unified/Enums`) or a named constant; database parameter types use `DbDataType` (never renumber it).
- A domain status (for example an invoice status or a payment status) is an `enum` in the owning service, never in `AcMECloud.Unified`. Its numeric values are fixed once stored.
- Comments and XML docs may still say "status 3" in words.

### 0.14 Member signatures and attributes are ONE line
Every method declaration in controllers, service contracts, services, repository interfaces and repositories is written on one line: modifiers, return type, name, the whole parameter list. Attributes (`[HttpGet]`, `[ActionName(...)]`, `[ApiExplorerSettings(...)]`, `[SwaggerOperation(...)]`, `[FromQuery]` on a parameter) are one line each. Long lines are accepted; the way to keep a line short is rule 0.15, not wrapping.
```csharp
[HttpGet]
[ActionName(ApiActionName.Masters.GetCurrencies)]
public async Task<IActionResult> GetCurrencies([FromQuery] CurrencyQueryDTO query)
{
    return ApiResultArgs(await service.GetCurrencyListAsync(query), APIHttpType.HttpGet);
}
Task<ResultArgs> GetCurrencyListAsync(CurrencyQueryDTO query);
```

### 0.15 At most 3 parameters per method - more inputs go into a DTO
A controller action, service method, repository method or interface member takes **no more than 3 parameters** (a trailing `CancellationToken` counts, and is always last: CA1068).
- **List / search / filter endpoints:** one `{Feature}QueryDTO` bound with `[FromQuery]`, carrying paging, search and filters. Give properties defaults (`Page = 1`, `PageSize = 20`), document each, make optional values nullable (`string? Search`, `int? RegionId`). A non-nullable reference property without a default would make `[ApiController]` answer 400 (CS8618 is an error anyway).
- **Create / update:** the body DTO plus at most identifiers (`UpdateCurrencyAsync(int id, CurrencyDTO input)`). No `createdBy` / `updatedBy` parameters (rule 0.9).
- **Anything else with 4+ scalars:** introduce an Input DTO named for what it carries.
- Paging, search and sort **limits are not clamped in the service** (rule 0.17.3): the page, the page size (1 to `Constant.Paging.MaxPageSize`), the search text and the sort column come from `PagedQueryDTO` and are validated by `PagedQueryDTOValidator` (`AcMECloud.Core`), which the feature validator includes (rule 0.26); out-of-range values answer 400 (rule 0.20), and the procedure applies the page as given (rule 0.28).
```csharp
public class CurrencyQueryDTO: PagedQueryDTO
{
    /// <summary>Gets or sets the region the currencies are listed for, or null for all.</summary>
    public string? RegionCode { get; set; }
}
```

### 0.16 `Source/Backend/.editorconfig` is enforced by the build

**Full rule in `references/editorconfig.md`. Read it when the build reports an analyzer or style error, or before changing `Source/Backend/.editorconfig`.**

### 0.17 No private methods and no private limit constants in a service project; shared logic goes to the common projects
Applies to every controller, service, repository, validator, DTO or other class of the **API, Application and Infrastructure** projects of a service.

1. **No private methods.** No `private` (or `private static` / `private async`) method, no local function and no lambda or `Func` / `Action` variable used as a helper. The logic goes inside the public method that needs it, even when it grows. A `#region Private Helper Methods` is never written.
2. **Shared logic is a public common method, not a page-specific helper.** Search first: `AcMECloud.Unified` (`CommonMethods`, `ConversionHelper`, `HashEncryption`, `AppLogger`, `MailService/`, `Services/`), `AcMECloud.Persistence` (`IDapperHandler`) and `AcMECloud.Core` (`BaseController`, extensions, middleware). Use what exists. Only when nothing fits **and** the logic is not specific to one feature, add a public (static or injected) method with full XML docs to the fitting shared class, so the next feature calls the same code. Behaviour shared by all controllers (such as turning a file result into `File(...)`) belongs on `BaseController`. Logic specific to one feature is written in the public method, not extracted: a feature-specific helper is not allowed, private or public.
3. **No private limit or default constants.** A class must not declare a `private const` or `private static readonly` for a paging default or maximum, a search length, a sort-column allow-list or a field length. Field limits are public constants shared by the validator and the entity configuration (rule 0.20); paging limits are rules of the query DTO's validator; a value that is a platform-wide rule is defined once, public, in `AcMECloud.Unified`; a value that differs per environment is a setting (rule 0.11). The service passes values on as they arrive and does not clamp, truncate or whitelist them. Constants that are not limits (a media type, a sheet name) may be `private const` when only that class uses them.
```csharp
// NO: limits copied into the service
private const int MaxPageSize = 100;
PageSize = Math.Min(query.PageSize, MaxPageSize),

// YES: the validator owns the range, the service passes the value on
PageSize = query.PageSize,
```
4. **Allowed:** `Program` top-level statements; private fields holding injected services or state (`_camelCase`); `[GeneratedRegex]` declared as a partial property (`[GeneratedRegex(@"...")] private static partial Regex Name { get; }`, the class is `partial`); private nested types.
5. **Review check** over the files of the change (must print nothing for a service project):
```powershell
Select-String -Path (Get-ChildItem src/Services -Recurse -Filter *.cs) -Pattern '^\s+private\s+(static\s+|async\s+|partial\s+)*[\w<>\?\.,\[\] ]+\s+\w+\s*(<[^>]*>)?\('
Select-String -Path (Get-ChildItem src -Recurse -Filter *.cs) -Pattern 'Private Helper Methods'
```

### 0.18 Every file save, read or download is rooted at `ApplicationFilePath:Doc_BasePath`
Applies to every feature that stores, reads or hands out a file: templates, exports, uploads, images, attachments.

1. **One root per service, provided for that service.** Every service that stores files has its own `ApplicationFilePath:Doc_BasePath` (typed `ApplicationFilePathSetting.DocBasePath`, rule 0.11), the physical folder path **provided for that service** by its owner or the deployment, in each of its `appsettings.{Environment}.json` files. There is **no default**: not in code, not in configuration, and never the gateway's `wwwroot`; `FileHandlerService` throws `InvalidOperationException` when the value is empty, so a missing path is found on the first use. Two services never share a folder. The location of every file is that root plus a **relative** path. No feature adds its own base path (`UploadPath`, `FileRoot`, ...), no hard-coded drive or folder, no path derived from `wwwroot` or the content root, no second copy of the setting under another key.
2. **The relative path is the feature's own**: a constant layout kept with the feature (`Invoices/{InvoiceId}/Documents/{file}`) or a relative-path key in the feature's own settings section. Never absolute, never repeating the root.
3. **Reuse.** Saving, moving, reading and deleting go through `IFileHandlerService` (`AcMECloud.Unified/Services`; registered by `AddFileHandlerSetup` in every service): `SaveUniqueFileAsync`, `SaveFileWithOriginalNameAsync`, `SaveFileAsAsync`, `ReplaceFileAsync`, `GetFileAsync`, `DeleteFile`, `MoveFile`. It creates folders and rejects any path that would leave the root. Do not write a feature-specific file reader or writer; extend the shared one.
4. **Downloads.** The service returns the bytes inside the result and the controller answers with `File(...)`; the browser never gets a path. A file that does not exist answers 404 (`ErrorCodes.NotFound` plus a message constant); a missing or empty setting is a configuration fault: 500, logged, with the setting name in the message.
5. **A service folder is not a web folder.** Files leave a service only through its authenticated download action (point 4). Never point `Doc_BasePath` at a folder that IIS or any web server serves (the gateway serves no static files), and never expose the folder as a virtual directory: grant dossiers, budgets, bank letters and reports are confidential. Deleting a record does not delete its files by itself: the service that owns the folder removes them (`IFileHandlerService.DeleteFile`) in the same operation.

### 0.19 Data conversion lives in a common converter, written once
Any conversion of a value from one type or form to another: text to number, date, boolean or decimal; date and time formatting and parsing; UTC and time zones; code or phone normalising; bytes to Base64 or to a size text; reading a typed value out of a dictionary or dynamic row.

1. **Never convert inside a feature.** No own parse, format or normalise logic in a controller, service, repository, validator or builder (and, rule 0.17, not as a private method). Call a common converter.
2. **Look first.** `AcMECloud.Unified/ConversionHelper.cs` (`ToText`, `ToInt16/32/64`, `ToDecimal`, `ToDouble`, `ToFloat`, `ToBoolean`, `ToDateTime`, `ToDateTimeNull`, `ToUtcDate`, `FormatDate`, `FormatDateTime`, `FormatTime`, `FormatDateWithMonth`, `FormatMonthName`, `FormatAge`, `GetWeekOfYear`, `AppendCode`, ...) and `CommonMethods.cs` (`SerializeObject`, `DeserializeObject`, `ToBase64Url`, `FromBase64Url`, `GenerateUniqueFileName`, `GenerateOtp`, `GenerateRandomPassword`, `CalculateAge`, `TrimAllStrings`, ...). Use them with `CultureInfo.InvariantCulture`.
3. **Add a converter only when it is needed, and only in the common place.** "Needed" means no existing method does the job and the same conversion is, or will be, used in more than one place or service. Then:
   - a **general** conversion (text, number, date, boolean) is one `public static` method with full XML docs added to `AcMECloud.Unified/ConversionHelper.cs`;
   - a conversion for a **distinct type or topic** (money, phone, file size, register number, ...) gets its **own file** in `AcMECloud.Unified`, written for that topic only with exactly the methods that are needed, the way `HashEncryption.cs` and `CommonMethods.cs` are separate files: `ConversionHelper` is made a `partial` class in the same change and the file is `ConversionHelper.{Topic}.cs` (for example `ConversionHelper.Money.cs`), so every caller still writes `ConversionHelper.ToX(...)`. A topic that is not a conversion at all (hashing, random values, file names) belongs in its own class file, not in `ConversionHelper`;
   - name the method for the conversion (`ToUtcDate`, `NormalizeCode`, `FormatFileSize`), never for the feature; add a method or overload, never change the behaviour of one that other code calls;
   - never create a converter "for later": no method without a caller in the same change.
   Today every conversion that the three layers of the services need already exists, so **no new converter is needed yet** (only the `Auth` service has feature code, and it converts no value inline).
4. **A one-off stays inline** (`value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)`). Copying fields between your own DTO, Result and entity types is mapping, not conversion.
5. **No swallowed failures.** The `To*` methods of `ConversionHelper` are forgiving (an unparsable value becomes 0, false or a default). Never use them to decide whether user input is acceptable: validate with FluentValidation first (rule 0.20), convert afterwards. A new converter returns a nullable or a `TryXxx` result, or throws; it never returns a default on a parse failure without saying so in its comment.
6. **Time:** store and exchange UTC (`ToUtcDate`, ISO text on the wire); deadlines are evaluated on the **server clock**. Money is `decimal` with an explicit currency, never `double`.

### 0.20 FluentValidation: one validator per Input DTO, before the action runs
`AddFluentValidationSetup` (AcMECloud.Core) adds `FluentValidationFilter`, our own action filter that runs the registered validator of every action argument; an invalid DTO is answered with HTTP 400 and a `ResultArgs` body (`StatusMessage` "Invalid Request.", `Errors[]` of `{field, message}`) **before the controller action runs**.

1. **One validator per DTO**, in `{ApiProject}/Validators/{Feature}/{Dto}Validator.cs`: `public class CurrencyDTOValidator: AbstractValidator<CurrencyDTO>`, auto-registered by `AddValidatorsFromAssembly`. A list endpoint's `{Feature}QueryDTO` has one too (page >= 1, page size in range, search length).
2. **The validator is the server's rule set**: required, length, range, pattern, format (e-mail, phone, code), date range, enum membership, cross-field rules. It never calls the database or another service; rules that need data (name already exists, record in use) are business rules in the service and answer 409 / 422 with a `{S}ErrorCodes` + `{S}Messages` constant.
3. **Limits are public named constants**, shared by the validator and any entity configuration: `public static class CurrencyLimits { public const int NameMaxLength = 100; }` in `{AppProject}/Constants/CurrencyLimits.cs` (the API project sees Application). Limits equal the database column sizes; when a column changes, change the constant; when a field is added, add its constant and rule in the same change. The frontend validator mirrors these values (frontend standards, rule 0.12).
4. **Messages** name the field (`"Name Is Required."`, `"Name Must Be At Most 100 Characters."`) and come from `{S}Messages` constants (rule 0.12), not inline strings.
5. **The server validator is authoritative.** There are no stored procedures to own the limits and formats, so FluentValidation in the API project owns them and the frontend validators mirror them.
```csharp
namespace AcMECloud.Masters.API.Validators.Currency
{
    /// <summary>
    /// FluentValidation validator for CurrencyDTO in the Masters microservice.
    /// </summary>
    public class CurrencyDTOValidator: AbstractValidator<CurrencyDTO>
    {
        public CurrencyDTOValidator()
        {
            RuleFor(input => input.Name).NotEmpty().WithMessage(MastersMessages.CurrencyNameRequired).MaximumLength(CurrencyLimits.NameMaxLength).WithMessage(MastersMessages.CurrencyNameTooLong);
        }
    }
}
```
(`MastersMessages.CurrencyNameRequired` and `CurrencyLimits` are illustrations of constants you add.)

### 0.21 Authorization: signed in is not the same as allowed
- `[Authorize]` goes on every controller class. Leave it off only for endpoints that must be reachable before sign-in (login, forgot / reset password, token refresh) and say why in the class or action comment. `BaseController` and the skeleton controllers carry **no** `[Authorize]` and no fallback policy today, so an unmarked endpoint is open.
- **Every action that takes a token declares the portals it serves (ADR-021):** `[PortalAccess(PortalName.Admin)]` (or `PortalName.HeadOffice`, both, ...) from `AcMECloud.Core`, on the class or the action (an action-level declaration replaces the class's), next to `[Authorize]`, which it does not replace. The filter answers 401 to a token without a known `Portal` claim and 403 to a token of another portal, before any role, right or database check. Everything on `admin_portal` (Auth user management, Administration, Masters) is `Admin` only. The `{S}ControllerPortalAccessTests` of each API test project (`PortalAccessInspector`) fails for an action that is neither `[AllowAnonymous]` nor declared; do not edit the test, add the declaration. User and role ids are looked up only in the database of the token's portal; never treat a head-office role 1 as the admin portal's Admin.
- `[Authorize]` only proves the caller holds a valid token. A mutating service method that must be limited to a role (the roles of AcMECloud are still to be provided by the owner) re-checks the caller's role **on the server**, reading rights fresh from the database rather than trusting a claim, a flag in the request or the frontend permission matrix, and answers `ErrorCodes.Forbidden`.
- Scope by branch and region is enforced in the query (`Where`), never by the client sending its own scope.
- Every service validates the JWT (`AddAuthenticationSetup`). The `Auth` service issues every token (`Authentication/SignIn`, then the one-time code exchange `ExchangeSsoCode`: the `admin` app calls both from its own `/login`, ADR-012; `head-office` gets the code from `sso-login` at its `/sso`, phase HeadOffice 01; `.claude/architecture/Auth/backend.md` section 4). A role or menu right is re-read from the database on every request, never trusted from the token. The access checks are the per-service `AccessRightService`s (Auth, Administration; `.claude/architecture/Platform/backend.md` section 2.5), called first by each guarded service method; the only shared access filter is the portal declaration above. **Exception (ADR-018, owner decision):** outside Auth (today the `Administration` access check) the user id, role, user name, head office code and branch code are the session values of `UserContextData`, not read again from `user_info`; the rights of that role are still read from the menu tables on every request. Since ADR-021 the exception holds only for a token whose `Portal` is `Admin`: the check answers 403 to any other portal before it looks at the role. Accepted consequence: a user deactivated or given another role after sign-in keeps access until the token expires (`.claude/architecture/Platform/backend.md` section 7 item 3). Auth itself still re-reads the caller.

### 0.22 Swagger text and action names are constants
- Controller: `[ApiExplorerSettings(GroupName = SwaggerModuleDoc.{S})]` (constant in `AcMECloud.Unified/Constant.cs`).
- `[ActionName(ApiActionName.{S}.{Name})]`, never a string literal. Add `public const string GetCurrencies = nameof(GetCurrencies);` to the service's nested class in `AcMECloud.Unified/ApiActionName.cs`.
- `[SwaggerOperation(Summary = {S}SwaggerOperationDocs.GetCurrenciesSummary, Description = {S}SwaggerOperationDocs.GetCurrenciesDescription)]` on **every action, no exception**: a `{Action}Summary` (a few words) and `{Action}Description` (one sentence) pair in `{ApiProject}/Constants/{S}SwaggerOperationDocs.cs`. Group them in nested classes per feature once a service has several.
- `[SwaggerTag({S}SwaggerOperationDocs.{Feature}ControllerDescription)]` on **every controller**, under `[ApiExplorerSettings]`: one sentence in the same constants class (`public const string CurrencyControllerDescription = "...";`). It is the text under the controller name on the Swagger and Scalar pages. Write it for the person reading the documentation: what the endpoints are for, not how they are built.
- **Enforced by a test.** `SwaggerDocsInspector.FindMissingDocs(assembly)` (`AcMECloud.Core`) lists every controller without a group name or tag description and every public action without a non-empty summary and description (an action marked `[NonAction]` or `[ApiExplorerSettings(IgnoreApi = true)]` is skipped). Each service has `API.Tests/Controllers/{S}/{S}ControllerSwaggerDocsTests.cs`, which fails with the missing item named, so adding an action without its `[SwaggerOperation]` breaks `dotnet test`. Do not edit that test to make it pass; add the attribute.

### 0.23 Tests are created in the same change as the code, in the mirrored folder structure (MUST)

**Full rule in `references/testing.md`. MUST be read before writing or changing any test.**

### 0.24 The existing databases are used as they are: no scripts, no changes

**Full rule in `references/sql-objects.md`. MUST be read before code uses a table, procedure, function, view or query of `admin_portal` / `AcmeCloud_SDB`.**

### 0.25 MySQL objects: database, names and ActionId

**Full rule in `references/sql-objects.md`. MUST be read before naming a constant for an existing object or passing an ActionId.**

### 0.26 DTOs and Results use inheritance: shared columns once, in a base class
- Columns that two or more Input DTOs, or two or more Result classes, share are declared **once in a base class** and the others inherit it. Never copy a block of properties from one DTO or Result to another.
- **Input** (`{InfraProject}/Models/Input/{Feature}/`): `{Feature}BaseDTO` holds the editable columns every save/update input has; `{Feature}DTO: {Feature}BaseDTO` adds what only the save needs (for example `Id`); `{Feature}QueryDTO` carries the list search and inherits the shared paging columns (`Page`, `PageSize`, `Search`) from one `PagedQueryDTO` that already exists in `AcMECloud.Unified/Models` (`PageNumber`, `PageSize`, `Search`, `SortBy`, `SortDescending`) together with `PagedResult<T>` (`Items`, `TotalCount`, `PageNumber`, `PageSize`) and the `PagedQueryDTOValidator` in `AcMECloud.Core`.
- **Output** (`Models/Output/{Feature}/`): `{Feature}BaseResult` holds the columns every output of the feature shows; `{Feature}Result: {Feature}BaseResult` adds the detail columns; a lookup or summary result inherits only the base.
- **Only the columns that are needed.** A DTO or Result inherits from the **narrowest** base that carries the columns it needs and never from one that brings columns it must not expose or does not use. When a base would hand a derived class a column it does not need, split the base into smaller ones (for example a key-only `{Feature}IdDTO`, then `{Feature}BaseDTO: {Feature}IdDTO`) instead of leaving unused columns in place. Audit columns (`CreatedBy`, `CreatedAt`, `UpdatedBy`, `UpdatedAt`) are never in an Input base (rule 0.9); a Result that shows them inherits them from a small audit base used only by the Results that need it.
- At most three levels. A base used by several services lives in `AcMECloud.Unified/Models`; a base used by one service stays in that service. No inheritance between services' own DTOs.
- Each property is declared once with its own XML comment; a derived class documents only the properties it adds (rule 0.8, no `<inheritdoc />`).
- Validators follow the same shape (rule 0.20): `{Feature}BaseDTOValidator: AbstractValidator<{Feature}BaseDTO>` holds the shared rules and `{Feature}DTOValidator` calls `Include(new {Feature}BaseDTOValidator())` before its own rules. Dapper maps result columns onto inherited properties like any other.
```csharp
public class CurrencyBaseDTO
{
    /// <summary>Currency name.</summary>
    public string Name { get; set; } = string.Empty;
}

public class CurrencyDTO: CurrencyBaseDTO
{
    /// <summary>Currency identifier; 0 when a currency is being added.</summary>
    public int Id { get; set; }
}

public class CurrencyQueryDTO: PagedQueryDTO
{
    /// <summary>Region the currencies are listed for, or null for all.</summary>
    public string? RegionCode { get; set; }
}
```

### 0.27 The API writes every message the user sees (the frontend toast shows it unchanged)
The frontend constructs no message (frontend-standards F-11). A toast shows the **page title** (known to the page, for example "Currency Details") as its title and **`ResultArgs.StatusMessage` exactly as the API sent it** as its message, for example "Saved Successfully." Everything that makes the toast correct is therefore the API's job:
1. **Every outcome sets both `StatusCode` and `StatusMessage` explicitly in the service**: success, no record, duplicate, business-rule failure, forbidden, error. The `ResultArgsHandler` fallback texts are only a safety net: never rely on them for a save, update or delete, and never return an empty or technical message (no exception text, SQL, ids, "null").
2. **Standard wording, reused from `ErrorMessages` in `AcMECloud.Unified`** (do not re-invent it per service): save `SavedSuccessfully` ("Saved Successfully.") with `ErrorCodes.Created`; update `UpdatedSuccessfully` ("Updated Successfully.") with `ErrorCodes.Success`; delete `DeleteSuccess` ("Deleted Successfully.") with `ErrorCodes.Success`; failures `SaveFailed`, `DeleteFailed`, `Exist`, `NoRecordFound`, `Forbidden`, `UnAuthorized`, `InternalServerError`.
3. **Service-specific text** (a business rule such as "A Currency With This Name Already Exists.") is a constant in `{S}Messages`, used with `ErrorCodes.Conflict`, `UnprocessableEntity` or `Forbidden`. A message is a complete sentence for the end user: sentence case, ends with a period, same tense and voice as the standard ones, no placeholder left for the UI to fill (the service formats values with `string.Format` before it answers).
4. **Field validation text** comes from the validator (`.WithMessage({S}Messages.X)`), written for the user ("Name Is Required."): the 400 body carries it and the form or toast shows it as sent.
5. **The status code decides the toast type** (2xx success, 4xx warning or error, 5xx error); only the API decides the text.
6. A service test asserts both the `StatusCode` and the exact `StatusMessage` of every outcome (rule 0.23).
7. **Message wording is Title Case.** Every word of a user-visible message starts with a capital letter, including short words, and the message ends with a period: "Saved Successfully.", "Updated Successfully.", "Deleted Successfully.", "Failed To Save Record.", "Name Is Required.". This applies to the shared `ErrorMessages`, to every `{S}Messages` constant and to validator messages. A one-word status text (`Success`, `Failed`) stays as it is; a name or code inside a message keeps its own spelling.

### 0.28 Queries are fast by design: optimise every query, page every list on the server (MUST)

**Full rule in `references/sql-objects.md`. MUST be read before any list, query or procedure call is written.**

## 1. WHERE EACH FILE GOES

| Layer | Project | Folder / file |
|---|---|---|
| Controller | `{ApiProject}` | `Controllers/{Feature}/{Feature}Controller.cs` |
| Validator | `{ApiProject}` | `Validators/{Feature}/{Dto}Validator.cs` |
| Swagger text | `{ApiProject}` | `Constants/{S}SwaggerOperationDocs.cs` |
| DI | `{ApiProject}` | `ServiceExtension.cs` -> `AddDIServicesSetup()` |
| Service contract | `{AppProject}` | `Contracts/{Feature}/I{Feature}Service.cs` |
| Service | `{AppProject}` | `Services/{Feature}/{Feature}Service.cs` |
| Message catalog | `{AppProject}` | `Constants/{S}MessageCatalog.cs` (or `{Feature}MessageCatalog.cs`) |
| Field limits | `{AppProject}` | `Constants/{Feature}Limits.cs` |
| Repository interface | `{InfraProject}` | `Interfaces/{Feature}/I{Feature}Repository.cs` |
| Repository | `{InfraProject}` | `Repositories/{Feature}/{Feature}Repository.cs` |
| Input DTO / query DTO | `{InfraProject}` | `Models/Input/{Feature}/{Feature}DTO.cs`, `{Feature}QueryDTO.cs` |
| Output model | `{InfraProject}` | `Models/Output/{Feature}/{Feature}Result.cs` |
| Raw SQL (MySQL text) | `{InfraProject}` | `QueryText.cs` (`const string`, one per query, `{Feature}{Purpose}`; the existing query text, copied unchanged) |
| Stored procedure names | `{InfraProject}` | `StoredProcedure.cs` (`const string`, the existing procedure name copied exactly, no database name, rule 0.25) |
| SQL parameter names | `{InfraProject}` | `Params.cs` (nested static classes: `Params.Common` for shared parameters, `Params.{Controller}` per controller; `const string` equal to the parameter name exactly as the existing procedure declares it) |
| EF Core contexts and entities | `AcMECloud.Persistence` (shared, generated) | `Entities/Data/{Context}.cs` (generated, never edited) + `{Context}.Config.cs` (hand-written `OnModelCreatingPartial`), `Entities/Models/{Sdb,Sso}/` (generated); regenerated from the existing databases by `Source/Backend/tools/scaffold-db.ps1` |
| Global usings | each project | `GlobalUsings.cs` |
| Action names | `AcMECloud.Unified` | `ApiActionName.cs` (nested class per service) |
| Swagger / log name | `AcMECloud.Unified` | `Constant.cs` (`SwaggerModuleDoc.{S}`, `LogName.{S}`) |
| Tests | `tests/Services/{S}` | `AcMECloud.{S}.API.Tests` (`Controllers/{Feature}/`, `Validators/{Feature}/`), `AcMECloud.{S}.Application.Tests` (`Services/{Feature}/`), created with the code (rule 0.23) |
| SQL script | **none** | `admin_portal` and `AcmeCloud_SDB` are the existing system's databases, used as they are; no script for them exists in this repository and none is written (rule 0.24, `Source/Database/README.md`); the existing objects a feature uses are recorded in `.claude/architecture/{S}/database.md` |

URL shape: `api/v1/{Controller}/{Action}`, through the gateway `http://localhost:5200/{kebab}/api/v1/{Controller}/{Action}` (for example `GET /masters/api/v1/Currency/GetCurrencies`). Parameters that are not complex types bind from the **query string**; there are no `{id}` route segments.

Request flow:
```
Client -> Gateway -> {S} API
  -> FluentValidation   (400 with field errors before the action)
  -> Controller         (HTTP only, one-line return)
    -> Service          (try/catch, ResultArgs, AppLogger, business rules)
      -> Repository     ({Context} for simple CRUD; IDapperHandler: stored procedure or QueryText for lists and heavy queries; Result DTOs)
        -> MySQL        (admin_portal for Auth, Administration and Masters, AcmeCloud_SDB for the others)
```

---

## 2. NAMING

Feature: Currency | Service: Masters

| Piece | Name |
|---|---|
| Controller | `CurrencyController` |
| Validator | `CurrencyDTOValidator`, `CurrencyQueryDTOValidator` |
| Service contract / class | `ICurrencyService` / `CurrencyService` |
| Repository interface / class | `ICurrencyRepository` / `CurrencyRepository` |
| Input DTO / query DTO | `CurrencyDTO` / `CurrencyQueryDTO` |
| Output | `CurrencyResult` |
| Limits | `CurrencyLimits` |
| Action constant | `ApiActionName.Masters.GetCurrencies` |
| Query constant | `QueryText.CurrencyCountByName` |
| Procedure constant / procedure | `StoredProcedure.CurrencyManage` / the existing procedure's name (for example `usp_currency_manage`) |
| Table / scaffolded entity / DbSet | the existing table (for example `currency`) / `Currency` (`AcMECloud.Persistence.Entities.Models.Sdb`) / `AcMECloudSdbDbContext.Currencies` |
| Message catalog | `MastersErrorCodes`, `MastersMessages`, `MastersLogMessages` (one catalog per service) |
| Log constant | `MastersLogMessages.FetchCurrenciesFailed` |

Method names = **Verb + Feature + Async**: GET `GetCurrencyListAsync` / `GetCurrencyByIdAsync`; POST `AddCurrencyAsync` / `SaveCurrencyAsync`; PUT `UpdateCurrencyAsync`; DELETE `DeleteCurrencyAsync`. Controller action names match the `ApiActionName` constants (`GetCurrencies`, `SaveCurrency`, `DeleteCurrency`). A type named exactly like a service or feature (`Budget`, `Office`, `Common`) is hidden by that service's namespace inside its own code: give row and helper types a more specific name (`BudgetLine`) or qualify them.

---

## 3. CHECKLIST (DO IN THIS ORDER)

1. `AcMECloud.Unified/ApiActionName.cs` - action constants of the service.
2. `{AppProject}/Constants/{S}MessageCatalog.cs` - `{S}ErrorCodes`, `{S}Messages`, `{S}LogMessages` entries; `{Feature}Limits.cs` for field limits.
3. `{InfraProject}/StoredProcedure.cs`, `Params.cs` and (only if the legacy code used a query, not a procedure) `QueryText.cs` - the constants the repository will use, with the existing names and text (`existing-database` skill).
4. `{InfraProject}/Models/Output/{Feature}/{Feature}Result.cs` - typed result.
5. `{InfraProject}/Models/Input/{Feature}/{Feature}DTO.cs` and `{Feature}QueryDTO.cs` (rule 0.15).
6. `I{Feature}Repository` then `{Feature}Repository` - `{Context}` for simple CRUD, `IDapperHandler` for lists and heavy queries (rule 0.4); inject `UserContextData` when the table has audit columns (rule 0.9).
7. `I{Feature}Service` then `{Feature}Service` - full XML comments, try/catch + `AppLogger` + `ResultArgs`.
8. `{ApiProject}/Validators/{Feature}/{Dto}Validator.cs` (rule 0.20).
9. `{ApiProject}/Constants/{S}SwaggerOperationDocs.cs` - summary / description pair per action and the controller description (rule 0.22).
10. `{Feature}Controller` - `[Authorize]` and `[PortalAccess(...)]` (ADR-021), one-line return, one-line signature (rules 0.3, 0.14, 0.21, 0.22).
11. `ServiceExtension.cs` - `AddScoped` repository and service pair under the matching comment group.
12. `GlobalUsings.cs` - global usings for the new namespaces (in all three projects).
13. The existing objects the feature uses (rule 0.24, `.claude/skills/existing-database/SKILL.md`): found in the phase document, the legacy source or the scaffolded entities, used exactly as they are; a missing entity is re-scaffolded from the existing database (`Source/Backend/tools/scaffold-db.ps1`, `Doc/Backend/ScaffoldCommand.md`). **Never** a script, a new or changed table, column, procedure, index or seed row in `admin_portal` / `AcmeCloud_SDB`: a missing, wrong or slow object is reported to the owner.
14. **Tests in the same change** (rule 0.23): a test file for every new controller, action, service class, service method and validator, in the mirrored folder of the matching test project (section 17). Do not hand the change over without them.
15. Check: existing objects used as they are, names copied exactly and recorded in the service's `database.md`, no DDL for SSO/SDB (0.24), action values taken from `DefaultNumber` (0.25), EF Core only for simple CRUD and entities never returned (0.4, 0.5), no hand edit in a generated file (0.24), primary constructors on one line (0.2), signatures on one line (0.14), no method with more than 3 parameters (0.15), no `createdBy` / `updatedBy` arguments (0.9), no inline log or error text (0.12), no bare status numbers (0.13), no private method or private limit constant (0.17), files only under `Doc_BasePath` (0.18), conversions only through common converters (0.19), a validator for every DTO (0.20), `[Authorize]`, a portal declaration and server-side role checks (0.21), constants for action names and Swagger text (0.22), regions by verb only where used (0.7), XML comments on every member with no `<inheritdoc />` (0.8), shared columns in a base DTO / Result (0.26), explicit `StatusCode` + `StatusMessage` from the catalog on every outcome (0.27), queries optimised and lists paged on the server (0.28), no file-level `using` (0.10).
16. `dotnet build AcMECloud.slnx --no-incremental` (0 errors, 0 warnings), `dotnet test`, then call the endpoint through the gateway. If a convention changed, update this file; if a service layout changed, update `microservice-scaffold`. **Update the architecture notes in both places** (`.claude/architecture/README.md`, "Updating together"): the service's own notes (`.claude/architecture/{S}/backend.md` section 4, the endpoint table, or its companion `endpoints.md` once it has one; `{S}/database.md` section 2 for each existing table, procedure or query the feature uses) **and** the Platform index (`.claude/architecture/Platform/service-index.md` endpoint count; `Platform/schema-index.md`; ports in 1.2 and 1.4). A change to shared code (`AcMECloud.Core`, `Unified`, `Persistence`, the gateway) goes in the Platform note and in every service note that restates it.

---

## 4 to 15 and 18. Code templates (constants, DTOs, repository, service, controller, validators, DI, usings, ResultArgs, XML comments, same pattern for services)

**Moved to `references/templates.md` (same numbering, 4 to 15 and 18). Read the sections you need when you write a new feature from scratch; for a change in an existing feature, mirror the nearest existing feature instead.**

## 16. WHAT EACH LAYER MUST NOT DO

**Controller**
- Do not: try/catch, logging, `IDapperHandler`, `QueryText`, `StoredProcedure`, `Params`, business rules.
- Do not: split the action into `var result` + `return`; wrap the signature or an attribute over several lines; declare more than 3 action parameters (rules 0.3, 0.14, 0.15).
- Do not: hard-code an action name, Swagger text or route string (rule 0.22); read `UserContextData` to pass the user down (rule 0.9).
- Do not: leave the class without `[Authorize]` and a portal declaration (`[PortalAccess(...)]`) unless it is a documented anonymous endpoint (rule 0.21).
- Do not: dereference an action parameter without `ArgumentNullException.ThrowIfNull` (rule 0.16).
- Do not: declare a private method or a `#region Private Helper Methods` (rule 0.17).

**Validator**
- Do not: call the database or another service; hold a business rule that needs data (rule 0.20).
- Do not: write a message or a limit inline (rules 0.12, 0.20).

**Service**
- Do not: touch `IDapperHandler`, `QueryText`, `StoredProcedure` or `Params`.
- Do not: skip XML comments on a public method; mix entities into results.
- Do not: wrap the primary constructor or a signature, or take more than 3 parameters (rules 0.2, 0.14, 0.15).
- Do not: take `createdBy` / `updatedBy` arguments, or return a raw exception message to the client (rules 0.9, 0.12).
- Do not: dereference a reference argument before a null check or `ThrowIfNull`; use `var` for a built-in type (rule 0.16).
- Do not: declare a private method, a page-specific helper or a private paging / limit constant; clamp, truncate or whitelist page, page size, search or sort (rule 0.17).
- Do not: read, save or hand out a file from any root other than `Doc_BasePath` plus a relative path, or write a feature-specific file reader or writer (rule 0.18).
- Do not: write a feature-specific parse, format, time-zone or normalise routine; use a forgiving `To*` converter to judge user input (rule 0.19).
- Do not: trust a client-sent role, scope or flag; skip the server-side role check on a restricted mutation (rule 0.21).
- Do not: leave a status code to the verb default: set `StatusCode` explicitly (section 9).

**Repository**
- Do not: try/catch, `ResultArgs`, `AppLogger`, HTTP types.
- Do not: return anything but Result DTOs; return `dynamic` (rule 0.5); write SQL text, a procedure name or a parameter name inline (rule 0.4).
- Do not: build SQL by concatenating strings; use `SELECT *`; put SQL text anywhere but `QueryText.cs` (rule 0.4).
- Do not: take `CreatedBy` / `UpdatedBy` from the client, an Input DTO or a method argument; pass both kinds on one save (rule 0.9).
- Do not: write an inline log or error string, or read appsettings key by key (rules 0.11, 0.12).
- Do not: declare a private method (a private query-builder included) or a private paging / limit constant (rule 0.17).
- Do not: use `/// <inheritdoc />` anywhere, or leave a method without its own full comment (rule 0.8).
- Do not: put a table, column or procedure definition in a backend project, or write any script that creates or alters an object of `admin_portal` / `AcmeCloud_SDB` (rule 0.24).

---

## 17. TESTS

**Full rule in `references/testing.md`. Read it with 0.23 when writing tests.**

## 19. DECISIONS OF THIS SOLUTION (these win over any other habit)

| Topic | Decision |
|---|---|
| Data access | EF Core (database first: `AcMECloudSdbDbContext` / `AcMECloudSsoDbContext` and the entities scaffolded into `AcMECloud.Persistence/Entities`, regenerated from the existing databases by `tools/scaffold-db.ps1`, never hand-edited, no migrations) for simple CRUD on one entity, and Dapper (`IDapperHandler`) for the existing procedures and queries: existing procedure names in `StoredProcedure.cs`, their parameter names in `Params.cs`, existing query text only in `QueryText.cs`; an action value is taken from `DefaultNumber`; entities never leave the repository (rules 0.4, 0.5, 0.24, 0.25) |
| SQL object names | **the existing system's**, copied exactly into the C# constants and never renamed; our naming conventions apply only to our C# constants and to `AcmeCloud_AuditLog` (`{logname}_audit_log`, `_error_logs`, `_warning_logs`, `_debug_logs`) (rule 0.25) |
| Database | MySQL 8.x, three databases: `admin_portal` (Auth, Administration and Masters, ADR-018) and `AcmeCloud_SDB` (the other thirteen services), the **existing system's databases, used exactly as they are and never changed**, and `AcmeCloud_AuditLog` (AcMECloud's own: audit and log tables of all services, created and written by the logger, never scaffolded); no SQL script in the repository (rule 0.24, ADR-007). The migration runs phase by phase from the owner's documents in `Doc/Migration/` (`migration` skill) |
| Result envelope | `ResultArgs` in `AcMECloud.Unified`; one `{S}MessageCatalog.cs` per service (`{S}ErrorCodes`, `{S}Messages`, `{S}LogMessages`); `AcMECloud.Unified/MessageCatalog.cs` only for code used by all services (rule 0.12); the API writes every user-visible message and the frontend shows it unchanged in a toast titled with the page name (rule 0.27) |
| DTO shape | base DTO / Result classes hold shared columns once and derived classes inherit the narrowest base that has the columns they need (rule 0.26); every list query inherits `PagedQueryDTO` and answers `PagedResult<T>` |
| Query performance | lists use the paging of the existing procedure or query; an existing object that does not page or is slow is reported, never changed; paging in the repository only when the phase document allows it; typed parameters, no N+1, one call per screen load where the existing objects allow (rule 0.28) |
| Names | `{S}.Application`, `Contracts/`, `Services/`, `Repositories/`, `GlobalUsings.cs`, feature folders; **project name, folder and namespace are the same and carry no `Service`** (`AcMECloud.Masters.Application`, not `...MastersService.Application`) |
| Shared projects | `AcMECloud.Core`, `AcMECloud.Unified`, `AcMECloud.Persistence`; there is no group library yet (`src/Shared/Common/`, `microservice-scaffold` section 2); the legacy-integration code of the reference project (outside-system clients and sync, sign-in transfer, public portal settings) was not copied. **`AcMECloud.Common` is an ordinary microservice** (`src/Services/Common`, port 5219), not a shared project and not a group library |
| Ports | gateway 5200, frontend apps 5201 to 5204 (`sso-login`, `admin`, `head-office`, `branch-office`), services 5205 to 5220 (Auth 5205, Masters 5206, Finance 5207, Investments 5208, Budget 5209, Assets 5210, Payroll 5211, Reports 5212, Utilities 5213, Office 5214, Migration 5215, Tools 5216, Tickets 5217, Administration 5218, Common 5219, Mapping 5220); next free port 5221 |
| File header | none: a file starts with `namespace` (rule 0.1) |
| Validation | **FluentValidation in the API project is authoritative** (rule 0.20); the frontend mirrors it |
| Current user | `UserContextData` (`AcMECloud.Unified/Models`), filled once per request from the validated JWT claims in `AcMECloud.Core`, added with the first feature that needs the user (rule 0.9) |
| `inheritdoc` | **forbidden everywhere**: every member, including an implementation of an interface member, has its own full XML comment (rule 0.8) |
| Swagger text | `[SwaggerTag]` on each controller and `[SwaggerOperation]` on each action, constants in `{S}SwaggerOperationDocs.cs`; a test per service fails when one is missing (rule 0.22) |
| Private methods | forbidden in the API / Application / Infrastructure projects of a service; shared and gateway code is listed in section 20 (rule 0.17) |
| Files | `Doc_BasePath` is a physical folder **per service, provided for that service**; no default, never the gateway's `wwwroot`; the gateway serves no files (rule 0.18) |
| Conversions | general ones in `ConversionHelper.cs`, a distinct type or topic in its own file `ConversionHelper.{Topic}.cs`, only when needed (rule 0.19) |
| Tests | written in the same change, in mirrored folders (rule 0.23) |
| Roles | not decided yet: the roles of AcMECloud (head office, branch office, administrator, ...) are to be provided by the owner; authorization is not designed (rule 0.21) |
| Passwords | **the existing system's encryption** (ADR-011, phase Admin 01): `user_info.PASSWORD` in `admin_portal` holds the legacy SimpleEncrypt value (AES-256-CBC, PKCS7, key = the salt padded with `X` to 32 characters, a fixed 16-byte IV, written as Base64), reproduced byte-identically by `ILegacyPasswordCipher` / `LegacyPasswordCipher` (`AcMECloud.Unified/LegacyPassword`). The salt and the IV (section `LegacyPassword`: `Salt`, `InitVector` as Base64) come only from user secrets or environment variables; committed settings hold `<set-locally>` / `<set-from-environment>`. The Auth service compares the encrypted value in the existing queries (`.claude/architecture/Auth/database.md`): sign-in tries the double-encrypted value first and then the single-encrypted one, as the legacy does; a new password is stored single-encrypted. `HashEncryption.HashPassword` / `VerifyPassword` is not used for these users. No password, encrypted or not, is in any Result, log, URL or exception message |

---

## 20. KNOWN DEVIATIONS IN EXISTING CODE (do not copy these)

**Full rule in `references/known-deviations.md`. Read it before copying an existing feature, so a known defect is not copied.**
