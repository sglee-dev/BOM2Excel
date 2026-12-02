# 아키텍처

## 한눈에 보기

```
┌──────────────────────────── BOM2Excel.App (Avalonia, WinExe) ─────────────────────────────┐
│  App.axaml        테마 리소스(라이트/다크), 공통 스타일                                      │
│  MainWindow       사이드바 · 상단 바 · 4개 페이지(변환/문서정보/설정/정보)                  │
│  PhIcon           Phosphor Duotone 아이콘 컨트롤  ← PhosphorData (path 데이터)               │
│  AppSettings      %APPDATA%\BOM2Excel\settings.json 읽기/쓰기                               │
│  FileEntry        변환 목록의 한 줄 (이름, 경로, 상태, 색)                                   │
└───────────────┬────────────────────────────────────────────────────────────────────────────┘
                │ 참조
┌───────────────▼──────────────────── BOM2Excel.Core (net8.0, UI 비의존) ───────────────────┐
│  Parsers/BomFileParser   텍스트 → BomDocument                                              │
│  Models/BomModels        BomItem, BomDocument, ExportOptions                               │
│  Export/ExcelExporter    BomDocument + ExportOptions → .xlsx (ClosedXML)                   │
└────────────────────────────────────────────────────────────────────────────────────────────┘
tests/BOM2Excel.Tests   xUnit — Core 의 파서와 엑셀 출력 검증 (samples/example.BOM)
tools/IconGen           앱 아이콘 생성 (SkiaSharp), 솔루션 밖
```

## 설계 원칙
- **Core 는 UI 를 모릅니다.** 입력은 문자열/경로, 출력은 파일입니다. 그래서 테스트하기 쉽고 CLI 등 다른 UI 로 재사용할 수 있습니다.
- **파서는 입력 형식마다 하나**로 확장합니다. 현재는 `BomFileParser` 하나이며, 새 형식은 같은 `BomDocument` 를 돌려주는 파서를 추가합니다.
- **출력 양식은 코드에 고정**되어 있습니다(`ExcelExporter`). 옵션은 `ExportOptions` 로만 전달합니다.

## 데이터 흐름

```
파일 드롭/선택 → AddFiles → FileEntry 목록
 → [엑셀로 변환] → ConvertAll
     ├ BomFileParser.ParseFile(path)      → BomDocument (Items, ReportDate)
     ├ ExportOptions 구성                  ← 문서정보 입력 + AppSettings
     └ ExcelExporter.Export(doc, opt, out) → .xlsx 저장
 → FileEntry.Status/StatusBrush 갱신 → (설정에 따라) 탐색기에서 결과 파일 선택
```

## UI 구조

- **테마**: `App.axaml` 의 `ThemeDictionaries` (`Light` / `Dark`) 에 색 토큰(`BgBrush`, `SurfaceBrush`, `TextBrush` …)을 정의하고, 화면은 항상 `DynamicResource` 로 참조합니다. 코드는 `Application.RequestedThemeVariant` 만 바꿉니다.
- **포인트 색**: 테마와 무관한 `AccentGradient`(보라 `#B56BFF` → 파랑 `#5B8DFF`).
- **스타일 클래스**: `card`, `primary`, `ghost`, `nav`, `iconbtn`, `dz`(드롭존), `ico`(아이콘).
- **페이지 전환**: 4개 페이지가 한 `Grid` 안에 겹쳐 있고 `IsVisible` 로 전환합니다. 사이드바 버튼은 `active` 클래스로 선택 상태를 표시합니다.
- **아이콘**: `PhIcon` 이 `PhosphorData` 의 path 두 겹(배경 20% 불투명 + 전경)을 256×256 기준으로 그립니다.
- **드래그&드롭**: 드롭존 `Border` 에 `DragDrop.AllowDrop`; `DragEnter/Leave` 로 `over` 클래스를 켜고 끕니다.

## 설정과 사용자 데이터
`AppSettings` (JSON) — `Theme`(0 시스템 / 1 라이트 / 2 다크), `UseCustomOutputFolder`, `OutputFolder`, `OpenFolderAfterConvert`, `Renumber`, `SectionLabel`.
파일이 없거나 손상되면 기본값을 쓰며, 저장 실패는 조용히 무시합니다.

## 빌드 · 배포
[BUILD.md](BUILD.md) 참고. 요약: `scripts/build.ps1`(테스트 → self-contained 단일 exe) → `scripts/make-installer.ps1`(Inno Setup).

## 확장 지점
| 하고 싶은 것 | 손댈 곳 |
|---|---|
| 새 입력 형식(CSV, XML …) | `Core/Parsers/` 에 파서 추가, `MainWindow.ConvertAll` 에서 확장자별 선택 |
| 같은 부품 합치기 | `BomDocument` 후처리 단계 추가 후 `ExportOptions` 에 옵션 |
| 엑셀 양식 변경 | `ExcelExporter` (그리고 `docs/FORMAT.md`, 테스트) |
| 새 설정 | `AppSettings` + 설정 페이지 XAML + `HookSettings` |
| 새 아이콘 | [BUILD.md](BUILD.md) 의 "아이콘 추가 규칙" |
