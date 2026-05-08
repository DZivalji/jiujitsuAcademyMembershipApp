$ErrorActionPreference = "Stop"

$containerName = "jiujitsu-academy-postgres"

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

if (-not $existingContainerId) {
    Write-Host "PostgreSQL container does not exist: $containerName"
    exit 0
}

Write-Host "Stopping PostgreSQL container: $containerName"
Invoke-DockerCommand `
    -Arguments @("stop", $containerName) `
    -FailureMessage "Failed to stop the PostgreSQL container. Make sure Docker Desktop is running." | Out-Null
Write-Host "PostgreSQL container stopped."
