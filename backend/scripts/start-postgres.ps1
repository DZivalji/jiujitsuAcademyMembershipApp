$ErrorActionPreference = "Stop"

$containerName = "jiujitsu-academy-postgres"
$volumeName = "jiujitsu-academy-postgres-data"
$imageName = "postgres:16"

function Invoke-DockerCommand {
    param(
        [string[]]$Arguments,
        [string]$FailureMessage
    )

    $output = & docker @Arguments

    if ($LASTEXITCODE -ne 0) {
        throw $FailureMessage
    }

    return $output
}

$existingContainerId = Invoke-DockerCommand `
    -Arguments @("ps", "-aq", "--filter", "name=^${containerName}$") `
    -FailureMessage "Docker is not available. Start Docker Desktop and retry."

if ($existingContainerId) {
    Write-Host "Starting existing PostgreSQL container: $containerName"
    Invoke-DockerCommand `
        -Arguments @("start", $containerName) `
        -FailureMessage "Failed to start the PostgreSQL container. Make sure Docker Desktop is running." | Out-Null
    Write-Host "PostgreSQL is available on localhost:5432"
    exit 0
}

Write-Host "Creating PostgreSQL volume: $volumeName"
Invoke-DockerCommand `
    -Arguments @("volume", "create", $volumeName) `
    -FailureMessage "Failed to create the PostgreSQL Docker volume. Make sure Docker Desktop is running." | Out-Null

Write-Host "Creating PostgreSQL container: $containerName"
Invoke-DockerCommand `
    -Arguments @(
        "run",
        "-d",
        "--name", $containerName,
        "-e", "POSTGRES_DB=jiujitsu_academy",
        "-e", "POSTGRES_USER=postgres",
        "-e", "POSTGRES_PASSWORD=postgres",
        "-p", "5432:5432",
        "-v", "${volumeName}:/var/lib/postgresql/data",
        $imageName
    ) `
    -FailureMessage "Failed to create the PostgreSQL container. Make sure Docker Desktop is running." | Out-Null

Write-Host "PostgreSQL is available on localhost:5432"
