# BOM2Excel 빌드 · 설치 파일 생성 규칙

## 1. 기술 스택
| 항목 | 선택 |
|---|---|
| 언어 | C# (.NET 8, `net8.0`) |
| UI | Avalonia 11.2.3 (Fluent 테마, 라이트/다크) |
| 아이콘 | Phosphor Icons **Duotone** (MIT) — `PhIcon` 컨트롤 + `PhosphorData.cs` |
| 엑셀 출력 | ClosedXML 0.104.2 (Excel 설치 불필요) |
| 테스트 | xUnit |
| 설치 파일 | Inno Setup 6 |
| 대상 OS | Windows 10/11 x64 전용 |

## 2. 개발 환경 준비 (최초 1회)
```powershell
winget install --id Microsoft.DotNet.SDK.8 -e
winget install --id JRSoftware.InnoSetup -e
```
- .NET SDK 8.x 필요 (`dotnet --list-sdks` 로 확인).
- Inno Setup 6 은 `C:\Users\<사용자>\AppData\Local\Programs\Inno Setup 6\` 또는 `Program Files (x86)\Inno Setup 6\` 에 설치되며, 스크립트가 두 경로를 자동 탐색한다.

## 3. 폴더 구조
```
BOM2Excel/
  Directory.Build.props      ← 버전·공통 설정의 단일 출처
  BOM2Excel.sln
  src/BOM2Excel.Core/        파서, 모델, 엑셀 작성 (UI 무관)
  src/BOM2Excel.App/         Avalonia UI (어셈블리명 BOM2Excel → BOM2Excel.exe)
  tests/BOM2Excel.Tests/     xUnit (samples\*.BOM 사용)
  samples/                   샘플 .BOM / 참고용 .xlsx
  scripts/build.ps1          테스트 + 단일 exe 게시
  scripts/make-installer.ps1 build + Inno Setup 컴파일
  scripts/capture-screenshots.ps1  설명서용 스크린샷 자동 캡처 (docs\manual\images)
  scripts/build-manual.ps1   docs\manual\manual.html → docs\BOM2Excel-사용설명서.pdf (Edge 헤드리스)
  installer/BOM2Excel.iss    Inno Setup 스크립트
  docs/manual/               사용 설명서 원본 (HTML/CSS/이미지)
  artifacts/                 빌드 산출물 (git 제외)
    publish/win-x64/BOM2Excel.exe
    installer/BOM2Excel-Setup-<버전>.exe
  docs/BUILD.md              이 문서
```

## 4. 일상 개발 명령
```powershell
dotnet build                         # 전체 빌드
dotnet test tests\BOM2Excel.Tests    # 테스트
dotnet run --project src\BOM2Excel.App   # 앱 실행
```

## 5. 릴리스 빌드 규칙
1. **버전은 `Directory.Build.props` 의 `<Version>` 한 곳만 수정한다.** (예: `0.1.0` → `0.2.0`)
   - 형식은 `주.부.수정` (SemVer). 설치 파일명, 설치 프로그램 버전, 앱 "정보" 화면에 모두 이 값이 반영된다.
2. 테스트가 전부 통과해야만 게시된다. (`build.ps1` 은 테스트 실패 시 중단)
3. 게시는 반드시 `scripts\build.ps1` 로 한다. 옵션은 다음으로 고정:
   - `-r win-x64 --self-contained true` : .NET 런타임이 없는 PC에서도 실행
   - `PublishSingleFile=true`, `IncludeNativeLibrariesForSelfExtract=true` : 단일 exe
   - `DebugType=None` : pdb 미포함
   - 트리밍(`PublishTrimmed`)은 **사용하지 않는다** (Avalonia 리플렉션 문제 방지)
4. 산출물 경로는 항상 `artifacts\publish\win-x64\`. 수동으로 다른 곳에 게시하지 않는다.

```powershell
.\scripts\build.ps1               # 테스트 + 게시
.\scripts\build.ps1 -SkipTests    # 테스트 생략 (개발 중에만)
```

## 6. 설치 파일 생성 규칙 (Inno Setup)
```powershell
.\scripts\make-installer.ps1
```
결과: `artifacts\installer\BOM2Excel-Setup-<버전>.exe`

규칙:
1. **`.iss` 를 Inno Setup IDE로 직접 컴파일하지 않는다.** 항상 `make-installer.ps1` 을 쓴다. (버전이 `/DMyAppVersion` 으로 전달되므로 직접 컴파일하면 `0.0.0` 이 된다.)
2. `installer\BOM2Excel.iss` 의 **`AppId` GUID는 절대 바꾸지 않는다.** 바꾸면 업그레이드가 아니라 별개 프로그램으로 설치된다.
3. 설치 원본은 `artifacts\publish\win-x64\BOM2Excel.exe` 하나뿐이다. 파일을 추가하면 `[Files]` 에 등록한다.
4. 설치 방식: 기본은 **사용자 단위 설치**(`PrivilegesRequired=lowest`, 관리자 권한 불필요, `{autopf}` = `%LOCALAPPDATA%\Programs`). 설치 시작 시 "모든 사용자" 선택도 가능하다.
5. 바탕화면 아이콘은 설치 중 선택 사항(기본 해제). 시작 메뉴 바로가기는 항상 생성.
6. 같은 `AppId` 로 더 높은 버전을 실행하면 기존 설치 위에 업그레이드된다. 제거는 Windows "설치된 앱" 에서 한다.
7. 설치 마법사 언어는 현재 영어(`compiler:Default.isl`)다. 한국어 마법사가 필요하면 Inno Setup 설치 폴더의 `Languages\` 에 `Korean.isl` 이 있는지 확인 후 `[Languages]` 에 추가한다.

## 6-1. 아이콘 추가 규칙 (Phosphor Duotone)
- 아이콘은 **Phosphor Duotone 만** 사용한다. (Regular/Bold 등 혼용 금지, 직접 그린 Path 금지)
- 사용법: XAML 에서 `<local:PhIcon Classes="ico" Kind="아이콘이름"/>` (색은 `Foreground`, 크기는 `Width/Height`)
- 새 아이콘 추가 절차:
  1. https://phosphoricons.com 에서 이름 확인 (예: `gear`)
  2. `https://unpkg.com/@phosphor-icons/core@2.1.1/assets/duotone/<이름>-duotone.svg` 를 받는다 (버전 고정).
  3. `<path ... opacity="0.2"/>` 의 `d` 는 배경(Bg), 나머지 `<path>` 의 `d` 는 전경(Fg)으로 `src\BOM2Excel.App\PhosphorData.cs` 의 `Icons` 딕셔너리에 `["이름"] = ("Bg", "Fg")` 로 추가한다.
- 현재 등록: `swap`, `file-xls`, `file-text`, `sliders-horizontal`, `info`, `moon`, `sun`, `upload-simple`, `x`
- 라이선스: MIT (© Phosphor Icons). 앱 "정보" 화면에 출처를 표기한다.

## 6-2. 앱 아이콘 (`app.ico`)
- 디자인: 보라→파랑 그라데이션 라운드 타일 + 문서(.BOM) → 표(엑셀) 그림 (후보 C, SkiaSharp 로 직접 그림). 앱 내 로고(사이드바·정보 화면)는 같은 그림의 `assets\logo.png` 를 사용한다.
- 파일: `src\BOM2Excel.App\assets\app.ico` (16/24/32/48/64/128/256px). 다음 세 곳에서 사용한다.
  - exe 아이콘: `BOM2Excel.App.csproj` 의 `ApplicationIcon`
  - 창/작업표시줄: `MainWindow.axaml` 의 `Icon="avares://BOM2Excel/assets/app.ico"` (`AvaloniaResource` 로 포함)
  - 설치 파일: `BOM2Excel.iss` 의 `SetupIconFile`
- 디자인을 바꾸려면 `tools\IconGen\Program.cs` 를 수정하고 다시 생성한다. (솔루션에는 포함되지 않는 별도 도구)
```powershell
dotnet run --project tools\IconGen -- src\BOM2Excel.App\assets\app.ico src\BOM2Excel.App\assets\logo.png
```
- 설명서 표지용 `docs\manual\images\app-icon.png` 는 `logo.png` 를 복사해 쓴다.
- 아이콘을 다시 만든 뒤에는 반드시 `scripts\make-installer.ps1` 로 다시 빌드한다. (Windows 아이콘 캐시 때문에 바탕화면/탐색기에서 예전 아이콘이 보이면 로그아웃 후 확인)

## 7. 사용자 데이터
- 설정: `%APPDATA%\BOM2Excel\settings.json` (테마, 저장 위치, 섹션 라벨 등). 앱 제거 시 자동 삭제되지 않는다.

## 8. 릴리스 체크리스트
- [ ] `Directory.Build.props` 버전 증가
- [ ] `dotnet test` 통과
- [ ] `.\scripts\make-installer.ps1` 성공
- [ ] 설치 파일을 깨끗한 환경(또는 다른 PC)에서 설치 → 샘플 `.BOM` 변환 → 엑셀 확인
- [ ] 라이트/다크 테마, 드래그&드롭, 설정 저장 확인
- [ ] `artifacts\installer\BOM2Excel-Setup-<버전>.exe` 를 배포

## 8-1. GitHub Actions 로 설치 파일 만들기
워크플로: `.github/workflows/release.yml` (러너: `windows-latest`, 내부에서 `scripts\make-installer.ps1` 실행)

| 동작 | 결과 |
|---|---|
| `main` 에 push / PR | 테스트 + 설치 파일 빌드. **Actions → 해당 실행 → Artifacts → BOM2Excel-Setup** 에서 받기 |
| Actions 탭 → Build installer → **Run workflow** | 수동 빌드 (Artifacts 로 받기) |
| `v<버전>` 태그 push | 위 빌드 + **GitHub Release** 자동 생성, 설치 파일 첨부 |

릴리스 순서:
```powershell
# 1) Directory.Build.props 의 <Version> 올리고 CHANGELOG 갱신 후 커밋·push
# 2) 같은 버전의 태그를 만들어 push (태그와 Version 이 다르면 실패)
git tag v0.1.0
git push origin v0.1.0
```

## 9. 문제 해결
| 증상 | 원인 / 해결 |
|---|---|
| `No .NET SDKs were found` | .NET SDK 8 설치 (2장) |
| `ISCC.exe 를 찾을 수 없습니다` | Inno Setup 6 설치 (2장) |
| 스크립트 한글이 깨져 보임 | `.ps1` 은 **UTF-8 BOM** 으로 저장해야 한다 (Windows PowerShell 5.1) |
| `AVLN2000` XAML 오류 | Avalonia 11.2 에 없는 속성 사용 (예: `Grid.RowSpacing` 은 11.3+) |
| 엑셀 저장 시 `IOException` | 결과 xlsx 가 Excel 에서 열려 있음 → 닫고 재시도 |
