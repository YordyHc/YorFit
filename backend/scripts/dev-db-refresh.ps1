param(
    [switch]$Seed
)

$ErrorActionPreference = "Stop"

$repositoryRoot = (Resolve-Path (Join-Path $PSScriptRoot "..\..")).Path
$apiProject = Join-Path $repositoryRoot "backend\src\YorFit.Api\YorFit.Api.csproj"
$infrastructureProject = Join-Path $repositoryRoot "backend\src\YorFit.Infrastructure\YorFit.Infrastructure.csproj"
$developmentSettings = Join-Path $repositoryRoot "backend\src\YorFit.Api\appsettings.Development.json"

if (-not (Test-Path $developmentSettings)) {
    throw "No se encontró appsettings.Development.json. Configura la conexión local antes de continuar."
}

$settings = Get-Content $developmentSettings -Raw | ConvertFrom-Json
$connectionString = $env:ConnectionStrings__DefaultConnection
if ([string]::IsNullOrWhiteSpace($connectionString)) {
    $connectionString = $settings.ConnectionStrings.DefaultConnection
}

$hostMatch = [regex]::Match($connectionString, '(?i)(?:^|;)\s*(?:Host|Server)\s*=\s*([^;]+)')
$databaseMatch = [regex]::Match($connectionString, '(?i)(?:^|;)\s*(?:Database|Initial Catalog)\s*=\s*([^;]+)')
if (-not $hostMatch.Success -or -not $databaseMatch.Success) {
    throw "La cadena de conexión no contiene Host y Database reconocibles."
}

$hostValue = $hostMatch.Groups[1].Value.Trim().Trim('"').Trim("'")
$databaseName = $databaseMatch.Groups[1].Value.Trim().Trim('"').Trim("'")

if ($hostValue -notin @("localhost", "127.0.0.1", "::1", "[::1]") -or $databaseName -ne "YorFit") {
    throw "Por seguridad, este comando solo permite borrar la base local 'YorFit' en localhost."
}

Write-Host "Se eliminará por completo la base local '$databaseName' en '$hostValue'."
if ((Read-Host "Escribe YorFit para confirmar") -cne "YorFit") {
    throw "Operación cancelada."
}

$previousEnvironment = $env:ASPNETCORE_ENVIRONMENT
$previousSigningKey = $env:Authentication__Jwt__SigningKey
try {
    $env:ASPNETCORE_ENVIRONMENT = "Development"
    if ([string]::IsNullOrWhiteSpace($env:Authentication__Jwt__SigningKey)) {
        $env:Authentication__Jwt__SigningKey = "YorFit-Local-EF-DesignTime-Key-Only-Not-For-Production"
    }

    & dotnet ef database drop --force --project $infrastructureProject --startup-project $apiProject
    if ($LASTEXITCODE -ne 0) {
        throw "Falló el borrado de la base de datos."
    }

    & dotnet ef database update --project $infrastructureProject --startup-project $apiProject
    if ($LASTEXITCODE -ne 0) {
        throw "Falló la aplicación de las migraciones."
    }

    if ($Seed) {
        & dotnet run --project $apiProject -- --seed-data
        if ($LASTEXITCODE -ne 0) {
            throw "Falló la carga de los datos iniciales."
        }
    }
}
finally {
    $env:ASPNETCORE_ENVIRONMENT = $previousEnvironment
    $env:Authentication__Jwt__SigningKey = $previousSigningKey
}

Write-Host "Base de datos recreada$(if ($Seed) { ' y datos iniciales cargados' })."
