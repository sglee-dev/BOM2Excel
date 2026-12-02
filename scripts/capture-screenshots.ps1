<#
  사용 설명서용 스크린샷 자동 캡처.
  사용법:  .\scripts\capture-screenshots.ps1            (Release 빌드 결과 사용)
  결과:    docs\manual\images\*.png
  주의:    실행 중 마우스를 움직이거나 다른 창을 앞으로 가져오지 마세요. (실제 클릭/키 입력을 사용합니다)
           - 사용자 설정(%APPDATA%\BOM2Excel\settings.json)은 백업했다가 마지막에 복원합니다.
           - 화면에 보이는 경로가 중립적이도록 artifacts\demo 폴더를 W: 드라이브로 연결(subst)해서 사용하고, 끝나면 해제·삭제합니다.
#>
param(
    [string]$Exe = "$(Split-Path $PSScriptRoot -Parent)\src\BOM2Excel.App\bin\Release\net8.0\BOM2Excel.exe"
)
$ErrorActionPreference = 'Stop'
$root     = Split-Path $PSScriptRoot -Parent
$outDir   = Join-Path $root 'docs\manual\images'
$demoBase = Join-Path $root 'artifacts\demo'
$demoDir  = 'W:\BOM'
$sample   = 'W:\BOM\example.BOM'
$settingsFile = Join-Path $env:APPDATA 'BOM2Excel\settings.json'

Add-Type -AssemblyName System.Drawing, System.Windows.Forms
Add-Type @"
using System; using System.Runtime.InteropServices;
public class Cap {
  [StructLayout(LayoutKind.Sequential)] public struct RECT { public int L, T, R, B; }
  [StructLayout(LayoutKind.Sequential)] public struct POINT { public int X, Y; }
  [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
  [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
  [DllImport("user32.dll")] public static extern bool GetClientRect(IntPtr h, out RECT r);
  [DllImport("user32.dll")] public static extern bool ClientToScreen(IntPtr h, ref POINT p);
  [DllImport("user32.dll")] public static extern bool PrintWindow(IntPtr h, IntPtr hdc, uint flags);
  [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr a, int x, int y, int w, int ht, uint f);
  [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y);
  [DllImport("user32.dll")] public static extern void mouse_event(int f, int dx, int dy, int d, int e);
}
"@
[Cap]::SetProcessDPIAware() | Out-Null

# 클라이언트 영역 좌표 (창을 1100x760 으로 맞췄을 때, 캡처 이미지에서 보정한 값)
$Nav = @{ Convert = @(59,142); Doc = @(59,262); Settings = @(59,582); About = @(59,687) }
$ConvertBtn = @(971,395)
$Field = @{ Project=@(600,212); Title=@(600,272); Date=@(600,332); Author=@(600,392); Fab=@(600,452); Doc=@(600,512) }

function Start-App($theme, $files, $height = 760, $openAfter = $false) {
    $json = @{ Theme = $theme; OpenFolderAfterConvert = $openAfter; UseCustomOutputFolder = $false; OutputFolder = '' } | ConvertTo-Json
    New-Item -ItemType Directory -Force (Split-Path $settingsFile) | Out-Null
    Set-Content $settingsFile $json -Encoding utf8
    $argList = @(); foreach ($f in $files) { $argList += "`"$f`"" }
    $p = if ($argList.Count) { Start-Process $Exe -ArgumentList $argList -PassThru } else { Start-Process $Exe -PassThru }
    Start-Sleep 4; $p.Refresh()
    [Cap]::SetWindowPos($p.MainWindowHandle, [IntPtr](-1), 20, 20, 1100, $height, 0x0040) | Out-Null
    Start-Sleep 1
    return $p
}
function Click($p, $pt) {
    $o = New-Object Cap+POINT; [Cap]::ClientToScreen($p.MainWindowHandle, [ref]$o) | Out-Null
    [Cap]::SetCursorPos($o.X + $pt[0], $o.Y + $pt[1]) | Out-Null; Start-Sleep -Milliseconds 400
    [Cap]::mouse_event(2,0,0,0,0); Start-Sleep -Milliseconds 100; [Cap]::mouse_event(4,0,0,0,0); Start-Sleep -Milliseconds 900
}
function Shot($p, $name) {
    [Cap]::SetCursorPos(2, 700) | Out-Null; Start-Sleep -Milliseconds 900      # 호버 효과 제거
    $h = $p.MainWindowHandle
    $wr = New-Object Cap+RECT; [Cap]::GetWindowRect($h, [ref]$wr) | Out-Null
    $cr = New-Object Cap+RECT; [Cap]::GetClientRect($h, [ref]$cr) | Out-Null
    $o  = New-Object Cap+POINT; [Cap]::ClientToScreen($h, [ref]$o) | Out-Null
    $full = New-Object Drawing.Bitmap ($wr.R - $wr.L), ($wr.B - $wr.T)
    $g = [Drawing.Graphics]::FromImage($full); $hdc = $g.GetHdc()
    [Cap]::PrintWindow($h, $hdc, 2) | Out-Null; $g.ReleaseHdc($hdc); $g.Dispose()
    $rect = New-Object Drawing.Rectangle ($o.X - $wr.L), ($o.Y - $wr.T), $cr.R, $cr.B
    $crop = $full.Clone($rect, $full.PixelFormat)
    $crop.Save((Join-Path $outDir "$name.png"), [Drawing.Imaging.ImageFormat]::Png)
    $crop.Dispose(); $full.Dispose()
    Write-Host "saved $name ($($cr.R)x$($cr.B))"
}
# 정보 화면에 보이는 사용자 폴더 경로(사용자 이름 포함)를 %APPDATA% 로 덮어쓴다.
function Mask-AboutPath {
    $f = Join-Path $outDir '05-about.png'
    $bmp = New-Object Drawing.Bitmap $f
    $g = [Drawing.Graphics]::FromImage($bmp)
    $g.TextRenderingHint = 'ClearTypeGridFit'
    $g.FillRectangle([Drawing.Brushes]::White, 264, 604, 530, 28)
    $font = New-Object Drawing.Font 'Malgun Gothic', 11.25, ([Drawing.FontStyle]::Regular), ([Drawing.GraphicsUnit]::Point)
    $brush = New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(118, 120, 140))
    $g.DrawString('%APPDATA%\BOM2Excel\settings.json', $font, $brush, 264, 606)
    $g.Dispose(); $tmp = "$f.tmp"; $bmp.Save($tmp); $bmp.Dispose()
    Move-Item $tmp $f -Force
}
function Stop-App($p) { if (-not $p.HasExited) { $p.Kill() }; Start-Sleep 1 }
function Type-Into($p, $pt, $text) {
    Click $p $pt
    [Windows.Forms.SendKeys]::SendWait('^a'); [Windows.Forms.SendKeys]::SendWait($text); Start-Sleep -Milliseconds 300
}

$backup = $null
if (Test-Path $settingsFile) { $backup = Get-Content $settingsFile -Raw }
if (Test-Path 'W:\') { throw 'W: 드라이브가 이미 사용 중입니다. 스크립트의 드라이브 문자를 바꾸세요.' }
New-Item -ItemType Directory -Force $outDir, (Join-Path $demoBase 'BOM') | Out-Null
Copy-Item (Join-Path $root 'samples\example.BOM') (Join-Path $demoBase 'BOM\example.BOM') -Force
subst W: $demoBase
try {
    # 1) 빈 상태 화면들 (라이트)
    $p = Start-App 1 @()
    Shot $p '01-convert-empty'
    Click $p $Nav.About;    Shot $p '05-about'
    Mask-AboutPath
    Stop-App $p

    # 설정 화면: 전체가 보이도록 창을 키우고, 기본값(변환 후 폴더 열기 켜짐)으로 캡처
    $p = Start-App 1 @() 900 $true
    Click $p @(59, ($Nav.Settings[1] + 140)); Shot $p '04-settings'
    Stop-App $p

    # 2) 파일 열기 → 문서정보 입력 → 변환 (라이트)
    $p = Start-App 1 @($sample)
    Shot $p '02-convert-loaded'
    Click $p $Nav.Doc
    Shot $p '03-docinfo-empty'
    Type-Into $p $Field.Project 'EXAMPLE-BOARD'
    Type-Into $p $Field.Title   'Main controller BOM'
    Type-Into $p $Field.Date    '2024-03-05'
    Type-Into $p $Field.Author  'Hardware Team'
    Type-Into $p $Field.Fab     'REV 1.0'
    Type-Into $p $Field.Doc     'REV 1.0'
    Shot $p '03-docinfo-filled'
    Click $p $Nav.Convert
    Click $p $ConvertBtn
    Start-Sleep 2
    Shot $p '02-convert-done'
    Stop-App $p

    # 3) 다크 테마
    $p = Start-App 2 @($sample)
    Click $p $ConvertBtn
    Start-Sleep 2
    Shot $p '06-dark-convert-done'
    Stop-App $p
    $p = Start-App 2 @() 900 $true
    Click $p @(59, ($Nav.Settings[1] + 140)); Shot $p '06-dark-settings'
    Stop-App $p
}
finally {
    Get-Process BOM2Excel -ErrorAction SilentlyContinue | Stop-Process -Force
    subst W: /d
    if (Test-Path $demoBase) { Remove-Item $demoBase -Recurse -Force -ErrorAction SilentlyContinue }
    if ($null -ne $backup) { Set-Content $settingsFile $backup -Encoding utf8 -NoNewline } elseif (Test-Path $settingsFile) { Remove-Item $settingsFile }
}
