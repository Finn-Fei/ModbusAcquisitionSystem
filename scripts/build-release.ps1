<#
    Build distributable packages for ModbusAcquisitionSystem.

    Usage:
        powershell -ExecutionPolicy Bypass -File scripts/build-release.ps1
        powershell -ExecutionPolicy Bypass -File scripts/build-release.ps1 -Version 1.0.1

    Version defaults to the <Version> property in ModbusAcquisitionSystem.csproj
    (single source of truth). Output (dist/):
        ModbusAcquisitionSystem-v<ver>-win-x64-standalone.zip          self-contained, runs anywhere
        ModbusAcquisitionSystem-v<ver>-win-x64-framework-dependent.zip  needs .NET 10 Desktop Runtime

    Design note: each run stages into a fresh timestamped folder under %TEMP%
    and never deletes directories, so the script is safe to re-run (zips are
    overwritten) and does not depend on recursive-remove permissions.

    Note: keep this file ASCII-only. Windows PowerShell 5.1 parses BOM-less
    .ps1 files as ANSI and would mangle any Chinese literal.
#>
param(
    [string]$Version = ""
)

$ErrorActionPreference = "Stop"

$root  = Split-Path -Parent $PSScriptRoot
$dist  = Join-Path $root "dist"
$proj  = Join-Path $root "ModbusAcquisitionSystem.csproj"
$stage = Join-Path $env:TEMP ("modbus-pkg-" + (Get-Date -Format "yyyyMMdd-HHmmss"))

if (-not (Test-Path $proj)) { throw "csproj not found: $proj" }

# Version: default to the csproj <Version> so the number has a single source
if ([string]::IsNullOrWhiteSpace($Version)) {
    $csprojXml = [xml](Get-Content $proj -Raw)
    $Version = $csprojXml.Project.PropertyGroup.Version | Where-Object { $_ } | Select-Object -First 1
    if ([string]::IsNullOrWhiteSpace($Version)) { throw "no <Version> found in csproj" }
}
Write-Host ("==> version: " + $Version)

New-Item -ItemType Directory -Path $dist  -Force | Out-Null
New-Item -ItemType Directory -Path $stage -Force | Out-Null

function New-Package {
    param(
        [Parameter(Mandatory=$true)][string]$Name,
        [Parameter(Mandatory=$true)][string]$SelfContained,
        [string]$ExtraProps = "",
        [Parameter(Mandatory=$true)][string]$ReadmeTemplate
    )

    $out = Join-Path $stage $Name
    Write-Host ("==> publishing " + $Name + " (self-contained=" + $SelfContained + ")")

    $dargs = @(
        "publish", $proj,
        "-c", "Release",
        "-r", "win-x64",
        "--self-contained", $SelfContained,
        "-o", $out,
        "--nologo",
        ("-p:Version=" + $Version)
    )
    if ($ExtraProps) { $dargs += $ExtraProps.Split(" ", [System.StringSplitOptions]::RemoveEmptyEntries) }

    & dotnet @dargs
    if ($LASTEXITCODE -ne 0) { throw ("publish failed: " + $Name) }

    Copy-Item (Join-Path $root "config.example.json") $out -Force

    $readme = Join-Path $root ("scripts/pack/" + $ReadmeTemplate)
    if (Test-Path $readme) { Copy-Item $readme (Join-Path $out "README.txt") -Force }

    $zip = Join-Path $dist ("ModbusAcquisitionSystem-v{0}-win-x64-{1}.zip" -f $Version, $Name)
    Compress-Archive -Path $out -DestinationPath $zip -CompressionLevel Optimal -Force

    $mb = "{0:N1} MB" -f ((Get-Item $zip).Length / 1MB)
    Write-Host ("    -> " + (Split-Path -Leaf $zip) + "  " + $mb)
}

New-Package -Name "standalone" `
            -SelfContained "true" `
            -ExtraProps "-p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true" `
            -ReadmeTemplate "standalone.txt"

New-Package -Name "framework-dependent" `
            -SelfContained "false" `
            -ExtraProps "-p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true" `
            -ReadmeTemplate "framework-dependent.txt"

Write-Host ""
Write-Host "==> summary"
Get-ChildItem $dist -Filter *.zip | Sort-Object Length |
    ForEach-Object { Write-Host ("    {0,-62} {1,7:N1} MB" -f $_.Name, ($_.Length / 1MB)) }
Write-Host ("==> staged output kept at: " + $stage)
