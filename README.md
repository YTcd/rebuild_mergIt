# rebuild_mergit

9x9 보드에서 같은 레벨의 아이템을 합쳐 점수를 올리는 Unity 2D 머지 퍼즐 게임

- 버튼으로 빈 칸에 아이템 생성 (점수에 따라 생성 레벨 상승)
- 드래그 또는 Auto Merge 버튼으로 같은 레벨 아이템 합성
- 최대 레벨 아이템을 더블클릭하면 점수로 전환
- 해상도/화면 비율에 맞춰 보드와 UI 자동 배치

Unity 6000.2.12f1

### [Play on Web](https://ytcd.github.io/rebuild_mergIt/)

---

## 구조

```mermaid
flowchart LR
	subgraph Input
		DIH[DraggerInputHandler] --> DR[Dragger]
	end
	subgraph Core
		GM[GameManager<br/>상태, 점수, 화면 맞춤]
		GH[GridHandler]
		B["Board#lt;Icon#gt;<br/>(Mergit.Logic)"]
		SM["GameStateMachine<br/>(Mergit.Logic)"]
		MM[MergeManager]
		IS[ItemSpawner]
		AM[AutoMerger]
		PM[PoolingManager]
		IC[Icon]
	end
	subgraph UI
		UH[UIHandler]
		GT[GameTimer]
		SS[StartScreen]
		GO[GameOverScreen]
	end

	DR --> IC
	IC -- 드롭 판정 --> B
	IC -- 합성 요청 --> MM
	AM -- 합성 쌍 탐색 --> B
	AM --> MM
	IS -- 빈칸 수집 --> B
	IS --> PM
	GH --> B
	GM --> SM
	MM -. Merged 이벤트 .-> GM
	GM -. ScoreChanged 이벤트 .-> UH
	SS -- Playing --> GM
	GT -- GameOver --> GM
	GT --> GO
```

| 폴더 | 내용 |
| --- | --- |
| `Assets/Scripts/Core` | 게임 진행, 보드, 합성, 생성, 입력, 오브젝트 풀 |
| `Assets/Scripts/Core/Logic` | `Board<T>`, `GameStateMachine`. Unity 컴포넌트에 의존하지 않는 별도 어셈블리 `Mergit.Logic` |
| `Assets/Scripts/UI` | 점수, 시작 화면, 게임오버 화면 |
| `Assets/Scripts/Effects` | 플로팅 텍스트, 파티클 연출 |
| `Assets/Tests/EditMode` | `Mergit.Logic` 단위 테스트 |

## 기술적 의사결정

### 보드 규칙을 순수 C# 클래스로 분리

빈칸 수집, 합성 가능 여부, 합성 가능 쌍 탐색은 `Board<T>`에 있다. `Board<T>`는 `MonoBehaviour`가 아니고 별도 어셈블리 `Mergit.Logic`에 있어서, 씬 없이 EditMode 테스트로 규칙을 검증한다. 게임 코드의 `Icon`은 `IMergeable`(`Level`, `IsBusy`)을 구현해 `Board<Icon>`으로 쓴다. `Board`를 제네릭으로 만든 이유는 어셈블리 방향 때문이다. `Assembly-CSharp`는 `Mergit.Logic`을 참조할 수 있지만 반대 방향은 불가능하다.

합성 규칙은 `Board.CanMerge` 한 곳에 있다. 드래그 하이라이트, 드롭 판정, Auto Merge가 모두 같은 규칙을 쓴다.

### 상태 머신과 이벤트

게임 진행은 `GameStateMachine`이 관리한다. 상태는 `Title`, `Playing`, `Paused`, `GameOver`이고 허용된 전이만 수행한다. 입력, 타이머, 점수 반영은 `GameManager.IsPlaying`만 확인한다.

점수는 `GameManager`가 소유한다. `MergeManager`는 합성이 끝나면 `Merged` 이벤트를 보내고, `GameManager`가 점수를 더한 뒤 `ScoreChanged`를 보낸다. `UIHandler`는 `ScoreChanged`를 구독해 카운트업 연출만 담당한다. 합성 코드가 UI를 직접 호출하지 않는다.

### 오브젝트 풀

아이콘과 플로팅 텍스트는 생성과 파괴가 잦아 `UnityEngine.Pool.ObjectPool<T>`로 재사용한다(`PoolingManager`). `Icon.OnDisable`이 풀로 돌아갈 때 보드 칸을 비우고 진행 중인 트윈을 정리한다.

### 해상도 대응

`GameManager.Fit()`이 화면 크기가 바뀔 때마다 카메라를 다시 맞춘다.

- 보드는 화면의 짧은 축을 채운다. 남는 긴 축 공간에 버튼을 둔다.
- 남는 공간이 버튼보다 좁으면 보드를 줄여 긴 축의 최대 22%(`maxStripFraction`)를 버튼 영역으로 쓰고 버튼도 비율에 맞춰 줄인다.
- 보드의 월드 크기(타일 74 × 9칸)를 보드 화면 픽셀로 나눠 `orthographicSize`를 구한다. 가로 화면에서는 보드를 왼쪽에, 세로 화면에서는 위쪽에 붙인다.

스프라이트마다 pixel size와 unit size가 달라서, 아이콘과 타일은 스프라이트 bounds로 배율을 계산해 한 칸(`TileSpriteSize`)에 맞춘다.

### 입력 처리

Input System의 `Point`, `Click` 액션을 쓴다. `Click` 시작 시 `Physics2D.OverlapPoint`로 `Dragger`를 찾고, 드래그 위치는 보드 영역 안으로 제한한다. 놓을 때 가장 가까운 칸으로 스냅한 뒤 결과가 셋으로 갈린다.

- 빈칸이면 이동한다.
- 합성 가능한 아이콘이 있으면 합성한다.
- 둘 다 아니면 흔들린 뒤 원래 칸으로 돌아간다.

0.25초 안에 0.2 이내로만 움직였으면 탭으로 본다. 같은 아이콘을 0.3초 안에 두 번 탭하면 더블클릭이고, 최고 레벨 아이콘을 점수로 전환한다.

### 싱글톤

매니저는 `Singleton<T>`를 상속한다. 처음 접근할 때 씬에서 찾고, 없으면 만든다. 중복 인스턴스는 `Awake`에서 파괴하고, 초기화는 `OnAwake()`에서 한다. 하위 클래스가 `Awake`를 덮어써 중복 검사를 건너뛰는 실수를 막기 위해서다.

### 재시작

재시작은 씬을 다시 로드한다. 풀, 보드, 점수, 상태를 하나씩 초기화하는 코드를 두지 않아도 된다. `StartScreen.SkipOnLoad`로 재시작 때는 시작 화면을 건너뛴다.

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
