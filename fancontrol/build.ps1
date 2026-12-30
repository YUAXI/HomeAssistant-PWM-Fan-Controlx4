[CmdletBinding()]
param([Parameter(Mandatory)][string]$FanControlDir)

$ErrorActionPreference = 'Stop'
$FanControlDir = (Resolve-Path -LiteralPath $FanControlDir).Path
$tests = Join-Path $PSScriptRoot 'tests'
dotnet build $tests -c Release "-p:FanControlDir=$FanControlDir"
if ($LASTEXITCODE -ne 0) { throw "Plugin build failed." }
dotnet (Join-Path $tests 'bin/Release/net10.0/Tests.dll')
if ($LASTEXITCODE -ne 0) { throw "Plugin tests failed." }

$dist = Join-Path (Split-Path -Parent $PSScriptRoot) 'dist'
New-Item -ItemType Directory -Force -Path $dist | Out-Null
$files = @(
    (Join-Path $PSScriptRoot 'src/bin/Release/net10.0/FanControl.ESPHome.dll')
    (Join-Path $PSScriptRoot 'FanControl.ESPHome.example.json')
    (Join-Path $PSScriptRoot 'README.md')
    (Join-Path $PSScriptRoot 'README.zh.md')
    (Join-Path $PSScriptRoot 'LICENSE')
)
$zip = Join-Path $dist 'FanControl.ESPHome.zip'
Compress-Archive -LiteralPath $files -DestinationPath $zip -Force
Get-FileHash -LiteralPath $zip -Algorithm SHA256
