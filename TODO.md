# TODO

권장 진행 순서: **1 → 2 → 5(SO·이벤트) → 3 → 4 → 6 → 7**

---

## 1. 게임 루프 완성
- [ ] 게임오버 판정: 보드가 가득 차고 합성 가능한 쌍이 없을 때
- [ ] 게임오버 패널 (최종 점수 / 최고 점수 / 재시작 버튼)
- [ ] `PlayerPrefs`로 최고 점수 저장
- [ ] 재시작 처리: 모든 Icon Release, GridHandler 초기화, 점수 리셋
- [ ] 보드가 가득 찬 상태에서 생성 버튼을 누르면 피드백 표시 (현재는 아무 반응 없이 return됨, `ItemSpawner.cs:21`)
- [ ] (선택) 생성 버튼 쿨다운 또는 에너지 제한
- [ ] (선택) 목표 점수 / 레벨업 연출

## 2. 게임 필(Juice) & 사운드
- [ ] DOTween 도입
- [ ] 생성 시 팝인 (0 → 1.1 → 1)
- [ ] 합성 시 펀치 스케일
- [ ] 합성 이동 Lerp를 EaseOutBack 등 이징으로 교체
- [ ] 드래그 중 합성 가능한 셀 하이라이트
- [ ] 합성 불가 위치에 드롭하면 흔들림 후 원위치 복귀
- [ ] 점수 텍스트 카운트업 애니메이션
- [ ] 플로팅 점수 텍스트 (`+8` 등)
- [ ] 최고 레벨 합성 시 카메라 쉐이크와 파티클
- [ ] AudioManager 작성
- [ ] BGM 1개
- [ ] SFX: 생성 / 합성 / 드롭 / 실패 / 점수 전환 / 게임오버
- [ ] 콤보 시스템 (짧은 시간 안에 연속 합성하면 배율 적용)

## 3. 아트 정리 및 통일
- [ ] 아이콘을 개별 투명 PNG로 다시 제작 (글로우와 검은 배경 제거, 동일한 크기와 여백)
- [ ] 한 테마의 진화형으로 레벨 구성 (예: 씨앗 → 새싹 → 꽃 → 나무)
- [ ] 레벨 수 확장 (5 → 8~10)
- [ ] 이펙트 스프라이트 시트를 균일한 그리드로 다시 제작하고 슬라이스 (`Explore.png`, `fusion.png`)
- [ ] 배경 이미지
- [ ] 보드 프레임
- [ ] 9-slice 버튼 스프라이트
- [ ] 커스텀 폰트 (한글 포함 TMP 폰트 에셋)
- [ ] 아이콘 레벨 숫자 / 배지 표시
- [ ] 무료 에셋 팩(Kenney 등)으로 UI 톤 통일 검토

## 4. UI/UX 화면 구성
- [ ] 타이틀 화면 (로고 / 시작 / 설정)
- [ ] 설정 패널 (BGM·SFX 볼륨, 진동)
- [ ] 일시정지 메뉴
- [ ] 레벨 도감 (발견한 레벨 표시, 미발견 레벨은 실루엣)
- [ ] 첫 플레이 튜토리얼 (손가락으로 드래그 유도)
- [ ] 화면 전환 페이드

## 5. 코드 구조 개선
- [ ] `ItemData` ScriptableObject (스프라이트, 점수, 레벨)
- [ ] `GameConfig` ScriptableObject (그리드 크기, 생성 임계값, 최대 레벨)
- [ ] 매직넘버 제거 (최대 레벨 `4`: `AutoMerger`, `Dragger`, `Icon` / 생성 레벨 상한 `3`: `ItemSpawner`)
- [ ] 게임 상태 머신 (Title / Playing / Paused / GameOver)
- [ ] 이벤트 기반으로 전환 (`OnScoreChanged`, `OnMerged`, `OnSpawned`). `GameManager.Instance.UiHandler.AddScore` 직접 호출 제거
- [ ] 제네릭 `Singleton<T>`로 싱글톤 보일러플레이트 통합 (GameManager, GridHandler, MergeManager, PoolingManager)
- [ ] 그리드에 `GameObject` 대신 `Icon` 저장 (`GetComponent<Icon>()` 반복 호출 제거)
- [ ] 그리드 로직(빈칸 탐색, 합성 가능 쌍 탐색, 게임오버 판정)을 순수 C# 클래스로 분리
- [ ] EditMode 테스트 작성 (test-framework 패키지 설치되어 있음)
- [ ] 폴더 정리: `Scripts/Core`, `Scripts/UI`, `Scripts/Effects`
- [ ] `Assets/_Recovery/` 삭제 (크래시 복구 씬)
- [ ] 사용하지 않는 `Mover.cs` 삭제
- [ ] 사용하지 않는 `TextMesh Pro/Examples & Extras` 삭제
- [ ] 사용하지 않는 패키지 정리 (visualscripting, multiplayer.center, collab-proxy 등)

## 6. 메타 요소 (여유가 있을 때)
- [ ] 보드 상태 JSON 저장 / 이어하기
- [ ] 특수 아이템: 폭탄 (주변 제거)
- [ ] 특수 아이템: 와일드카드 (모든 레벨과 합성 가능)
- [ ] 일일 미션
- [ ] 업적
- [ ] 리더보드 (WebGL이므로 간단한 백엔드 필요)

## 7. 포트폴리오 마감
- [ ] README에 플레이 GIF와 스크린샷 추가
- [ ] README에 아키텍처 다이어그램 추가
- [ ] 기술적 의사결정 정리 (오브젝트 풀, 해상도 대응, 입력 처리 등)
- [ ] GitHub Actions(GameCI)로 WebGL 자동 빌드 및 배포 (수동으로 빌드 결과물을 커밋하는 방식 대체)
