using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

// 현재 컨셉의 목표 진행: 목표 칸 표시, 요구 레벨 아이템 흡수, collect 보상.
public class GoalManager : Singleton<GoalManager>
{
    private const float AbsorbDelay = 0.25f;
    private const float AbsorbDuration = 0.35f;
    private const int ChipPieces = 8;
    private const int ChipsPerLevel = 10;
    private const float ClearDelay = 0.5f;

    private readonly List<GoalView> views = new List<GoalView>();
    private GoalTracker tracker;
    private UIHandler chipCounter;

    protected override void OnAwake()
    {
        chipCounter = FindFirstObjectByType<UIHandler>();
        MergeManager.Instance.Merged += TryAbsorb;
        ItemSpawner spawner = FindFirstObjectByType<ItemSpawner>();
        if (spawner != null) spawner.Spawned += TryAbsorb;
    }

    // 컨셉의 목표를 배치한다. 목표 칸은 Board에서 막는다.
    public void StartConcept(ConceptData concept)
    {
        tracker = new GoalTracker(concept.Goals);
        Board<Icon> board = GridHandler.Instance.Board;
        board.ResetBlocks();

        for (int i = 0; i < tracker.Count; i++)
        {
            if (i == views.Count) views.Add(GoalView.Create(transform));
            GoalSpec goal = tracker[i];
            board.Block(goal.Cell);
            views[i].Show(i, GridHandler.Instance.GetPosition(goal.Cell), concept, goal);
        }
        for (int i = tracker.Count; i < views.Count; i++)
            views[i].gameObject.SetActive(false);
    }

    // 요구 레벨과 같은 아이템이 나타나면 가장 가까운 대기 목표로 빨려 들어가고 원래 칸은 빈다.
    private void TryAbsorb(Icon icon)
    {
        if (tracker == null || !GameManager.Instance.IsPlaying) return;
        if (!tracker.TryClaim(icon.Level, icon.Cell, out int index)) return;

        icon.PrepareMerge();
        icon.SetSortingOrder(8);
        GoalView view = views[index];

        DOTween.Sequence()
            .AppendInterval(AbsorbDelay)
            .Append(icon.transform.DOMove(view.transform.position, AbsorbDuration).SetEase(Ease.InBack))
            .Join(icon.transform.DOScale(icon.BaseScale * 0.6f, AbsorbDuration).SetEase(Ease.InQuad))
            .OnComplete(() =>
            {
                PoolingManager.Instance.ItemPool.Release(icon);
                view.SetFilled();
                AudioManager.Instance.PlaySfx(Sfx.Drop);
            })
            .SetTarget(icon.transform);
    }

    // 채워진 목표를 collect 한다. chip이 카운터로 날아가며 보상이 더해진다.
    public void Collect(int index)
    {
        if (!GameManager.Instance.IsPlaying || !tracker.Collect(index)) return;

        GoalView view = views[index];
        view.SetCollected();
        AudioManager.Instance.PlaySfx(Sfx.Merge);

        int reward = (tracker[index].Level + 1) * ChipsPerLevel;
        FloatingText.Show(view.transform.position, $"+{reward}");
        Vector3 target = chipCounter.CounterWorldPosition(Camera.main);
        System.Action onDone = tracker.AllCollected ? ClearConcept : null;
        ChipBurst.Play(view.transform.position, target, ChipPieces, reward, GameManager.Instance.AddChips, onDone);
    }

    // 모든 목표를 collect 했다: 보드를 비우고 다음 컨셉을 시작한다.
    private void ClearConcept()
    {
        GameManager game = GameManager.Instance;
        if (!game.ChangeState(GameState.Cleared)) return;
        AudioManager.Instance.PlaySfx(Sfx.Clear);

        DOVirtual.DelayedCall(ClearDelay, () => ScreenFader.Fade(() =>
        {
            var icons = new List<Icon>(GridHandler.Instance.Board.Items);
            foreach (Icon icon in icons)
                PoolingManager.Instance.ItemPool.Release(icon);

            game.NextConcept();
            game.ChangeState(GameState.Playing);
        }));
    }
}
