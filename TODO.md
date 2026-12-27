# TODO

예전에 만든 머지 게임을 다시 만드는 **데모 포트폴리오**다. 오래 플레이할 게임이 아니라, 짧게 보여줄 핵심 두 가지에 집중한다.

1. 컨셉마다 완전히 달라지는 디자인 (아이템, 바닥 타일, 배경까지)
2. 목표 타일을 채우고 collect 하는 루프와 연출

새로 필요한 이미지의 생성 프롬프트는 [IMAGE_PROMPTS.md](IMAGE_PROMPTS.md)에 있다.

---

## 1. 목표 타일 (핵심 루프)

- [x] 목표 데이터 정의: 목표 타일 1~5개, 각 타일의 보드 위치와 요구 레벨 (`GoalSpec`, `ConceptData.goals`)
- [x] 목표 타일을 보드 빈 칸에 표시. 요구 아이템 실루엣과 레벨 표기 (`GoalView`)
- [x] 목표 타일 칸에는 일반 아이템을 놓거나 생성하지 않음 (`Board.Block`, EditMode 테스트)
- [x] 요구 레벨 아이템이 합성이나 생성으로 보드에 나타나면 해당 목표 타일로 빨려 들어가고 원래 칸은 비움 (같은 레벨 목표가 여럿이면 가장 가까운 칸)
- [ ] (대안) 빨려 들어가는 연출이 어색하면 자동 흡수 대신 직접 드래그 방식으로 변경 → 보류
- [x] 채워진 목표 타일에 체크 표시와 **Collect** 버튼 표시 (지금은 코드 생성 임시 스프라이트)
- [x] Collect: chip 여러 개가 터져 나와 chip 카운터로 빨려 들어가고, 카운터가 카운트업 (카운터 위치는 보류 참고)
- [x] 모든 목표를 collect 하면 다음 컨셉으로 자동 전환
- [x] 목표 판정 로직을 `Mergit.Logic`에 두고 EditMode 테스트 (`GoalTracker`, 7개)

## 1-1. 타임어택과 점수를 목표 수집으로 대체

- [x] `GameTimer`, 타임오버 게임오버 패널, 최고 점수 저장 제거
- [x] 점수 표시(`UIHandler`)를 chip 카운터로 대체. `GameManager.Chips` / `ChipsChanged`
- [x] 점수에 기대던 기능 정리: 콤보, 플로팅 점수, 더블클릭 점수 전환 제거. 생성 레벨은 컨셉별 고정값(`spawnLevel`)
- [x] `GameState.GameOver`를 `Cleared`로 교체하고 상태 머신 테스트 갱신

## 2. 컨셉 시스템

- [x] `ConceptData` ScriptableObject: 이름, 레벨별 아이템 스프라이트, 바닥 타일, 배경, 목표 타일, 보드 프레임, 대표 색상, 생성 레벨, 목표 목록
- [x] 컨셉 적용: 아이템 스프라이트(`Icon.iconSprites` 하드코딩 제거), 바닥 타일, 배경, 목표 타일, 보드 프레임. 비어 있는 이미지는 숨기거나 대표 색상으로 대체
- [x] 컨셉별 목표 구성 (golden_tree 1개, mimic 3개, teacup_ghost 5개. 값은 임시, 보류 참고)
- [ ] 컨셉 3종 완성: 배경, 바닥, 목표 타일, 프레임 이미지 → 보류 (아트)
- [x] 목표를 모두 collect 하면 다음 컨셉으로 자동 전환: 페이드, 보드 비우기, 새 컨셉 적용, 새 목표 배치. chip 수는 유지
- [x] 마지막 컨셉 다음은 첫 컨셉으로 순환

## 3. 아트·사운드 에셋 → 전부 보류

- [ ] 컨셉별 배경, 바닥 타일, 목표 타일, 보드 프레임 (3종 x 4장)
- [ ] 공통: chip 아이콘, chip 카운터 패널, 체크 표시, Collect 버튼, 9-slice 버튼
- [ ] 한글 포함 TMP 폰트
- [ ] BGM 1개 (`Assets/Resources/Audio/bgm`으로 넣으면 자동 재생)
- [ ] SFX 추가: 목표로 빨려 들어감, collect, chip 도착

## 4. 데모 화면 → 보류

- [ ] 타이틀 화면 정리 (로고, 시작 버튼)
- [ ] (선택) 첫 플레이 드래그 유도 (손가락 애니메이션)

## 5. 포트폴리오 마감

- [ ] README에 플레이 GIF와 스크린샷 → 보류
- [x] README 구조 다이어그램과 기술적 의사결정에 목표 타일, 컨셉 시스템 반영
- [ ] GameCI로 WebGL 빌드와 Pages 배포 → 보류

---

## 보류 (확인 필요)

- **컨셉 아트 지정**: 작업 중인 `Assets/Sprites/golden_tree_bg.png`, `golden_tree_floor.png`, `golden_tree_goal.png`는 건드리지 않았다. 에디터가 임포트한 뒤 `Resources/Concepts/1_golden_tree.asset`의 Background / Floor / Goal Tile에 지정하면 바로 반영된다. 이미지 제작 자체가 디자인 판단이라 나머지 아트, 폰트, BGM, SFX도 보류
- **chip 카운터 위치**: 요구사항은 우상단인데 카운터는 아직 상단 중앙이다. Canvas 레이아웃과 버튼 영역 배치를 에디터에서 보고 정해야 함. chip은 카운터의 현재 위치로 날아가므로 옮기기만 하면 된다
- **흡수 vs 드래그**: 자동 흡수로 구현했다. 연출이 어색한지는 직접 봐야 판단 가능
- **임시 기획 값**: 컨셉별 목표 칸과 요구 레벨, 생성 레벨 Lv.1 고정, 보상 `(레벨 + 1) x 10` chip, collect 효과음은 합성음 재사용, 클리어 효과음은 기존 게임오버음(`clear.wav`로 이름만 변경). `Resources/Concepts/*.asset`과 `GoalManager` 상수에서 조정
- **타이틀 화면, 손가락 튜토리얼**: 시각 디자인 판단
- **README GIF / 스크린샷**: headless 브라우저에서 URP WebGL이 렌더링되지 않음. 실제 브라우저에서 캡처 필요
- **GameCI 배포**: push 토큰에 `workflow` 권한 추가, Unity 라이선스 secrets 3개, Pages Source 변경이 필요 (초안 `ci/webgl.yml`)

---

## 완료 (이전)

- **게임 필**: DOTween, 생성 팝인, 합성 펀치와 EaseOutBack 이동, 드래그 중 합성 대상 하이라이트, 드롭 실패 흔들림, 카운트업, 최고 레벨 카메라 쉐이크와 파티클, 화면 전환 페이드
- **사운드**: `AudioManager`, SFX 5종 (생성, 합성, 드롭, 실패, 클리어)
- **아트**: 74x74 개별 투명 PNG 아이콘, 컨셉 3종 x 5레벨 아이템, 레벨 배지
- **코드 구조**: `Board<T>`, `GoalTracker`, `GameStateMachine` 순수 C# 분리 (`Mergit.Logic`), `Merged` / `Spawned` / `ChipsChanged` 이벤트, `Singleton<T>`, `GameConfig` / `ConceptData` ScriptableObject, EditMode 테스트 34개, PlayMode 스모크 테스트 1개 (목표 채우기 → collect → 컨셉 전환)

## 제외 (데모 범위 밖)

- 생성 쿨다운 / 에너지 제한, 레벨업 연출: 목표 타일 루프로 대체
- 타임어택(120초)과 점수: 목표 수집으로 대체
- 레벨 수 확장 (5 → 8~10): 컨셉 수를 늘리는 쪽으로 대체
- 스테이지 선택 / 잠금 해금: 데모에 진행 구조가 필요 없음
- 설정 패널, 일시정지 메뉴, 레벨 도감: 데모에 불필요 (`GameState.Paused`는 코드에 남아 있음)
- 특수 아이템, 일일 미션, 업적, 리더보드, 보드 저장 / 이어하기: 장기 플레이용 요소
- 무료 에셋 팩으로 UI 톤 통일: 컨셉별 전용 아트로 대체

## 참고

- 이번 자동 진행분은 EditMode 34개, PlayMode 1개로 검증했다. 화면 연출(흡수, 체크, chip 버스트, 페이드)은 에디터 플레이로 확인 필요
- 에디터가 열린 상태에서 `mainScene.unity`를 직접 수정했다. 에디터로 돌아가면 다시 로드할지 묻는다. 다시 로드를 선택할 것
