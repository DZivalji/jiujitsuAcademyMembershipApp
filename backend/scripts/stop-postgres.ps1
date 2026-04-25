$ErrorActionPreference = "Stop"

$containerName = "jiujitsu-academy-postgres"

$existingContainerId = docker ps -aq --filter "name=^${containerName}$"

if (-not $existingContainerId) {
    Write-Host "PostgreSQL container does not exist: $containerName"
    exit 0
}

Write-Host "Stopping PostgreSQL container: $containerName"
docker stop $containerName | Out-Null
Write-Host "PostgreSQL container stopped."
