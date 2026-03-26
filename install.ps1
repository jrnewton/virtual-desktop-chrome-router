#Requires -RunAsAdministrator
<#
.SYNOPSIS
    Installs or uninstalls VDRouter as a registered browser.
.DESCRIPTION
    Copies a pre-built VDRouter to a permanent location, registers it as a
    browser handler, and opens Default Apps settings. Run build.ps1 -Publish first.
#>
param(
    [switch]$Uninstall,
    [string]$InstallDir = "$env:LOCALAPPDATA\VDRouter"
)

$ErrorActionPreference = 'Stop'

if ($Uninstall) {
    Write-Host "Uninstalling VDRouter..." -ForegroundColor Yellow

    # Remove startup entry
    $runKey = "HKCU:\Software\Microsoft\Windows\CurrentVersion\Run"
    Remove-ItemProperty -Path $runKey -Name "VDRouter" -ErrorAction SilentlyContinue

    # Remove browser registration
    Remove-Item -Path "HKCU:\Software\Clients\StartMenuInternet\VDRouter" -Recurse -ErrorAction SilentlyContinue
    Remove-ItemProperty -Path "HKCU:\Software\RegisteredApplications" -Name "VDRouter" -ErrorAction SilentlyContinue
    Remove-Item -Path "HKCU:\Software\Classes\VDRouterURL" -Recurse -ErrorAction SilentlyContinue
    Remove-Item -Path "HKCU:\Software\Classes\VDRouterHTML" -Recurse -ErrorAction SilentlyContinue

    # Stop running instance
    Get-Process -Name VDRouter -ErrorAction SilentlyContinue | Stop-Process -Force

    # Remove install dir
    if (Test-Path $InstallDir) {
        Remove-Item -Path $InstallDir -Recurse -Force
    }

    Write-Host "VDRouter uninstalled." -ForegroundColor Green
    return
}

# Find VDRouter.exe — check same directory first (zip package), then publish/
$localExe = Join-Path $PSScriptRoot "VDRouter.exe"
$publishDir = Join-Path $PSScriptRoot "publish"
if (Test-Path $localExe) {
    $publishDir = $PSScriptRoot
} elseif (-not (Test-Path (Join-Path $publishDir "VDRouter.exe"))) {
    throw "No VDRouter.exe found. Run '.\build.ps1 -Publish' first, or extract the zip package."
}

# Copy to install location
Write-Host "Installing to $InstallDir ..." -ForegroundColor Cyan
Get-Process -Name VDRouter -ErrorAction SilentlyContinue | Stop-Process -Force
if (-not (Test-Path $InstallDir)) {
    New-Item -ItemType Directory -Path $InstallDir -Force | Out-Null
}
Copy-Item -Path "$publishDir\*" -Destination $InstallDir -Recurse -Force

$exePath = Join-Path $InstallDir "VDRouter.exe"
if (-not (Test-Path $exePath)) {
    throw "Install failed: $exePath not found"
}

# Register and set as default browser
Write-Host "Registering VDRouter as a browser..." -ForegroundColor Cyan
Start-Process -FilePath $exePath -ArgumentList "--set-default" -Wait

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "  VDRouter installed successfully!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "Select 'VDRouter' as the default browser in the Settings window that opened." -ForegroundColor Yellow
