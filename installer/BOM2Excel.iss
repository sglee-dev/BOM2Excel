; BOM2Excel 설치 스크립트 (Inno Setup 6)
; 직접 컴파일하지 말고 scripts\make-installer.ps1 로 실행한다. (버전은 /DMyAppVersion 으로 전달)

#ifndef MyAppVersion
  #define MyAppVersion "0.0.0"
#endif
#define MyAppName "BOM2Excel"
#define MyAppExe  "BOM2Excel.exe"

[Setup]
; AppId 는 한 번 정하면 절대 바꾸지 않는다 (업그레이드/제거 식별자).
AppId={{6E1B7A52-4C3D-4F0B-9D7A-2B8C5E0F31A4}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher=BOM2Excel
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
OutputDir=..\artifacts\installer
OutputBaseFilename=BOM2Excel-Setup-{#MyAppVersion}
Compression=lzma2
SolidCompression=yes
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
WizardStyle=modern
UninstallDisplayIcon={app}\{#MyAppExe}
SetupIconFile=..\src\BOM2Excel.App\assets\app.ico

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "..\artifacts\publish\win-x64\{#MyAppExe}"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExe}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExe}"; Description: "{cm:LaunchProgram,{#MyAppName}}"; Flags: nowait postinstall skipifsilent
; 앱의 '업데이트' 기능이 /SILENT /RELAUNCH=1 로 실행했을 때: 설치 후 자동으로 다시 시작한다.
Filename: "{app}\{#MyAppExe}"; Flags: nowait runasoriginaluser; Check: RelaunchRequested

[Code]
function RelaunchRequested: Boolean;
begin
  Result := ExpandConstant('{param:RELAUNCH|0}') = '1';
end;
