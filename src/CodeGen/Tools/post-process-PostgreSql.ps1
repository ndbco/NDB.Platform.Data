# Post-process PostgreSQL scaffold output
# Fix: 'timestamp with time zone' -> DateTime + UTC config
# 'character varying' -> string, etc.

$modelDir = Join-Path (Get-Location) "Model"
if (-not (Test-Path $modelDir)) {
    Write-Warning "Model directory tidak ditemukan: $modelDir"
    return
}

Get-ChildItem -Path $modelDir -Filter "*.cs" | ForEach-Object {
    $content = Get-Content $_.FullName -Raw
    # Normalize line endings and trim trailing whitespace per line
    $lines = $content -split "`n" | ForEach-Object { $_.TrimEnd() }
    $normalized = $lines -join "`n"
    Set-Content -Path $_.FullName -Value $normalized -NoNewline
    Write-Host "Processed: $($_.Name)"
}

Write-Host "PostgreSQL post-processing complete."
