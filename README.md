<p align="center">
  <img src="docs/manual/images/app-icon.png" alt="BOM2Excel" width="112">
</p>

<h1 align="center">BOM2Excel</h1>

하드웨어 설계 도구가 내보낸 **`.BOM` 파일을 보기 좋은 엑셀(`.xlsx`) 문서로 변환**하는 Windows 전용 데스크톱 프로그램입니다.
파일을 끌어다 놓기만 하면 됩니다. Microsoft Excel 이 설치되어 있지 않아도 동작합니다.

- 드래그&드롭 / 여러 파일 일괄 변환
- 미삽(NC) 부품 자동 감지 → 노란색 강조 + 하단 안내 문구
- 긴 Reference(Location) 목록 자동 줄바꿈
- 문서 상단 정보 블록(프로젝트명, 작성일자, 작성인, 리비전) 입력
- 라이트 / 다크 / 시스템 테마
- 새 버전 자동 확인 · 앱 안에서 내려받아 업데이트 (GitHub Releases)
- 설치 없이 실행되는 단일 exe(.NET 런타임 포함) 및 Inno Setup 설치 파일

<p align="center">
  <img src="docs/manual/images/02-convert-done.png" alt="변환 화면 (라이트)" width="48%">
  <img src="docs/manual/images/06-dark-convert-done.png" alt="변환 화면 (다크)" width="48%">
</p>

자세한 화면 설명은 [사용 설명서(PDF)](docs/BOM2Excel-사용설명서.pdf) 에 있습니다.

## 설치

[Releases](../../releases) 에서 `BOM2Excel-Setup-<버전>.exe` 를 내려받아 실행합니다.

- 기본은 **사용자 단위 설치**입니다. (관리자 권한 불필요, `%LOCALAPPDATA%\Programs\BOM2Excel`)
- Windows 10 / 11 (x64) 에서 동작합니다. .NET 을 따로 설치할 필요가 없습니다.
- 제거는 Windows **설정 → 앱 → 설치된 앱** 에서 합니다.

### 업데이트

프로그램을 시작할 때 GitHub 의 [최신 릴리스](../../releases/latest)를 확인해, 설치된 버전보다 높으면 **업데이트 창**이 뜹니다.

- **지금 업데이트**: 설치 파일을 내려받아(SHA-256 검증) 조용히 설치하고 프로그램을 다시 시작합니다. 설정은 유지됩니다.
- **나중에** / **이 버전 건너뛰기**: 창만 닫습니다. 상단의 **새 버전** 버튼이나 **설정 → 업데이트**에서 언제든 다시 열 수 있습니다.
- **설정 → 업데이트**에서 **업데이트 확인** 을 직접 누르거나, 시작 시 자동 확인을 끌 수 있습니다.
- 인터넷에 연결되어 있지 않아도 프로그램은 정상 동작합니다. (확인 실패는 조용히 넘어갑니다)

### "Windows의 PC 보호" (SmartScreen) 경고가 뜰 때

설치 파일에 코드 서명(디지털 서명)이 없어서, 처음 실행할 때 파란색 **"Windows의 PC 보호"** 창이 나타날 수 있습니다. 악성코드가 발견됐다는 뜻이 아니라, 서명이 없고 내려받은 사람이 아직 적은 파일에 Windows가 보이는 기본 경고입니다.

1. 창의 **추가 정보** 를 누릅니다.
2. 나타나는 **실행** 버튼을 누릅니다.

다운로드 직후 파일이 막히는 경우에는 파일을 오른쪽 클릭 → **속성** → 아래쪽 **차단 해제** 를 체크하고 확인한 뒤 실행하세요.

```powershell
Unblock-File .\BOM2Excel-Setup-<버전>.exe     # 위 "차단 해제" 와 같은 동작
```

- 설치 파일은 이 저장소의 GitHub Actions 가 소스에서 직접 빌드한 것입니다. 의심스러우면 [Actions](../../actions) 의 빌드 기록과 소스를 확인하거나, [소스에서 빌드](#소스에서-빌드) 해서 쓰세요.
- 회사 PC 등에서 정책으로 실행이 막혀 있으면 IT 관리자에게 문의하세요.

## 사용 방법

1. **변환** 화면에 `.BOM` 파일을 끌어다 놓거나 **파일 선택…** 을 누릅니다.
2. 필요하면 **문서정보** 에서 프로젝트명, 작성일자, 작성인, 리비전을 입력합니다.
   - 작성일자를 비워 두면 `.BOM` 헤더의 날짜를 사용합니다.
   - 프로젝트명을 비워 두면 파일 이름을 사용합니다. (여러 파일을 한 번에 변환하면 항상 각 파일 이름)
3. **엑셀로 변환** 을 누르면 `.xlsx` 가 생성됩니다. 기본 저장 위치는 원본 파일과 같은 폴더입니다.

**설정** 화면에서 테마, 저장 폴더, 변환 후 폴더 열기, 섹션 라벨(`SMD, DIP` 등), No 다시 매기기, 업데이트 확인을 바꿀 수 있습니다.
설정은 `%APPDATA%\BOM2Excel\settings.json` 에 저장됩니다.

화면 설명과 문제 해결은 **[사용 설명서 (PDF)](docs/BOM2Excel-사용설명서.pdf)** 를 참고하세요.

## 입력 · 출력 형식

입력은 탭으로 구분된 `.BOM` 텍스트 리포트이고, 출력은 `No | Description | Vendor | Qty | Location | Remark` 6열 표입니다.
자세한 규칙은 [docs/FORMAT.md](docs/FORMAT.md) 를 참고하세요. 예제는 [samples/example.BOM](samples/example.BOM) 입니다.

| 엑셀 열 | `.BOM` 소스 |
|---|---|
| No | `Item` (설정에서 1부터 재번호 가능) |
| Description | `Part` |
| Vendor, Remark | (`.BOM` 에 없음 — 빈칸) |
| Qty | `Quantity` |
| Location | `Reference` |

## 다른 컴퓨터에서 개발 환경 준비

새 PC에서 작업을 이어갈 때 설치할 것입니다. (Windows 10/11 x64, PowerShell 기준)

| 도구 | 용도 | 필수 | 설치 명령 |
|---|---|---|---|
| Git | 소스 내려받기·커밋 | 필수 | `winget install --id Git.Git -e` |
| .NET SDK 8 | 빌드·실행·테스트 | 필수 | `winget install --id Microsoft.DotNet.SDK.8 -e` |
| Inno Setup 6 | 설치 파일(`Setup.exe`) 생성 | 설치 파일을 만들 때 | `winget install --id JRSoftware.InnoSetup -e` |
| Microsoft Edge | 사용 설명서 PDF 생성 | 설명서를 만들 때 | Windows에 기본 포함 |
| GitHub CLI | 로그인·저장소 작업 | 선택 | `winget install --id GitHub.cli -e` |

```powershell
# 1) 도구 설치 (설치 후 PowerShell 을 새로 엽니다)
winget install --id Git.Git -e
winget install --id Microsoft.DotNet.SDK.8 -e

# 2) 소스 받기
git clone https://github.com/sglee-dev/BOM2Excel.git
cd BOM2Excel

# 3) 확인
dotnet --list-sdks                         # 8.x 가 보여야 합니다
dotnet test tests\BOM2Excel.Tests          # 테스트 통과 확인
dotnet run --project src\BOM2Excel.App     # 앱 실행
```

- NuGet 패키지(Avalonia, ClosedXML 등)는 첫 빌드 때 자동으로 내려받으므로 인터넷 연결이 필요합니다.
- Visual Studio, Excel 은 필요 없습니다. 편집기는 VS Code, Rider, Visual Studio 중 아무거나 쓰면 됩니다.
- 커밋 작성자 설정: `git config user.name "Sglee"`, `git config user.email "<GitHub noreply 이메일>"`
- `samples\private\` (실제 BOM 데이터)와 `PLAN.md` 는 Git에 올리지 않으므로 새 PC에는 없습니다. 필요하면 따로 옮기세요.
- 스크린샷 자동 캡처(`scripts\capture-screenshots.ps1`)는 화면을 실제로 조작하므로, 실행하는 동안 마우스를 만지지 마세요.

## 소스에서 빌드

```powershell
dotnet test tests\BOM2Excel.Tests          # 테스트
dotnet run --project src\BOM2Excel.App     # 실행
.\scripts\build.ps1                        # 테스트 + 단일 exe 게시
.\scripts\make-installer.ps1               # 설치 파일 생성
```

버전은 [`Directory.Build.props`](Directory.Build.props) 의 `<Version>` 한 곳에서 관리합니다.
빌드·설치 파일·아이콘 규칙은 [docs/BUILD.md](docs/BUILD.md) 에 있습니다.

## 정식 릴리스 만들기 (GitHub Actions)

설치 파일은 GitHub 에서 자동으로 만들어집니다. 내 PC에 Inno Setup 이 없어도 됩니다.

1. [`Directory.Build.props`](Directory.Build.props) 의 `<Version>` 을 올리고 [`CHANGELOG.md`](CHANGELOG.md) 를 갱신합니다.
2. 커밋하고 `main` 에 push 합니다.
   ```powershell
   git add -A
   git commit -m "Release 0.2.0"
   git push
   ```
3. 같은 버전의 태그(`v` + 버전)를 만들어 push 합니다. 태그와 `Version` 이 다르면 빌드가 실패합니다.
   ```powershell
   git tag v0.2.0
   git push origin v0.2.0
   ```
4. 저장소의 **Actions** 탭에서 *Build installer* 실행이 끝나기를 기다립니다. (약 2~3분)
5. **Releases** 에 `v0.2.0` 이 생기고, `BOM2Excel-Setup-0.2.0.exe` 가 첨부됩니다. 필요하면 릴리스 노트를 수정합니다.

- 태그 없이 `main` 에 push 하거나 Actions 탭의 **Run workflow** 를 누르면 릴리스 없이 설치 파일만 만들어지며, 실행 결과의 **Artifacts → BOM2Excel-Setup** 에서 받을 수 있습니다.
- 잘못 올린 태그는 `git tag -d v0.2.0` 과 `git push origin :refs/tags/v0.2.0` 으로 지우고, Releases 에서 해당 릴리스도 삭제한 뒤 다시 만듭니다.
- 자세한 규칙은 [docs/BUILD.md](docs/BUILD.md) 의 8-1 절에 있습니다.

## 프로젝트 구조

```
src/BOM2Excel.Core/   .BOM 파서, 모델, 엑셀 작성 (UI 비의존)
src/BOM2Excel.App/    Avalonia UI (사이드바, 드롭존, 설정 …)
tests/                xUnit 테스트
samples/              공개용 예제 .BOM
scripts/              build.ps1, make-installer.ps1
installer/            Inno Setup 스크립트
tools/IconGen/        앱 아이콘(.ico) 생성기
docs/                 BUILD, ARCHITECTURE, FORMAT
```

설계 설명은 [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) 를 참고하세요.

## 기술 스택

C# · .NET 8 · [Avalonia UI](https://avaloniaui.net) · [ClosedXML](https://github.com/ClosedXML/ClosedXML) · [Phosphor Icons](https://phosphoricons.com) · Inno Setup · xUnit

## 로드맵

- [ ] CSV / KiCad XML 등 다른 입력 형식
- [ ] Vendor 자동 채우기 규칙
- [ ] 같은 부품 합치기(그룹핑) 옵션
- [ ] 두 BOM 비교(diff)
- [ ] 한국어 설치 마법사

## 기여

[CONTRIBUTING.md](CONTRIBUTING.md) 를 참고하세요. 이슈와 풀 리퀘스트를 환영합니다.

## 라이선스

[MIT License](LICENSE) 로 배포됩니다.
사용한 서드파티 구성요소의 라이선스는 [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md) 에 있습니다.

## 면책

변환 결과는 반드시 원본 BOM 과 대조해 확인하세요. 이 소프트웨어는 어떠한 보증도 없이 "있는 그대로" 제공됩니다.
