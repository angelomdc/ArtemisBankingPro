$ErrorActionPreference = "Stop"

Set-Location $PSScriptRoot

Write-Host "Artemis Banking Pro - Setup" -ForegroundColor Cyan

function Invoke-Dotnet {
    & dotnet @args

    if ($LASTEXITCODE -ne 0) {
        throw "A dotnet command failed."
    }
}

Write-Host "Restoring dependencies..."
Invoke-Dotnet restore

Write-Host "Configuring User Secrets..."

Invoke-Dotnet user-secrets init --project ABP.WebApp
Invoke-Dotnet user-secrets init --project ABP.WebAPI

$seedPassword = "Artemis@2026!"

Invoke-Dotnet user-secrets set "Seed:Password" $seedPassword --project ABP.WebApp
Invoke-Dotnet user-secrets set "Seed:Password" $seedPassword --project ABP.WebAPI

$bytes = New-Object byte[] 64
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$key = [Convert]::ToBase64String($bytes)
$rng.Dispose()

Invoke-Dotnet user-secrets set "JwtSettings:Key" $key --project ABP.WebAPI

Invoke-Dotnet user-secrets set "PublicBaseUrl" "http://localhost:5207" --project ABP.WebApp

Write-Host "Building solution..."
Invoke-Dotnet build

Write-Host ""
Write-Host "Start Docker Desktop before continuing."

docker info 2>$null | Out-Null

if ($LASTEXITCODE -eq 0) {

    $containers = docker ps -a --format "{{.Names}}"

    if ($containers -contains "abp-mail") {
        docker start abp-mail
    }
    else {
        docker run -d --name abp-mail `
            -p 127.0.0.1:5050:80 `
            -p 127.0.0.1:2525:25 `
            rnwood/smtp4dev
    }
}
else {
    Write-Host "Docker is not running." -ForegroundColor Yellow
}

Write-Host ""
Write-Host "Initial setup completed." -ForegroundColor Green
Write-Host "Configure your local SQL Server connection."
Write-Host "Apply EF Core migrations before running the apps."
Write-Host ""
Write-Host "WebApp: http://localhost:5207"
Write-Host "Swagger: http://localhost:5177/swagger"
Write-Host "Email: http://localhost:5050"
