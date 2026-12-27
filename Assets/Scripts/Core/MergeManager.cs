using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

public class MergeManager : Singleton<MergeManager>
{
    private const float ComboWindow = 2f;
    private const int MaxCombo = 5;

    private int combo;
    private float lastMergeTime = float.NegativeInfinity;

    public event Action<Icon, int> Merged;

    public void MergeItem(Icon draggedItem, Vector2Int gridIndex)
    {
        Icon storedItem = GridHandler.Instance.Board.Get(gridIndex);
        StartCoroutine(DirectMerging(draggedItem, storedItem));
    }

    private IEnumerator DirectMerging(Icon draggedItem, Icon storedItem)
    {
        const float duration = 0.2f;

        storedItem.IsBusy = true;

        Vector3 targetPos = storedItem.transform.position;

        draggedItem.transform.DOKill();
        yield return draggedItem.transform.DOMove(targetPos, duration).SetEase(Ease.OutBack).WaitForCompletion();

        PoolingManager.Instance.ItemPool.Release(draggedItem);

        int combo = RegisterCombo();
        int score = storedItem.GetScore() * combo;
        storedItem.UpgradeItem();
        Merged?.Invoke(storedItem, score);
        storedItem.PlayPunch();

        FloatingText.Show(targetPos, combo > 1 ? $"+{score}\nCombo x{combo}" : $"+{score}");
        AudioManager.Instance.PlaySfx(Sfx.Merge);

        if (storedItem.IsMaxLevel)
        {
            GameManager.Instance.ShakeCamera();
            ParticleBurst.Play(targetPos, storedItem.Sprite);
        }
    }

    // 직전 합성 후 ComboWindow 초 안에 합성하면 콤보가 오른다. 콤보 수가 곧 점수 배율이다.
    private int RegisterCombo()
    {
        combo = Time.time - lastMergeTime <= ComboWindow ? Mathf.Min(combo + 1, MaxCombo) : 1;
        lastMergeTime = Time.time;
        return combo;
    }
}
