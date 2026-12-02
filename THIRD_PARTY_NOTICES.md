# 서드파티 라이선스 고지

BOM2Excel 은 아래 오픈소스 구성요소를 사용합니다. 배포되는 `BOM2Excel.exe` 에는 .NET 런타임과 아래 라이브러리가 포함됩니다.
(이 목록은 `dotnet list package --include-transitive` 결과와 각 패키지의 공개 라이선스 정보를 기준으로 작성했습니다. 의존성을 바꾸면 함께 갱신하세요.)

## 런타임 · 라이브러리

| 구성요소 | 버전 | 용도 | 라이선스 |
|---|---|---|---|
| [.NET Runtime](https://github.com/dotnet/runtime) | 8.x | 실행 환경 (self-contained 로 포함) | MIT |
| [Avalonia](https://github.com/AvaloniaUI/Avalonia) (+ Desktop, Themes.Fluent, Skia, Win32 등) | 11.2.3 | UI 프레임워크 | MIT |
| [SkiaSharp](https://github.com/mono/SkiaSharp) / HarfBuzzSharp | 2.88.9 / 7.3.0.3 | 2D 렌더링, 글자 모양 | MIT |
| [ANGLE](https://chromium.googlesource.com/angle/angle) (`Avalonia.Angle.Windows.Natives`) | 2.1.x | Windows 그래픽 백엔드 | BSD-3-Clause |
| [MicroCom.Runtime](https://github.com/kekekeks/MicroCom) | 0.11.0 | Avalonia 내부 COM 연동 | MIT |
| [Tmds.DBus.Protocol](https://github.com/tmds/Tmds.DBus) | 0.20.0 | Avalonia (Linux 전용 경로) | MIT |
| [ClosedXML](https://github.com/ClosedXML/ClosedXML) | 0.104.2 | 엑셀(.xlsx) 생성 | MIT |
| [ClosedXML.Parser](https://github.com/ClosedXML/ClosedXML.Parser) | 1.2.0 | ClosedXML 수식 파서 | MIT |
| [DocumentFormat.OpenXml](https://github.com/dotnet/Open-XML-SDK) | 3.1.1 | Open XML 읽기/쓰기 | MIT |
| [ExcelNumberFormat](https://github.com/andersnm/ExcelNumberFormat) | 1.1.0 | 엑셀 숫자 서식 | MIT |
| [RBush](https://github.com/viceroypenguin/RBush) | 4.0.0 | ClosedXML 내부 공간 인덱스 | MIT |
| [SixLabors.Fonts](https://github.com/SixLabors/Fonts) | 1.0.0 | ClosedXML 글꼴 측정 | Apache-2.0 |
| System.IO.Packaging, System.IO.Pipelines | 8.0.x | Microsoft 확장 라이브러리 | MIT |

## 디자인 에셋

| 구성요소 | 용도 | 라이선스 |
|---|---|---|
| [Phosphor Icons](https://phosphoricons.com) (Duotone) | 앱 UI 아이콘 및 앱 아이콘 도형 (`PhosphorData.cs`, `tools/IconGen`) | MIT — Copyright (c) 2020 Phosphor Icons |

## 빌드 · 배포 도구 (결과물에 소스가 포함되지 않음)

| 도구 | 용도 | 라이선스 |
|---|---|---|
| [.NET SDK](https://dotnet.microsoft.com) | 빌드 | MIT |
| [Inno Setup](https://jrsoftware.org/isinfo.php) | 설치 파일(`Setup.exe`) 생성 | Inno Setup License (무료, 생성한 설치 프로그램의 배포 허용) |
| xUnit, Microsoft.NET.Test.Sdk | 테스트 | Apache-2.0 / MIT |

## MIT 라이선스 표준 문구

위 표에서 MIT 로 표기된 구성요소는 각 저작권자가 아래 조건으로 배포합니다.

> Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the "Software"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:
>
> The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.
>
> THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.

각 구성요소의 전체 저작권 표기와 라이선스 원문은 위 링크의 저장소(또는 NuGet 패키지)에서 확인할 수 있습니다.
Apache-2.0 및 BSD-3-Clause 원문도 해당 저장소의 `LICENSE` 파일을 참고하세요.
