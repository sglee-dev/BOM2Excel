<#
  BOM2Excel 빌드 스크립트: 복원 -> 테스트 -> 단일 exe 게시.
  사용법:  .\scripts\build.ps1            (Release)
           .\scripts\build.ps1 -SkipTests
  결과:    artifacts\publish\win-x64\BOM2Excel.exe
#>
param(
    [string]$Configuration = 'Release',
    [switch]$SkipTests
)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
Set-Location $root

$publishDir = Join-Path $root 'artifacts\publish\win-x64'
if (Test-Path $publishDir) { Remove-Item $publishDir -Recurse -Force }

dotnet restore BOM2Excel.sln
if ($LASTEXITCODE) { throw 'restore 실패' }

if (-not $SkipTests) {
    dotnet test tests\BOM2Excel.Tests -c $Configuration
    if ($LASTEXITCODE) { throw '테스트 실패 - 게시 중단' }
}

dotnet publish src\BOM2Excel.App -c $Configuration -r win-x64 --self-contained true `
    -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:DebugType=None -p:DebugSymbols=false `
    -o $publishDir
if ($LASTEXITCODE) { throw 'publish 실패' }

Write-Host "게시 완료: $publishDir\BOM2Excel.exe"
