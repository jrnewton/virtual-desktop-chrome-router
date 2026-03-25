<#
.SYNOPSIS
    Builds VDRouter.
.PARAMETER Publish
    Publish a self-contained single-file exe to the publish/ folder.
.PARAMETER Clean
    Clean before building.
#>
param(
    [switch]$Publish,
    [switch]$Clean
)

$ErrorActionPreference = 'Stop'

# Ensure dotnet is on PATH
$dotnetDir = "C:\Program Files\dotnet"
if (Test-Path $dotnetDir) {
    $env:PATH = "$dotnetDir;$env:PATH"
}

$project = Join-Path $PSScriptRoot "src\VDRouter\VDRouter.csproj"

if ($Clean) {
    Write-Host "Cleaning..." -ForegroundColor Yellow
    dotnet clean $project -c Release
}

if ($Publish) {
    $outDir = Join-Path $PSScriptRoot "publish"
    Write-Host "Publishing self-contained exe to $outDir ..." -ForegroundColor Cyan
    dotnet publish $project -c Release -r win-x64 --self-contained -o $outDir
} else {
    Write-Host "Building..." -ForegroundColor Cyan
    dotnet build $project -c Release
}
