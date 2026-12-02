# File templates of a new service (section 3)

Kept out of `SKILL.md` of the `microservice-scaffold` skill so that `SKILL.md` stays short. The text and the section numbers are unchanged, so every document that cites a section number still points to the right text. The `SKILL.md` stub of each section says when to read this file.

## 3. FILE TEMPLATES

Copy the real files of `AcMECloud.Finance.*` (skeleton) and swap the names; the templates below are the content that matters.

Style comes from `Source/Backend/.editorconfig`, which the build enforces (`Directory.Build.props` turns the analyzers on and `error` rules fail `dotnet build`). The skeleton builds with 0 errors and 0 warnings; keep it so (`TreatWarningsAsErrors` is on, and a project file carries no `<NoWarn>`: backend-api-standards rule 0.16). Rules that bite most often: block-scoped namespaces; block-bodied methods and constructors (expression-bodied only for properties and accessors); explicit types for built-ins (`string x`, not `var x`); `ArgumentNullException.ThrowIfNull(param)` on every parameter of a public method (CA1062, including controller actions taking a DTO); primary constructors when a constructor only assigns fields (IDE0290); `class Foo: IFoo` with no space before the colon; an XML doc `<param>` for **all** parameters or none (CS1573). Do not call `ILogger.LogX` directly (CA1848); use `[LoggerMessage]` partial methods.

### 3.1 API host

`Program.cs` (top-level statements, no file-level `using`; usings live in `GlobalUsings.cs`):
```csharp
var builder = AppEnvironment.CreateBuilder(args);

// Serilog: console + daily file (serilogs/), plus the audit database tables when AuditLogDB is reachable
builder.Host.AddSerilogConfiguration(builder.Environment.ContentRootPath, builder.Configuration.GetConnectionString(DBConnectionName.AuditLogDB), LogName.{S});

builder.Services.AddCommonServicesSetup();
builder.Services.AddFluentValidationSetup();
builder.Services.AddDIServicesSetup(builder.Configuration);
builder.Services.AddSwaggerGenSetup(SwaggerModuleDoc.{S}, typeof(Program).Assembly);
builder.Services.AddAuthenticationSetup(builder.Configuration);

var app = builder.Build();

var swaggerGenOptions = app.Services.GetRequiredService<IOptions<SwaggerGenOptions>>().Value;
app.UseCustomMiddlewareSetup();
app.UseCommonAppSetup(SwaggerModuleDoc.{S}, swaggerGenOptions);
app.MapControllers();
app.MapApiHomeSetup(SwaggerModuleDoc.{S}, swaggerGenOptions);

app.Run();
```
Add `public const string {S} = "{S}";` to **both** `SwaggerModuleDoc` and `LogName` in `AcMECloud.Unified/Constant.cs`.

`MapApiHomeSetup` (AcMECloud.Core, `CommonAppExtension`) maps the start page `GET /` (the shared `ApiStartPage` of `AcMECloud.Core`: the two cards for `/swagger` and `/scalar`) and the Scalar API reference at `/scalar`, one Scalar document per Swagger document of the service. Starting a service opens that page and the developer chooses: Visual Studio opens `/swagger` by itself when a profile has no `launchUrl` key and the project references Swashbuckle (its web project system detects `EmitsSwagger`), so every profile carries the key with an empty value, `"launchUrl": ""` (never `swagger`, and never leave the key out).

**Logging (Serilog)** is set up by `AddSerilogConfiguration` in `AcMECloud.Core` (`Extension/SerilogExtension.cs`), the same way for the gateway (no audit database) and every service: console, a daily rolling file `serilogs/{LogName}_.log` (30 files kept; the folder is git-ignored) and, only when the `AuditLogDB` MySQL database (`AcmeCloud_AuditLog`, written by `MySqlLogSink` of `AcMECloud.Core` over MySqlConnector) is reachable at startup (3 s probe, otherwise a console warning and file-only logging), four tables created by the sink on its first batch (`CREATE TABLE IF NOT EXISTS`, lower-case log name): `{logname}_audit_log` (events that carry a `ChangeData` property, written with `BaseController.AuditSeriLog(userId, controller, action, changeData)`; columns `user_id`, `controller_name`, `action_name`, `change_data`), `{logname}_error_logs`, `{logname}_warning_logs` and `{logname}_debug_logs`. `LoggingContextMiddleware` (registered after authentication in `UseCommonAppSetup`) adds `UserId` (the `UserId` claim) and `ActionName` (the request path) to every event. The database user needs the right to create tables in `AcmeCloud_AuditLog`; that database is never scaffolded. Use `[LoggerMessage]` partial methods or `Log.*` with the `{S}LogMessages` templates; never string-interpolate into a log message. Controllers carry `[ApiExplorerSettings(GroupName = SwaggerModuleDoc.{S})]` and derive from `BaseController` (route `api/v1/[controller]/[action]`).

`ServiceExtension.cs` (namespace `AcMECloud.{S}.API`; every later feature registers its pair under the matching comment group):
```csharp
public static IServiceCollection AddDIServicesSetup(this IServiceCollection services, IConfiguration configuration)
{
    ArgumentNullException.ThrowIfNull(services);
    ArgumentNullException.ThrowIfNull(configuration);

    // EF Core on MySQL: the database-first context of AcmeCloud_SDB (AcMECloudSsoDbContext / admin_portal in the Auth, Administration and Masters services, ADR-018) on ConnectionStrings:ConnString
    services.AddDbContext<AcMECloudSdbDbContext>(options =>
        options.UseMySQL(configuration.GetConnectionString(DBConnectionName.ConnString) ?? throw new InvalidOperationException(ExceptionMessages.ConnectionStringMissing.Replace("{0}", DBConnectionName.ConnString, StringComparison.Ordinal))));

    // MySQL through Dapper: QueryText.cs, StoredProcedure.cs and Params.cs of the Infrastructure project
    services.AddScoped<IDapperHandler, DapperHandler>();

    // Infrastructure
    services.AddScoped<I{S}Repository, {S}Repository>();

    // Application
    services.AddScoped<I{S}Service, {S}Service>();

    // FluentValidation - validators run before controller actions
    services.AddValidatorsFromAssembly(typeof(ServiceExtension).Assembly);

    return services;
}
```

`GlobalUsings.cs`: only namespaces that are used and that already contain a type (a `global using` of an empty namespace fails with CS0246, an unused one with IDE0005). Format per `.editorconfig`: `System*` first, a blank line between root namespaces, `global using static` last. API skeleton: `FluentValidation`, `AcMECloud.{S}.API`, `AcMECloud.{S}.API.Constants`, `Microsoft.AspNetCore.Mvc`, `Microsoft.EntityFrameworkCore`, `Microsoft.Extensions.Options`, `AcMECloud.{S}.Application.Contracts.{S}`, `AcMECloud.{S}.Application.Services.{S}`, `AcMECloud.{S}.Infrastructure.Interfaces.{S}`, `...Infrastructure.Models.Input.{S}`, `...Infrastructure.Repositories.{S}`, `AcMECloud.Core`, `AcMECloud.Persistence.Entities.Data`, `AcMECloud.Unified`, `Swashbuckle.AspNetCore.Annotations`, `Swashbuckle.AspNetCore.SwaggerGen`, `static AcMECloud.Unified.Constant`. Application: `AcMECloud.{S}.Application.Contracts.{S}`; Infrastructure: `AcMECloud.{S}.Infrastructure.Interfaces.{S}`. A new feature adds its own namespaces (for example `Models.Input.{Feature}`) together with its first file.

`Properties/launchSettings.json`: an `iisSettings` block (`iisExpress.applicationUrl` `http://localhost:{Port}`, `sslPort` 0, anonymous authentication) and three profiles: `http` (`http://localhost:{Port}`), `https` (`https://localhost:{Port}`) and `IIS Express` (`commandName` `IISExpress`); `"launchUrl": ""` in every profile (the key present with an empty value; never `swagger`, and never omitted: when the key is missing, Visual Studio sees the Swashbuckle reference and opens `/swagger` by itself, skipping the choice): the browser opens the start page at `/`, where the developer picks Swagger UI or Scalar; `ASPNETCORE_ENVIRONMENT` `Development`. The gateway has the same file on port 5200 and opens its own start page.

`Properties/PublishProfiles/FolderProfile.pubxml`: Release, `DeleteExistingFiles` true, `PublishUrl` `C:\wwwroot\AcMECloud.{S}.API`, `net10.0`, a `ProjectGuid` that is unique per project (never copied from another project). The file is committed (see section 1). Never point `PublishUrl` at a folder that holds anything else.

Settings. `appsettings.json` holds only what is the same everywhere and is never published:
```json
{ "Environment": "Development", "Logging": { "LogLevel": { "Default": "Information", "Microsoft.AspNetCore": "Warning" } }, "AllowedHosts": "*" }
```
Each `appsettings.{Development,Pilot,Staging,Live}.json` carries the same two sections:
```json
{
  "ConnectionStrings": {
    "ConnString": "Server=<set-locally>;Port=3306;Database=AcmeCloud_SDB;User=<set-locally>;Password=<set-locally>;SslMode=Required;CharSet=utf8mb4;",
    "AuditLogDB": "Server=<set-locally>;Port=3306;Database=AcmeCloud_AuditLog;User=<set-locally>;Password=<set-locally>;SslMode=Required;CharSet=utf8mb4;"
  },
  "JWTSetting": { "Issuer": "AcMECloud", "Audience": "AcMECloud.Clients", "SecurityKey": "<Development: the shared development key; Pilot, Staging, Live: <set-from-environment>>" }
}
```
- **The JWT section is the same in every service**: whichever component will issue tokens and all the services that validate them use the same key, issuer and audience. Never invent a new key for one service: copy the `JWTSetting` section of an existing service of the same environment.
- `SecurityKey` needs at least 32 characters; the host throws at startup when it is missing. The four environment files are filled so that Development starts and the others fail fast: the same placeholder connection strings (no password; use `dotnet user-secrets` locally), the shared issuer and audience, and the **shared development signing key in `appsettings.Development.json` only** (a committed default that protects nothing). Pilot, Staging and Live hold `<set-from-environment>` (shorter than 32 characters, so the host refuses to start) until `JWTSetting__SecurityKey`, `ConnectionStrings__ConnString` and `ConnectionStrings__AuditLogDB` are supplied from the environment or a secret store. Both connection strings are always present, in MySQL format (`ConnString` names `admin_portal` in the Auth service and `AcmeCloud_SDB` in every other service; `AuditLogDB` names `AcmeCloud_AuditLog`); their names are the constants `DBConnectionName.ConnString` and `DBConnectionName.AuditLogDB`.
- A service has **no CORS** and no `Cors` section (ADR-014): browsers reach it only through the gateway, so its `Program.cs` calls neither `AddCorsSetup` nor `UseCors`. The gateway holds the one CORS policy; to restrict origins, set `Cors:AllowOrigin` (comma-separated, for example `"Cors": { "AllowOrigin": "https://app.example.org" }`) in the gateway's environment files (`.claude/architecture/Platform/backend.md` section 2.6).
- Do not copy credentials into skills, docs or code, and warn that appsettings files are tracked in git. (The SMTP mailbox name in `SMTPMailConfig:MUserName` is still committed; the password is not.)

### 3.2 Application and Infrastructure

The skeleton holds the `{S}` feature files listed in section 1 (empty classes, no constructor parameters) and the message catalog in `Constants/`. A further feature `{F}` adds, in this order: the constants it needs (`StoredProcedure.cs`, `Params.cs`, `QueryText.cs`), DTO + Result (Infrastructure `Models`), repository interface + implementation (Infrastructure), service contract + implementation (Application), validator + controller (API), DI registrations (`ServiceExtension`), then tests. What each of those files must contain (layer duties, one-line signatures, `ResultArgs` handling, validators, audit columns, XML comments, templates) is the `backend-api-standards` skill (`.claude/skills/backend-api-standards/SKILL.md`). Skeleton classes have **no constructor parameters on purpose**: an injected parameter nothing reads raises a warning; add the primary constructor together with the first method that uses it (`BudgetService(IBudgetRepository repository): IBudgetService`).

Services return `ResultArgs` / `ResultArgs<T>`; controllers return `ApiResultArgs(result, APIHttpType.HttpPost)` from `BaseController`. Invalid requests are rejected by FluentValidation before the action runs and answer HTTP 400 with the field-level `errors` list. Data access goes through `IDapperHandler` with the constants of `StoredProcedure.cs`, `Params.cs` and `QueryText.cs`.

### 3.3 Authentication

The `Auth` service issues the tokens (`JwtTokenGenerator` in `AcMECloud.Core`, registered as `IAccessTokenGenerator` by Auth only, writing the `SessionField` claims with the shared issuer, audience and key; phase Admin 01); a new service never registers it, and every other service only validates them, and `UserContextData` is rebuilt from the claims in every service (`UserContextData.FromClaims`).

---

