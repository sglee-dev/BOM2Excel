<#
  사용 설명서 PDF 생성: docs\manual\manual.html -> docs\BOM2Excel-사용설명서.pdf  (Microsoft Edge 헤드리스 사용)
  사용법:  .\scripts\build-manual.ps1
  스크린샷을 새로 찍으려면 먼저 .\scripts\capture-screenshots.ps1 를 실행하세요.
#>
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$html = Join-Path $root 'docs\manual\manual.html'
$pdf  = Join-Path $root 'docs\BOM2Excel-사용설명서.pdf'

$edge = @("${env:ProgramFiles(x86)}\Microsoft\Edge\Application\msedge.exe",
          "$env:ProgramFiles\Microsoft\Edge\Application\msedge.exe") | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $edge) { throw 'Microsoft Edge 를 찾을 수 없습니다.' }

$url = ([Uri]$html).AbsoluteUri
$profile = Join-Path $env:TEMP 'bom2excel_manual_edge'
if (Test-Path $pdf) { Remove-Item $pdf -Force }
$edgeArgs = @('--headless=new', '--disable-gpu', '--no-pdf-header-footer', "--user-data-dir=`"$profile`"", "--print-to-pdf=`"$pdf`"", "`"$url`"")
Start-Process -FilePath $edge -ArgumentList $edgeArgs -Wait -WindowStyle Hidden
Start-Sleep -Seconds 2
if (-not (Test-Path $pdf)) { throw 'PDF 생성 실패' }
Write-Host "생성 완료: $pdf ($([math]::Round((Get-Item $pdf).Length / 1KB)) KB)"
