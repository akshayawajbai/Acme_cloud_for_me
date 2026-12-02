# Scaffolding entities from the existing databases

`admin_portal` and `AcmeCloud_SDB` are the **existing system's databases**, used exactly as they are (`Source/Database/README.md`, ADR-007). Their existing tables are scaffolded into `Source/Backend/src/Shared/AcMECloud.Persistence`, database first; `AcmeCloud_AuditLog`, AcMECloud's own, never is:

| Database | Context (`Entities/Data/`) | Entities | Namespace | Used by |
|---|---|---|---|---|
| `AcmeCloud_SDB` | `AcMECloudSdbDbContext.cs` (+ `AcMECloudSdbDbContext.Config.cs`) | `Entities/Models/Sdb` | `AcMECloud.Persistence.Entities.Models.Sdb` | Finance, Investments, Budget, Assets, Payroll, Reports, Utilities, Office, Migration, Tools, Tickets, Common, Mapping |
| `admin_portal` | `AcMECloudSsoDbContext.cs` (+ `AcMECloudSsoDbContext.Config.cs`) | `Entities/Models/Sso` | `AcMECloud.Persistence.Entities.Models.Sso` | Auth, Administration, Masters (ADR-018) |
| `AcmeCloud_AuditLog` | **none: never scaffolded** | none | - | the Serilog `MySqlLogSink` of every service |

The contexts are in the namespace `AcMECloud.Persistence.Entities.Data`. The tables are the existing system's: nothing in this repository creates, alters or migrates them, EF Core included. Scaffold when a feature needs an entity that is not there yet (`.claude/skills/existing-database/SKILL.md`).

## The table lists: `tools/scaffold-tables/{sdb,sso}.txt`

The existing databases may hold many tables, and a migration phase needs only some of them. So each database has a **table list** in `Source/Backend/tools/`:

| File | Database | Context |
|---|---|---|
| `tools/scaffold-tables/sdb.txt` | `AcmeCloud_SDB` | `AcMECloudSdbDbContext` |
| `tools/scaffold-tables/sso.txt` | `admin_portal` | `AcMECloudSsoDbContext` |

One existing table name per line, exactly as it is in MySQL; `#` starts a comment. When a phase starts to use a table, add it to the list (and record it in `.claude/architecture/{S}/database.md`), then re-run the script. **Every run regenerates the context from the whole list**: `--force` rewrites the context file, so a table missing from a run would lose its DbSet. Never remove a table that code still uses. An **empty list scaffolds every table** of the database (the script warns), which can add a very large number of entity files.

## The usual way: `tools/scaffold-db.ps1`

Run from `Source/Backend`:

```powershell
dotnet tool restore                                   # once per clone: installs the local dotnet-ef 10 of .config/dotnet-tools.json

# AcmeCloud_SDB -> AcMECloudSdbDbContext, Entities/Models/Sdb (tables of tools/scaffold-tables/sdb.txt)
./tools/scaffold-db.ps1 -Database sdb -Connection "Server=<server>;Port=3306;Database=AcmeCloud_SDB;User=<user>;Password=<password>;SslMode=Preferred;CharSet=utf8mb4;"

# admin_portal -> AcMECloudSsoDbContext, Entities/Models/Sso (tables of tools/scaffold-tables/sso.txt)
./tools/scaffold-db.ps1 -Database sso -Connection "Server=<server>;Port=3306;Database=admin_portal;User=<user>;Password=<password>;SslMode=Preferred;CharSet=utf8mb4;"

# both at once, when the two Development appsettings hold local (uncommitted) connection strings
./tools/scaffold-db.ps1
```

Without `-Connection` the script reads `ConnectionStrings:ConnString` from `src/Services/Common/AcMECloud.Common.API/appsettings.Development.json` (`sdb`; an `AcmeCloud_SDB` service: the script read the Masters file until ADR-018 moved Masters to `admin_portal`) or `src/Services/Auth/AcMECloud.Auth.API/appsettings.Development.json` (`sso`); the Auth Development file holds the local `admin_portal` connection (ADR-013), so `-Database sso` works there without `-Connection`. Otherwise pass `-Connection` (one database at a time; `-Database all` with `-Connection` is refused), or fill the value in locally and never commit it. Never paste a real password into a file, a committed command or this document; type it in your own terminal only.

The script runs `dotnet tool restore` itself and then the local tool (`dotnet tool run dotnet-ef`, version 10.0.13 pinned in `.config/dotnet-tools.json`, matching the EF Core 10 packages). It refuses a connection that names `AcmeCloud_AuditLog` or a database other than the target's (`Database=AcmeCloud_SDB` / `Database=admin_portal`), always passes `--no-onconfiguring` and `--force`, adds `#nullable enable` to every generated file (`.editorconfig` marks them as generated code, which turns the nullable context off), and stops if a generated context still contains `OnConfiguring`.

## The scaffold command itself

What the script runs, for reference or a one-off run by hand (from `Source/Backend`, after `dotnet tool restore`). Each `--table` line is one entry of the table list; leave all of them out to scaffold every table. Run the script afterwards anyway: it adds the `#nullable enable` line the build needs.

`AcmeCloud_SDB`:

```powershell
dotnet tool run dotnet-ef dbcontext scaffold "Server=<server>;Port=3306;Database=AcmeCloud_SDB;User=<user>;Password=<password>;SslMode=Preferred;CharSet=utf8mb4;" MySql.EntityFrameworkCore `
    --project src/Shared/AcMECloud.Persistence `
    --context AcMECloudSdbDbContext `
    --context-dir Entities/Data `
    --output-dir Entities/Models/Sdb `
    --namespace AcMECloud.Persistence.Entities.Models.Sdb `
    --context-namespace AcMECloud.Persistence.Entities.Data `
    --table <table_1> --table <table_2> `
    --no-onconfiguring `
    --force
```

`admin_portal`:

```powershell
dotnet tool run dotnet-ef dbcontext scaffold "Server=<server>;Port=3306;Database=admin_portal;User=<user>;Password=<password>;SslMode=Preferred;CharSet=utf8mb4;" MySql.EntityFrameworkCore `
    --project src/Shared/AcMECloud.Persistence `
    --context AcMECloudSsoDbContext `
    --context-dir Entities/Data `
    --output-dir Entities/Models/Sso `
    --namespace AcMECloud.Persistence.Entities.Models.Sso `
    --context-namespace AcMECloud.Persistence.Entities.Data `
    --table <table_1> --table <table_2> `
    --no-onconfiguring `
    --force
```

- The provider is `MySql.EntityFrameworkCore` (the EF Core provider of the `AcMECloud.Persistence` project). In MySQL a schema is the database named in the connection string, so no `--schema` is needed.
- The existing table and column names become PascalCase classes and properties (a snake_case `currency_rate` -> `CurrencyRate`, DbSet `CurrencyRates`; `created_at` -> `CreatedAt`); the table and column names in the database are untouched. Do not pass `--use-database-names`.

## What never to do

- **Never scaffold without `--no-onconfiguring`.** Without it the generated context gets an `OnConfiguring` with a hard-coded connection string (and its password) that overrides `ConnectionStrings:ConnString` in every environment. The connection comes only from the `AddDbContext<...>(options => options.UseMySQL(...))` registration in each service's `ServiceExtension.cs`.
- **Never scaffold `AcmeCloud_AuditLog`.** Its tables are created and written by the Serilog MySQL sink and Dapper; they have no context and no entity.
- **Never hand-edit a generated file**: everything under `Entities/Models/` (`Sdb` and `Sso`), `AcMECloudSdbDbContext.cs` and `AcMECloudSsoDbContext.cs`. `--force` overwrites them on the next scaffold. `.editorconfig` treats them as generated code.
- **Never create or change anything in `admin_portal` / `AcmeCloud_SDB`**: no `dotnet ef migrations`, no `database update`, no `EnsureCreated` / `Migrate`, no script. If a table, column or key the feature needs is missing or wrong, report it to the owner; the scaffold only reflects what the existing database has.
- Never point the scaffold at a production server: use the development copy of the existing database the owner named.
- Never return, log or bind an entity from a request: repositories map entities to Result DTOs (backend-api-standards 0.5).

## Hand-written model settings (`.Config.cs`)

`AcMECloudSdbDbContext.Config.cs` and `AcMECloudSsoDbContext.Config.cs` are partial classes the scaffold never touches. The generated `OnModelCreating` calls `OnModelCreatingPartial` last, so settings there survive every re-scaffold (query filters, value conversions, anything the database cannot express):

```csharp
partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
{
    ArgumentNullException.ThrowIfNull(modelBuilder);

    modelBuilder.Entity<CurrencyRate>().HasQueryFilter(row => !row.IsDeleted);
}
```

## After a scaffold

1. Review `git diff --stat src/Shared/AcMECloud.Persistence`; property reordering is normal, an unexpected new or removed entity means the development copy differs from the one scaffolded before (ask the owner which is current).
2. Build: `dotnet build AcMECloud.slnx --no-incremental` (0 warnings).
3. Keep the regenerated files together with the code that needs them and the notes (`.claude/architecture/{S}/database.md`, `Platform/schema-index.md`).
