# rebuild_mergit

예전에 만든 머지 게임을 다시 만든 Unity 2D 데모. 9x9 보드에서 같은 레벨 아이템을 합쳐 목표 타일을 채운다.

- 버튼으로 빈 칸에 아이템 생성, 드래그 또는 Auto Merge 버튼으로 같은 레벨 아이템 합성
- 보드 위 목표 타일(1~5개)이 요구하는 레벨의 아이템이 나오면 목표로 빨려 들어가고, **Collect**를 누르면 chip이 카운터로 날아간다
- 목표를 모두 collect 하면 다음 컨셉으로 넘어간다. 컨셉마다 아이템, 바닥, 배경, 목표 타일이 바뀐다
- 해상도와 화면 비율에 맞춰 보드와 UI 자동 배치

Unity 6000.2.12f1

### [Play on Web](https://ytcd.github.io/rebuild_mergIt/)

---

## 구조

```mermaid
flowchart LR
	subgraph Input
		DIH[DraggerInputHandler] --> DR[Dragger]
		DIH --> CB[CollectButton]
	end
	subgraph Core
		GM[GameManager<br/>상태, chip, 컨셉, 화면 맞춤]
		CD[(ConceptData)]
		GL[GoalManager]
		GV[GoalView]
		GH[GridHandler]
		B["Board#lt;Icon#gt;<br/>(Mergit.Logic)"]
		GTR["GoalTracker<br/>(Mergit.Logic)"]
		SM["GameStateMachine<br/>(Mergit.Logic)"]
		MM[MergeManager]
		IS[ItemSpawner]
		AM[AutoMerger]
		IC[Icon]
	end
	subgraph UI
		UH[UIHandler<br/>chip 카운터]
		SS[StartScreen]
	end

	DR --> IC
	IC -- 드롭 판정 --> B
	IC -- 합성 요청 --> MM
	AM -- 합성 쌍 탐색 --> B
	AM --> MM
	IS -- 빈칸 수집 --> B
	GH --> B
	GM --> SM
	GM --> CD
	GM -- 컨셉 시작 --> GL
	MM -. Merged 이벤트 .-> GL
	IS -. Spawned 이벤트 .-> GL
	GL --> GTR
	GL -- 목표 칸 막기 --> B
	GL --> GV
	CB -- Collect --> GL
	GL -- chip 보상 --> GM
	GM -. ChipsChanged 이벤트 .-> UH
	SS -- Playing --> GM
```

| 폴더 | 내용 |
| --- | --- |
| `Assets/Scripts/Core` | 게임 진행, 컨셉, 목표, 보드, 합성, 생성, 입력, 오브젝트 풀 |
| `Assets/Scripts/Core/Logic` | `Board<T>`, `GoalTracker`, `GameStateMachine`. Unity 컴포넌트에 의존하지 않는 별도 어셈블리 `Mergit.Logic` |
| `Assets/Scripts/UI` | chip 카운터, 시작 화면 |
| `Assets/Scripts/Effects` | chip 버스트, 플로팅 텍스트, 파티클, 화면 페이드, 임시 코드 생성 스프라이트 |
| `Assets/Resources` | `GameConfig`(보드 규칙과 컨셉 순서), `Concepts/`(컨셉 데이터 3종) |
| `Assets/Tests/EditMode` | `Mergit.Logic` 단위 테스트, 설정 에셋 검증, 씬 참조 검사 |
| `Assets/Tests/PlayMode` | 실제 씬에서 목표 채우기, collect, 컨셉 전환까지 돌리는 스모크 테스트 |

## 기술적 의사결정

### 규칙을 순수 C# 클래스로 분리

보드 규칙은 `Board<T>`, 목표 진행은 `GoalTracker`, 게임 진행 상태는 `GameStateMachine`에 있다. 셋 다 `MonoBehaviour`가 아니고 별도 어셈블리 `Mergit.Logic`에 있어서, 씬 없이 EditMode 테스트로 규칙을 검증한다. 게임 코드의 `Icon`은 `IMergeable`(`Level`, `IsBusy`)을 구현해 `Board<Icon>`으로 쓴다. `Board`를 제네릭으로 만든 이유는 어셈블리 방향 때문이다. `Assembly-CSharp`는 `Mergit.Logic`을 참조할 수 있지만 반대 방향은 불가능하다.

합성 규칙은 `Board.CanMerge` 한 곳에 있다. 드래그 하이라이트, 드롭 판정, Auto Merge가 모두 같은 규칙을 쓴다.

### 목표 타일

컨셉이 시작되면 `GoalManager`가 목표 칸을 `Board.Block`으로 막는다. 막힌 칸에는 아이템을 생성하거나 놓을 수 없다. `MergeManager.Merged`와 `ItemSpawner.Spawned` 이벤트를 받아, 요구 레벨과 같은 아이템이 나오면 `GoalTracker.TryClaim`이 가장 가까운 대기 목표를 고른다. 아이템은 그 목표로 빨려 들어가고 원래 칸은 빈다. 목표 상태는 `Waiting` → `Filled` → `Collected` 순서로만 바뀐다.

Collect 보상은 `(레벨 + 1) × 10` chip이다. `ChipBurst`가 chip 8개를 흩뿌린 뒤 카운터로 날리고, 하나가 도착할 때마다 몫을 더한다.

### 컨셉 데이터

컨셉 하나는 `ConceptData` 에셋 하나다. 레벨별 아이템 스프라이트, 바닥, 배경, 목표 타일, 보드 프레임, 대표 색상, 생성 레벨, 목표 목록을 갖는다. 데모 순서는 `GameConfig.concepts` 배열이 정한다. 목표를 모두 collect 하면 페이드 중에 보드를 비우고 다음 컨셉을 적용한다. 마지막 다음은 첫 컨셉이다. 배경, 목표 타일, 프레임이 비어 있으면 숨기거나 바닥 타일에 대표 색상을 입혀 대신 쓴다.

EditMode 테스트가 컨셉 에셋을 검사한다. 레벨마다 스프라이트가 있는지, 목표가 1~5개인지, 목표 칸이 보드 안이고 겹치지 않는지 확인한다.

### 상태 머신과 이벤트

상태는 `Title`, `Playing`, `Paused`, `Cleared`이고 `GameStateMachine`은 허용된 전이만 수행한다. 입력, 생성, Auto Merge, 목표 흡수는 `GameManager.IsPlaying`만 확인한다.

chip 수는 `GameManager`가 소유하고 `ChipsChanged` 이벤트로 알린다. `UIHandler`는 이 이벤트를 구독해 카운트업 연출만 담당한다. 합성 코드와 목표 코드가 UI를 직접 호출하지 않는다.

### 오브젝트 풀

아이콘과 플로팅 텍스트는 생성과 파괴가 잦아 `UnityEngine.Pool.ObjectPool<T>`로 재사용한다(`PoolingManager`). `Icon.OnDisable`이 풀로 돌아갈 때 보드 칸을 비우고 진행 중인 트윈을 정리한다. 컨셉을 바꿀 때 보드 비우기도 아이콘을 풀로 돌려보내는 것으로 끝난다.

### 해상도 대응

`GameManager.Fit()`이 화면 크기가 바뀔 때마다 카메라를 다시 맞춘다.

- 보드는 화면의 짧은 축을 채운다. 남는 긴 축 공간에 버튼을 둔다.
- 남는 공간이 버튼보다 좁으면 보드를 줄여 긴 축의 최대 22%(`maxStripFraction`)를 버튼 영역으로 쓰고 버튼도 비율에 맞춰 줄인다.
- 보드의 월드 크기(타일 74 × 9칸)를 보드 화면 픽셀로 나눠 `orthographicSize`를 구한다. 가로 화면에서는 보드를 왼쪽에, 세로 화면에서는 위쪽에 붙인다.
- 배경은 카메라 화면 전체를 덮도록 다시 맞춘다.

스프라이트마다 pixel size와 unit size가 달라서, 아이콘과 타일은 스프라이트 bounds로 배율을 계산해 한 칸(`TileSpriteSize`)에 맞춘다.

### 입력 처리

Input System의 `Point`, `Click` 액션을 쓴다. `Click` 시작 시 `Physics2D.OverlapPoint`로 Collect 버튼이나 `Dragger`를 찾는다. 드래그 위치는 보드 영역 안으로 제한한다. 놓을 때 가장 가까운 칸으로 스냅한 뒤 결과가 넷으로 갈린다.

- 빈칸이면 이동한다.
- 합성 가능한 아이콘이 있으면 합성한다.
- 목표 칸이면 거부한다.
- 그 밖에는 흔들린 뒤 원래 칸으로 돌아간다.

### 싱글톤

매니저는 `Singleton<T>`를 상속한다. 처음 접근할 때 씬에서 찾고, 없으면 만든다. 중복 인스턴스는 `Awake`에서 파괴하고, 초기화는 `OnAwake()`에서 한다. 하위 클래스가 `Awake`를 덮어써 중복 검사를 건너뛰는 실수를 막기 위해서다. `GoalManager`는 씬에 두지 않고 처음 접근할 때 만들어진다.

---

## 공부한 내용

- camera orthographicSize
- [array 2차원 배열과 Jagged 배열](https://velog.io/@lovemytae/Jagged-2%EC%B0%A8%EC%9B%90-%EB%B0%B0%EC%97%B4)
- sprite의 pixel size와 unit size(world size)의 차이가 발생하는 이유와 보정
- UnityEngine.Pool.ObjectPool<T>
- [TryGetComponent](https://velog.io/@lovemytae/Try%ED%8C%A8%ED%84%B4)
- [Unity lazy singleton](https://velog.io/@lovemytae/Unity-Lazy-Singletone)
- destroyCancellationToken
- Animator, Animator Controller, AnimationClip
- Input System
