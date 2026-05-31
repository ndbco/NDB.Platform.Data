# NDB Scaffolding Tools

Copy file-file ini ke project konsumer: `Data/CodeTemplates/CodeGen/`

## Usage

```powershell
$env:NDB_DB_CONNECTION = "Server=.;Database=MyDb;Trusted_Connection=True;"
$env:NDB_DB_PROVIDER = "SqlServer"   # atau PostgreSql
$env:NDB_DB_NAMESPACE = "MyApp.Data"

.\Scaffolding.ps1
```

## Provider yang Didukung

| Provider | Package |
|---|---|
| SqlServer | Microsoft.EntityFrameworkCore.SqlServer |
| PostgreSql | Npgsql.EntityFrameworkCore.PostgreSQL |

## File Deskripsi

| File | Fungsi |
|---|---|
| `Scaffolding.ps1` | Main script: dotnet ef scaffold + post-process |
| `post-process-SqlServer.ps1` | Fix SQL Server scaffold quirks |
| `post-process-PostgreSql.ps1` | Fix PostgreSQL scaffold quirks |
