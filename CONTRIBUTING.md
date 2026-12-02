# 기여 가이드

BOM2Excel 에 관심 가져 주셔서 감사합니다.

## 개발 환경
- Windows 10/11, [.NET SDK 8](https://dotnet.microsoft.com/download)
- 설치 파일까지 만들려면 [Inno Setup 6](https://jrsoftware.org/isinfo.php)
- 빌드·실행 명령과 규칙은 [docs/BUILD.md](docs/BUILD.md), 구조는 [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) 참고

```powershell
dotnet test tests\BOM2Excel.Tests
dotnet run --project src\BOM2Excel.App
```

## 변경 절차
1. 이슈로 먼저 논의합니다. (버그 재현 방법, 원하는 동작)
2. 브랜치를 만들어 작업합니다.
3. **테스트를 추가하거나 갱신**하고 `dotnet test` 가 통과하는지 확인합니다.
4. UI 를 바꿨다면 라이트·다크 테마를 모두 확인하고 스크린샷을 PR 에 첨부합니다.
5. 사용자에게 보이는 변경은 [CHANGELOG.md](CHANGELOG.md) 의 `Unreleased` 에 적습니다.
6. 풀 리퀘스트를 엽니다.

## 코딩 규칙
- 변환 로직(`BOM2Excel.Core`)은 UI 에 의존하지 않습니다. UI 코드는 `BOM2Excel.App` 에만 둡니다.
- 새 입력 형식은 파서를 추가하는 방식으로 확장합니다. (`Parsers/`)
- `.ps1` 스크립트는 **UTF-8 BOM** 으로 저장합니다. (Windows PowerShell 5.1 에서 한글이 깨지지 않도록)
- 아이콘은 Phosphor **Duotone** 만 사용합니다. 추가 절차는 [docs/BUILD.md](docs/BUILD.md) 의 "아이콘 추가 규칙" 참고.
- 버전은 `Directory.Build.props` 한 곳에서만 올립니다.

## 샘플 데이터 주의 ⚠️
**실제 프로젝트의 BOM·엑셀 파일을 저장소에 올리지 마세요.** 부품 정보와 프로젝트명이 영업 기밀일 수 있습니다.
- 테스트와 문서에는 `samples/example.BOM` 처럼 **합성(예시) 데이터**만 사용합니다.
- 실제 파일은 `samples/private/` 에 두면 Git 에서 제외됩니다.

## 라이선스
기여한 코드는 프로젝트와 같은 [MIT License](LICENSE) 로 배포됩니다.
