Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

Push-Location "$PSScriptRoot\.."
try {
    docker compose up -d
    docker compose ps
    Write-Host ""
    Write-Host "Keycloak: http://localhost:8081"
    Write-Host "Admin login: admin / admin"
}
finally {
    Pop-Location
}
