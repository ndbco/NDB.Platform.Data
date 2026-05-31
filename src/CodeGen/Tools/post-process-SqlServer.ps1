# Post-process SQL Server scaffold output
# Fix: remove .HasAnnotation("Relational:IsLegacySqlServerDatetime", ...) lines
# Add additional SQL Server quirks here

$modelDir = Join-Path (Get-Location) "Model"
if (-not (Test-Path $modelDir)) {
    Write-Warning "Model directory tidak ditemukan: $modelDir"
    return
}

Get-ChildItem -Path $modelDir -Filter "*.cs" | ForEach-Object {
    $content = Get-Content $_.FullName -Raw
    # Remove legacy annotation lines
    $content = $content -replace '(?m)^\s*entity\.Property.*HasAnnotation.*SqlServer.*\r?\n', ''
    # Normalize line endings
    $content = $content -replace '\r\n', "`n"
    Set-Content -Path $_.FullName -Value $content -NoNewline
    Write-Host "Processed: $($_.Name)"
}

Write-Host "SQL Server post-processing complete."
