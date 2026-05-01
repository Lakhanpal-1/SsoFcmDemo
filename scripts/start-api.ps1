Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

Push-Location "$PSScriptRoot\.."
try {
    $root = (Get-Location).Path
    $env:DOTNET_CLI_HOME = Join-Path $root ".dotnet"
    $env:DOTNET_SKIP_FIRST_TIME_EXPERIENCE = "1"
    $env:NUGET_PACKAGES = Join-Path $root ".nuget\packages"

    dotnet restore .\SsoFcmDemo.slnx --configfile .\NuGet.Config
    dotnet run --project .\src\backend\SsoFcmDemo.API\SsoFcmDemo.API.csproj
}
finally {
    Pop-Location
}
