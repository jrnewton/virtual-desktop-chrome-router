<#
.SYNOPSIS
    Packages VDRouter into a distributable zip file.
.DESCRIPTION
    Builds a self-contained exe and bundles it with install.ps1 into a zip
    that can be extracted and installed on another PC.
#>
$ErrorActionPreference = 'Stop'

# Ensure dotnet is on PATH
$dotnetDir = "C:\Program Files\dotnet"
if (Test-Path $dotnetDir) {
    $env:PATH = "$dotnetDir;$env:PATH"
}

$project = Join-Path $PSScriptRoot "src\VDRouter\VDRouter.csproj"
$publishDir = Join-Path $PSScriptRoot "publish"
$stagingDir = Join-Path $PSScriptRoot "staging"
$zipName = "VDRouter.zip"
$zipPath = Join-Path $PSScriptRoot $zipName

# Build
Write-Host "Building self-contained exe..." -ForegroundColor Cyan
dotnet publish $project -c Release -r win-x64 --self-contained -o $publishDir

# Stage
if (Test-Path $stagingDir) { Remove-Item $stagingDir -Recurse -Force }
New-Item -ItemType Directory -Path $stagingDir | Out-Null

Copy-Item (Join-Path $publishDir "VDRouter.exe") $stagingDir
Copy-Item (Join-Path $PSScriptRoot "install.ps1") $stagingDir
Copy-Item (Join-Path $PSScriptRoot "README.md") $stagingDir

# Zip
if (Test-Path $zipPath) { Remove-Item $zipPath -Force }
Compress-Archive -Path "$stagingDir\*" -DestinationPath $zipPath

# Cleanup
Remove-Item $stagingDir -Recurse -Force

$size = [math]::Round((Get-Item $zipPath).Length / 1MB, 1)
Write-Host ""
Write-Host "Packaged: $zipPath ($size MB)" -ForegroundColor Green
Write-Host ""
Write-Host "To install on another PC:" -ForegroundColor Yellow
Write-Host "  1. Extract $zipName"
Write-Host "  2. Run: powershell -ExecutionPolicy Bypass -File install.ps1"
