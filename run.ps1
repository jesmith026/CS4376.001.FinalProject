# Runs the Library Management System demo (Windows).
#   .\run.ps1         start the interactive CLI
#   .\run.ps1 test    run the unit tests
param([string]$Command = "")
$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    Write-Error "The .NET SDK was not found. Install .NET 10 from https://dotnet.microsoft.com/download"
    exit 1
}

if ($Command -eq "test") {
    dotnet test
} else {
    dotnet run --project src/LibrarySystem.Cli
}
exit $LASTEXITCODE
