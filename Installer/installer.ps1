$ErrorActionPreference = 'Stop'
Set-Location (Split-Path $PSScriptRoot -Parent)

$wixVersion = (Get-Content .config/dotnet-tools.json -Raw | ConvertFrom-Json).tools.wix.version
if (-not $wixVersion) { throw 'wix version missing from .config/dotnet-tools.json' }

$publishDir = if ($env:PublishDir) { $env:PublishDir } else { 'publish/VisualME7Logger/' }
$publishDir = (Resolve-Path $publishDir).Path
if (-not $publishDir.EndsWith('\')) { $publishDir += '\' }
$fv = [Diagnostics.FileVersionInfo]::GetVersionInfo((Join-Path $publishDir 'VisualME7Logger.exe'))
$major = [int]$fv.FileMajorPart
if ($major -ge 256) { $major = $major % 100 }
$msiVersion = '{0}.{1}.{2}.{3}' -f $major, $fv.FileMinorPart, $fv.FileBuildPart, $fv.FilePrivatePart
$msi = "Installer/bin/Release/VisualME7Logger-$($env:FULL_VERSION).msi"
New-Item -ItemType Directory -Force -Path Installer/bin/Release | Out-Null
Write-Host "WiX $wixVersion (local tool), $msi"

dotnet tool restore
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet tool run wix -- --acceptEula wix7 extension add "WixToolset.UI.wixext/$wixVersion" "WixToolset.NetFx.wixext/$wixVersion" --global
if ($LASTEXITCODE) { exit $LASTEXITCODE }
dotnet tool run wix -- --acceptEula wix7 build -arch x64 -d "DotNetMajor=$($env:DOTNET_MAJOR)" -d "MsiVersion=$msiVersion" -bindpath "Publish=$publishDir" -ext WixToolset.UI.wixext -ext WixToolset.NetFx.wixext -o $msi Installer/Product.wxs
if ($LASTEXITCODE) { exit $LASTEXITCODE }
