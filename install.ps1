#Requires -RunAsAdministrator
<#
.SYNOPSIS
    Installs VDRouter as a registered browser on this system.
.DESCRIPTION
    Builds VDRouter (if needed), copies it to a permanent location, registers it
    as a browser handler, and optionally opens Default Apps settings so you can
    set it as the default browser.
#>
param(
    [switch]$Uninstall,
    [string]$InstallDir = "$env:LOCALAPPDATA\VDRouter"
)

$ErrorActionPreference = 'Stop'

$projectDir = Join-Path $PSScriptRoot "src\VDRouter"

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

Write-Host "Building VDRouter..." -ForegroundColor Cyan
Push-Location $projectDir
try {
    dotnet publish -c Release -r win-x64 --self-contained -o "$InstallDir"
} finally {
    Pop-Location
}

$exePath = Join-Path $InstallDir "VDRouter.exe"
if (-not (Test-Path $exePath)) {
    throw "Build failed: $exePath not found"
}

Write-Host "Registering VDRouter as a browser..." -ForegroundColor Cyan
# Run VDRouter briefly to self-register, then it will stay as tray app
Start-Process -FilePath $exePath -ArgumentList "--register"
Start-Sleep -Seconds 2

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "  VDRouter installed successfully!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "To set as default browser:" -ForegroundColor Yellow
Write-Host "  1. Open Windows Settings > Default Apps"
Write-Host "  2. Select 'VDRouter' as the default browser"
Write-Host ""
Write-Host "Opening Default Apps settings..." -ForegroundColor Cyan
Start-Process "ms-settings:defaultapps"
