Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

Push-Location "$PSScriptRoot\..\src\frontend"
try {
    node .\server.mjs
}
finally {
    Pop-Location
}
