# NDB Platform — Scaffolding.ps1
# Template: copy ke project konsumer di Data/CodeTemplates/CodeGen/Scaffolding.ps1
# Supports: SqlServer | PostgreSql
#
# Usage:
#   $env:NDB_DB_CONNECTION = "Server=.;Database=MyDb;Trusted_Connection=True;"
#   $env:NDB_DB_PROVIDER = "SqlServer"   # atau PostgreSql
#   .\Scaffolding.ps1

param(
    [string]$ConnectionString = $env:NDB_DB_CONNECTION,
    [string]$Provider         = $env:NDB_DB_PROVIDER,    # SqlServer | PostgreSql
    [string]$Namespace        = $env:NDB_DB_NAMESPACE,   # e.g. MyApp.Data
    [string]$Schema           = $env:NDB_DB_SCHEMA       # e.g. dbo (optional)
)

if ([string]::IsNullOrEmpty($ConnectionString)) {
    throw "NDB_DB_CONNECTION environment variable tidak di-set. Set dulu sebelum jalankan script ini."
}
if ([string]::IsNullOrEmpty($Provider)) {
    throw "NDB_DB_PROVIDER tidak di-set. Pilih: SqlServer atau PostgreSql."
}
if ([string]::IsNullOrEmpty($Namespace)) {
    $Namespace = "MyApp.Data"
    Write-Warning "NDB_DB_NAMESPACE tidak di-set, pakai default: $Namespace"
}

$ProviderPackage = switch ($Provider) {
    "SqlServer"  { "Microsoft.EntityFrameworkCore.SqlServer" }
    "PostgreSql" { "Npgsql.EntityFrameworkCore.PostgreSQL" }
    default      { throw "Provider tidak didukung: $Provider. Pilih: SqlServer atau PostgreSql." }
}

Write-Host "Starting scaffold: Provider=$Provider, Namespace=$Namespace"

$ScaffoldArgs = @(
    "ef", "dbcontext", "scaffold",
    $ConnectionString,
    $ProviderPackage,
    "--output-dir", "Model",
    "--context", "ApplicationDbContext",
    "--context-dir", ".",
    "--namespace", "$Namespace.Model",
    "--context-namespace", $Namespace,
    "--no-pluralize",
    "--force",
    "--no-onconfiguring"
)

if (-not [string]::IsNullOrEmpty($Schema)) {
    $ScaffoldArgs += "--schema", $Schema
}

& dotnet @ScaffoldArgs

if ($LASTEXITCODE -ne 0) {
    throw "EF scaffold gagal dengan exit code $LASTEXITCODE"
}

# Post-process per provider
$PostProcessScript = Join-Path $PSScriptRoot "post-process-$Provider.ps1"
if (Test-Path $PostProcessScript) {
    Write-Host "Running post-processor: $PostProcessScript"
    & $PostProcessScript
}

Write-Host "Scaffold selesai. Model di: $(Join-Path (Get-Location) 'Model')"
Write-Host "Selanjutnya: jalankan NDB CodeGen CRUD generator untuk generate handlers/controllers."
