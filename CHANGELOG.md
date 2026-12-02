# 변경 이력

형식은 [Keep a Changelog](https://keepachangelog.com/ko/1.1.0/) 를 따르고, 버전은 [SemVer](https://semver.org/lang/ko/) 를 사용합니다.

## [Unreleased]

## [0.3.0] - 2026-12-02
### 추가
- 업데이트 확인: 시작할 때 GitHub 최신 릴리스를 확인해 새 버전이 있으면 업데이트 창 표시, 내려받기(SHA-256 검증)와 자동 설치·재시작
- 설정 > 업데이트: 현재 버전, 시작 시 자동 확인 켜기/끄기, 수동 확인
- 설치 파일: `/RELAUNCH=1` 로 조용히 설치하면 끝난 뒤 프로그램을 자동으로 다시 시작

### 변경
- 창 제목 표시줄 아이콘과 겹치던 사이드바 상단 로고 제거

## [0.2.2] - 2026-12-02
### 변경
- 앱 아이콘을 문서(.BOM) → 표(엑셀) 모양으로 교체 (앱 내 로고도 동일하게 변경)
- 라이트/다크 전환 아이콘을 상단 바에서 설정 화면(테마 줄)으로 이동
- 사용 설명서의 화면과 설명을 위 변경에 맞게 갱신

## [0.2.1] - 2026-12-02
### 변경
- GitHub Actions 워크플로의 액션을 Node 24 기반 버전으로 올림 (Node.js 20 폐기 경고 제거)
- 릴리스 노트를 CHANGELOG 의 해당 버전 항목에서 자동으로 만들도록 개선

## [0.2.0] - 2026-12-02
### 추가
- GitHub Actions 로 설치 파일 빌드 및 GitHub Release 자동 생성 (`v*` 태그)
- 사용 설명서(PDF), 새 PC 개발 환경 준비 안내, 릴리스 절차 문서

## [0.1.0] - 2026-12-02
### 추가
- 탭 구분 `.BOM` 리포트 파서 (헤더 행 탐지, 구분선·페이지 반복 헤더 무시, UTF-8/CP949 자동 판별)
- 엑셀(`.xlsx`) 출력: 상단 정보 블록, `No / Description / Vendor / Qty / Location / Remark` 표, NC 행 노란색 강조, Location 자동 줄바꿈
- Avalonia UI: 사이드바, 파일 드롭존, 문서정보 / 설정 / 정보 화면, 라이트·다크 테마
- Phosphor Duotone 아이콘, 앱 아이콘
- 단일 exe 게시 스크립트와 Inno Setup 설치 파일 생성
- 명령줄 인수로 받은 파일을 시작 시 목록에 추가 (exe/바로가기 위에 파일 끌어놓기)
- 사용 설명서(PDF)와 제작 스크립트(스크린샷 캡처, PDF 생성)
- 문서: README, BUILD, ARCHITECTURE, FORMAT, LICENSE(MIT), THIRD_PARTY_NOTICES

[Unreleased]: ../../compare/v0.1.0...HEAD
[0.1.0]: ../../releases/tag/v0.1.0
