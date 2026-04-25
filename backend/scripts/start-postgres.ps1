$ErrorActionPreference = "Stop"

$containerName = "jiujitsu-academy-postgres"
$volumeName = "jiujitsu-academy-postgres-data"
$imageName = "postgres:16"

$existingContainerId = docker ps -aq --filter "name=^${containerName}$"

if ($existingContainerId) {
    Write-Host "Starting existing PostgreSQL container: $containerName"
    docker start $containerName | Out-Null
    Write-Host "PostgreSQL is available on localhost:5432"
    exit 0
}

Write-Host "Creating PostgreSQL volume: $volumeName"
docker volume create $volumeName | Out-Null

Write-Host "Creating PostgreSQL container: $containerName"
docker run -d `
    --name $containerName `
    -e POSTGRES_DB=jiujitsu_academy `
    -e POSTGRES_USER=postgres `
    -e POSTGRES_PASSWORD=postgres `
    -p 5432:5432 `
    -v "${volumeName}:/var/lib/postgresql/data" `
    $imageName | Out-Null

Write-Host "PostgreSQL is available on localhost:5432"
