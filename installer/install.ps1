$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
function Run-Docker { & docker @args; if ($LASTEXITCODE -ne 0) { throw 'Docker command failed.' } }
function New-Secret { $b = New-Object byte[] 32; $r = [Security.Cryptography.RandomNumberGenerator]::Create(); try { $r.GetBytes($b) } finally { $r.Dispose() }; return ([BitConverter]::ToString($b)).Replace('-','').ToLowerInvariant() }
Run-Docker info --format '{{.ServerVersion}}'
Run-Docker compose version
if (-not (Test-Path .env)) {
  @("DB_PASSWORD=$(New-Secret)","PAPERLESS_SECRET=$(New-Secret)","N8N_KEY=$(New-Secret)",'WEBHOOK_URL=http://localhost:15678/') | Set-Content .env -Encoding ASCII
}
New-Item -ItemType Directory -Force consume,export | Out-Null
Run-Docker compose -p documentpilot-lab config --quiet
Run-Docker compose -p documentpilot-lab up -d
Run-Docker compose -p documentpilot-lab ps
Write-Host 'Paperless: http://localhost:18000'
Write-Host 'n8n: http://localhost:15678'
Write-Host 'Wait for startup, then create local accounts. See README.md.'
