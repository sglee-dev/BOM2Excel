# 변경 이력

형식은 [Keep a Changelog](https://keepachangelog.com/ko/1.1.0/) 를 따르고, 버전은 [SemVer](https://semver.org/lang/ko/) 를 사용합니다.

## [Unreleased]

## [0.1.0] - 2026-12-02
### 추가
- 탭 구분 `.BOM` 리포트 파서 (헤더 행 탐지, 구분선·페이지 반복 헤더 무시, UTF-8/CP949 자동 판별)
- 엑셀(`.xlsx`) 출력: 상단 정보 블록, `No / Description / Vendor / Qty / Location / Remark` 표, NC 행 노란색 강조, Location 자동 줄바꿈
- Avalonia UI: 사이드바, 파일 드롭존, 문서정보 / 설정 / 정보 화면, 라이트·다크 테마 (전환 아이콘은 설정 화면)
- Phosphor Duotone 아이콘, 앱 아이콘(문서 → 표)
- 명령줄 인수로 받은 파일을 시작 시 목록에 추가 (exe/바로가기 위에 파일 끌어놓기)
- 업데이트 확인: 시작할 때 GitHub 최신 릴리스를 확인해 새 버전이 있으면 업데이트 창 표시, 내려받기(SHA-256 검증)와 자동 설치·재시작
- 설정 > 업데이트: 현재 버전, 시작 시 자동 확인 켜기/끄기, 수동 확인
- 단일 exe 게시 스크립트와 Inno Setup 설치 파일 생성 (`/RELAUNCH=1` 로 조용히 설치하면 끝난 뒤 자동 재시작)
- GitHub Actions: 설치 파일 빌드, `v*` 태그 push 시 GitHub Release 자동 생성
- 사용 설명서(PDF)와 제작 스크립트(스크린샷 캡처, PDF 생성)
- 문서: README, BUILD, ARCHITECTURE, FORMAT, LICENSE(MIT), THIRD_PARTY_NOTICES

[Unreleased]: ../../compare/v0.1.0...HEAD
[0.1.0]: ../../releases/tag/v0.1.0
