<#
.SYNOPSIS
  Re-scaffolds the EF Core entities and contexts from the two MySQL databases (database-first).

.DESCRIPTION
  The tables live in two databases: the main database AcmeCloud_SDB (AcMECloudSdbDbContext, entities in Entities/Models/Sdb, used by
  the thirteen services other than Auth, Administration and Masters) and the user and sign-in database admin_portal (AcMECloudSsoDbContext, entities in
  Entities/Models/Sso, used by Auth, Administration and Masters, ADR-018). Both are the existing system's databases: the script only reads their structure, it never
  changes them. The audit database AcmeCloud_AuditLog is never scaffolded: it has no context and is written by the Serilog sink only.
  Which tables are scaffolded comes from the table list of the database, tools/scaffold-tables/sdb.txt or sso.txt (one table name per line,
  # starts a comment). Add a table there when a migration phase starts to use it: every run regenerates the context from the whole list,
  because --force rewrites the context file and a table left out of a run would lose its DbSet. An empty list scaffolds every table.
  Uses the dotnet-ef version pinned in .config/dotnet-tools.json (run "dotnet tool restore" once) and the MySql.EntityFrameworkCore provider.
  Always passes --no-onconfiguring so a generated context never contains the OnConfiguring override with a hard-coded
  connection string (that override would replace ConnectionStrings:ConnString from appsettings in every environment).
  The connection string is taken from -Connection, otherwise from the Development appsettings of the Common API (sdb) or the
  Auth API (sso); fill in the <set-locally> values there (never commit them) or pass -Connection.
  Hand-written model settings go in AcMECloudSdbDbContext.Config.cs / AcMECloudSsoDbContext.Config.cs, which this script never touches.

.EXAMPLE
  ./tools/scaffold-db.ps1
  ./tools/scaffold-db.ps1 -Database sdb
  ./tools/scaffold-db.ps1 -Database sso -Connection "Server=...;Port=3306;Database=admin_portal;User=...;Password=..."
#>
param(
    [ValidateSet('all', 'sdb', 'sso')]
    [string]$Database = 'all',
    [string]$Connection
)

$ErrorActionPreference = 'Stop'
$backend = Split-Path $PSScriptRoot -Parent
$persistence = Join-Path $backend 'src/Shared/AcMECloud.Persistence'
$provider = 'MySql.EntityFrameworkCore'

$targets = @{
    sdb = @{ Settings = 'src/Services/Common/AcMECloud.Common.API/appsettings.Development.json'; Context = 'AcMECloudSdbDbContext'
             OutputDir = 'Entities/Models/Sdb'; Namespace = 'AcMECloud.Persistence.Entities.Models.Sdb'; DatabaseName = 'AcmeCloud_SDB' }
    sso = @{ Settings = 'src/Services/Auth/AcMECloud.Auth.API/appsettings.Development.json'; Context = 'AcMECloudSsoDbContext'
             OutputDir = 'Entities/Models/Sso'; Namespace = 'AcMECloud.Persistence.Entities.Models.Sso'; DatabaseName = 'admin_portal' }
}
$selected = if ($Database -eq 'all') { 'sso', 'sdb' } else { @($Database) }
if ($Connection -and $selected.Count -gt 1) { throw 'Pass -Database sdb or -Database sso with -Connection.' }

Push-Location $backend
try {
    dotnet tool restore
    if ($LASTEXITCODE -ne 0) { throw "dotnet tool restore failed ($LASTEXITCODE)" }

    foreach ($name in $selected) {
        $t = $targets[$name]
        $conn = $Connection
        # The settings may hold // comment lines (an old connection kept for reference); Windows PowerShell's ConvertFrom-Json refuses them.
        if (-not $conn) { $conn = ((Get-Content (Join-Path $backend $t.Settings) | Where-Object { $_ -notmatch '^\s*//' }) -join "`n" | ConvertFrom-Json).ConnectionStrings.ConnString }
        if ($conn -match '<set-locally>') { throw "The ConnString of $($t.Settings) still holds <set-locally>: fill it in locally (never commit it) or pass -Connection." }
        if ($conn -match 'AcmeCloud_AuditLog') { throw 'AcmeCloud_AuditLog is never scaffolded: it has no EF Core context.' }
        if ($conn -notmatch "Database=$($t.DatabaseName)(;|$)") { throw "The connection for $name must point to Database=$($t.DatabaseName)." }

        # The table list of this database: one name per line, blank lines and # comments ignored. Empty list = every table.
        $listFile = Join-Path $PSScriptRoot "scaffold-tables/$name.txt"
        $tables = @()
        if (Test-Path $listFile) {
            $tables = @(Get-Content $listFile | ForEach-Object { ($_ -replace '#.*$', '').Trim() } | Where-Object { $_ })
        }
        $tableArgs = $tables | ForEach-Object { '--table'; $_ }
        if ($tables.Count -eq 0) { Write-Warning "tools/scaffold-tables/$name.txt lists no table: scaffolding EVERY table of $($t.DatabaseName)." }
        else { Write-Host "Scaffolding $($tables.Count) table(s) of $($t.DatabaseName) from tools/scaffold-tables/$name.txt" }

        dotnet tool run dotnet-ef dbcontext scaffold $conn $provider `
            --project $persistence `
            --context $t.Context `
            --context-dir Entities/Data `
            --output-dir $t.OutputDir `
            --namespace $t.Namespace `
            --context-namespace AcMECloud.Persistence.Entities.Data `
            @tableArgs `
            --no-onconfiguring `
            --force
        if ($LASTEXITCODE -ne 0) { throw "dotnet ef scaffold of $name failed ($LASTEXITCODE)" }

        # .editorconfig marks these files as generated code, which switches the nullable context off; the scaffold writes string? and
        # similar, so each generated file gets an explicit #nullable enable (the compiler's CS8669 asks for it).
        $generated = @(Get-ChildItem (Join-Path $persistence $t.OutputDir) -Filter *.cs -File) + (Get-Item (Join-Path $persistence "Entities/Data/$($t.Context).cs"))
        foreach ($file in $generated) {
            $text = [IO.File]::ReadAllText($file.FullName)
            if (-not $text.StartsWith('#nullable enable')) { [IO.File]::WriteAllText($file.FullName, "#nullable enable`r`n" + $text, [Text.UTF8Encoding]::new($true)) }
        }

        $context = Join-Path $persistence "Entities/Data/$($t.Context).cs"
        if (Select-String -Path $context -Pattern 'OnConfiguring' -Quiet) {
            throw "OnConfiguring found in $context - remove it (the connection comes from appsettings)."
        }
    }
}
finally { Pop-Location }
Write-Host 'Scaffold done. Review with: git diff --stat src/Shared/AcMECloud.Persistence, then build with 0 warnings.'
