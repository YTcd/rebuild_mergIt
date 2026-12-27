# TODO

권장 진행 순서: **1 → 2 → 5(SO·이벤트) → 3 → 4 → 6 → 7**

---

## 1. 게임 루프 완성
- [x] ~~게임오버 판정: 보드가 가득 차고 합성 가능한 쌍이 없을 때~~ (해당 없음: 현재 규칙상 발생 불가, 타임어택 종료가 게임오버 역할)
- [x] 게임오버 패널 (최종 점수 / 최고 점수 / 재시작 버튼)
- [x] `PlayerPrefs`로 최고 점수 저장
- [x] 재시작 처리: 모든 Icon Release, GridHandler 초기화, 점수 리셋 (씬 리로드로 처리)
- [x] 보드가 가득 찬 상태에서 생성 버튼을 누르면 피드백 표시 (버튼 흔들림)
- [ ] (선택) 생성 버튼 쿨다운 또는 에너지 제한
- [ ] (선택) 목표 점수 / 레벨업 연출

## 2. 게임 필(Juice) & 사운드
- [x] DOTween 도입 (1.3.045, `Assets/Plugins/Demigiant`)
- [x] 생성 시 팝인 (0 → 1.1 → 1)
- [x] 합성 시 펀치 스케일
- [x] 합성 이동 Lerp를 EaseOutBack 등 이징으로 교체
- [x] 드래그 중 합성 가능한 셀 하이라이트 (대상 아이콘 색 강조)
- [x] 합성 불가 위치에 드롭하면 흔들림 후 원위치 복귀
- [x] 점수 텍스트 카운트업 애니메이션
- [x] 플로팅 점수 텍스트 (`+8` 등)
- [x] 최고 레벨 합성 시 카메라 쉐이크와 파티클 (스프라이트 조각 버스트)
- [x] AudioManager 작성 (`Resources/Audio`에서 이름으로 로드)
- [ ] BGM 1개 (`Assets/Resources/Audio/bgm`으로 넣으면 자동 재생)
- [x] SFX: 생성 / 합성 / 드롭 / 실패 / 점수 전환 / 게임오버 (합성음, 추후 교체 권장)
- [x] 콤보 시스템 (2초 안에 연속 합성 시 콤보 수만큼 배율, 최대 x5)

## 3. 아트 정리 및 통일
- [x] 아이콘을 개별 투명 PNG로 다시 제작 (글로우와 검은 배경 제거, 동일한 크기와 여백) (74x74 개별 PNG, Single 스프라이트로 임포트)
- [x] 한 테마의 진화형으로 레벨 구성 (예: 씨앗 → 새싹 → 꽃 → 나무) (`golden_tree_01~05` 적용)
- [ ] 레벨 수 확장 (5 → 8~10)
- [ ] 배경 이미지
- [ ] 보드 프레임
- [ ] 9-slice 버튼 스프라이트
- [ ] 커스텀 폰트 (한글 포함 TMP 폰트 에셋)
- [x] 아이콘 레벨 숫자 / 배지 표시 (`Icon`에서 TMP 자식 생성, 셀 오른쪽 아래)
- [ ] 무료 에셋 팩(Kenney 등)으로 UI 톤 통일 검토

## 3-1. 컨셉별 아이템 & 스테이지
- [ ] 이미지 기반으로 컨셉(테마)별 아이템 세트 구성 (현재 `golden_tree` / `mimic` / `teacup_ghost` 각 5레벨)
- [ ] 컨셉 데이터를 ScriptableObject로 정의 (컨셉 이름, 레벨별 스프라이트, 점수) — 5번 `ItemData`와 연계
- [ ] 스테이지 데이터 정의 (사용 컨셉, 제한 시간, 목표 점수, 생성 레벨 임계값)
- [ ] 스테이지 시작 시 해당 컨셉 스프라이트를 `Icon`에 적용 (현재 `Icon.iconSprites` 하드코딩 대체)
- [ ] 스테이지 클리어 조건 및 다음 스테이지 진행
- [ ] 스테이지 선택 화면 (잠금 / 해금, 스테이지별 최고 점수)

## 4. UI/UX 화면 구성
- [ ] 타이틀 화면 (로고 / 시작 / 설정)
- [ ] 설정 패널 (BGM·SFX 볼륨, 진동)
- [ ] 일시정지 메뉴
- [ ] 레벨 도감 (발견한 레벨 표시, 미발견 레벨은 실루엣)
- [ ] 첫 플레이 튜토리얼 (손가락으로 드래그 유도)
- [x] 화면 전환 페이드 (`ScreenFader`, 재시작 시 적용. 에디터에서 눈으로 확인 필요)

## 5. 코드 구조 개선
- [ ] `ItemData` ScriptableObject (스프라이트, 점수, 레벨)
- [x] `GameConfig` ScriptableObject (그리드 크기, 생성 임계값, 최대 레벨) (`Resources/GameConfig.asset`, `GameConfig.Current`)
- [x] 매직넘버 제거 (최대 레벨 `4`: `AutoMerger`, `Dragger`, `Icon` / 생성 레벨 상한 `3`: `ItemSpawner`) (`GameManager.MaxLevel` / `MaxSpawnLevel`, `Icon.IsMaxLevel`)
- [x] 게임 상태 머신 (Title / Playing / Paused / GameOver) (`GameStateMachine`, 허용 전이만 수행. Paused는 상태만 있고 UI는 4번 일시정지 메뉴에서)
- [x] 이벤트 기반으로 전환 (`OnScoreChanged`, `OnMerged`, `OnSpawned`). `GameManager.Instance.UiHandler.AddScore` 직접 호출 제거 (`ScoreChanged`, `Merged` 적용. `OnSpawned`는 구독자가 없어 보류)
- [x] 제네릭 `Singleton<T>`로 싱글톤 보일러플레이트 통합 (GameManager, GridHandler, MergeManager, PoolingManager) (AudioManager 포함)
- [x] 그리드에 `GameObject` 대신 `Icon` 저장 (`GetComponent<Icon>()` 반복 호출 제거)
- [x] 그리드 로직(빈칸 탐색, 합성 가능 쌍 탐색, 게임오버 판정)을 순수 C# 클래스로 분리 (`Board<T>`, `Mergit.Logic` 어셈블리. 게임오버 판정은 현재 규칙상 발생하지 않아 제외)
- [x] EditMode 테스트 작성 (test-framework 패키지 설치되어 있음) (`Assets/Tests/EditMode`, 19개)
- [x] 폴더 정리: `Scripts/Core`, `Scripts/UI`, `Scripts/Effects`
- [x] `Assets/_Recovery/` 삭제 (크래시 복구 씬)
- [x] 사용하지 않는 `Mover.cs` 삭제
- [x] 사용하지 않는 `TextMesh Pro/Examples & Extras` 삭제
- [x] 사용하지 않는 패키지 정리 (visualscripting, multiplayer.center, collab-proxy 등) (명시된 3개만 제거)

## 6. 메타 요소 (여유가 있을 때)
- [x] ~~보드 상태 JSON 저장 / 이어하기~~ (불필요)
- [ ] 특수 아이템: 폭탄 (주변 제거)
- [ ] 특수 아이템: 와일드카드 (모든 레벨과 합성 가능)
- [ ] 일일 미션
- [ ] 업적
- [ ] 리더보드 (WebGL이므로 간단한 백엔드 필요)

## 7. 포트폴리오 마감
- [ ] README에 플레이 GIF와 스크린샷 추가
- [x] README에 아키텍처 다이어그램 추가 (mermaid)
- [x] 기술적 의사결정 정리 (오브젝트 풀, 해상도 대응, 입력 처리 등) (README)
- [ ] GitHub Actions(GameCI)로 WebGL 자동 빌드 및 배포 (수동으로 빌드 결과물을 커밋하는 방식 대체) (초안: `.github/workflows/webgl.yml`, 미실행)

---

## 보류 (확인 필요)

자동 진행(2026-12-27)에서 건너뛴 항목과 이유. 위 체크리스트의 미완료 항목과 같다.

### 기획·디자인 결정이 필요
- 1번 생성 쿨다운 / 에너지 제한, 목표 점수 / 레벨업 연출: 규칙과 수치를 정해야 함
- 3-1번 전체 (컨셉 세트, 컨셉·스테이지 데이터, 클리어 조건, 스테이지 선택): 스테이지 규칙과 진행 구조를 정해야 함
- 5번 `ItemData` ScriptableObject: 3-1번 컨셉 데이터 구조(컨셉이 레벨별 아이템을 갖는 형태)와 함께 정해야 함. 에셋 생성과 인스펙터 연결도 에디터 작업
- 5번 `OnSpawned` 이벤트: 지금은 구독할 곳이 없음. 튜토리얼이나 미션을 만들 때 추가
- 6번 특수 아이템, 일일 미션, 업적: 규칙 설계 필요

### 아트·사운드 에셋이 필요
- 2번 BGM: `Assets/Resources/Audio/bgm` 클립만 넣으면 재생됨
- 3번 레벨 수 확장, 배경, 보드 프레임, 9-slice 버튼, 한글 TMP 폰트, UI 톤 통일

### 씬 UI 배치가 필요 (에디터에서 레이아웃 확인)
- 4번 타이틀, 설정, 일시정지, 도감, 튜토리얼. 일시정지는 `GameManager.ChangeState(GameState.Paused)`가 이미 동작함

### 외부 설정이 필요
- 6번 리더보드: 백엔드 선택
- 7번 GameCI: 워크플로 초안 작성됨(수동 실행 전용). Unity 라이선스 secrets 3개 등록, Pages Source를 GitHub Actions로 변경, 첫 실행 확인 후 `docs/` 커밋 방식 정리 필요

### 이 환경에서 만들 수 없음
- 7번 플레이 GIF와 스크린샷: headless 브라우저의 GPU가 URP 셰이더를 지원하지 않아 화면이 그려지지 않음. 실제 브라우저에서 캡처 필요

### 참고
- 씬의 `GameManager`에 삭제된 필드(`UiHandler`, `Timer`)의 직렬화 값이 남아 있음. 동작에는 영향 없고 씬을 한 번 저장하면 정리됨
- 에디터에서 동작 확인 필요: 이번 변경은 컴파일과 EditMode 테스트로만 검증함 (플레이 테스트는 하지 않음)
