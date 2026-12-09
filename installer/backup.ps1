$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
# Paperless logical export only; not a full system backup.
$target = 'backup-' + (Get-Date -Format 'yyyyMMdd-HHmmss')
New-Item -ItemType Directory -Path (Join-Path 'export' $target) | Out-Null
& docker compose -p documentpilot-lab exec -T paperless document_exporter "/usr/src/paperless/export/$target"
if ($LASTEXITCODE -ne 0) { throw 'Export failed' }
Write-Host "Paperless export: export/$target"
