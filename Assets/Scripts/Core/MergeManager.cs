using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

public class MergeManager : Singleton<MergeManager>
{
    public event Action<Icon> Merged;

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

        storedItem.UpgradeItem();
        storedItem.PlayPunch();

        AudioManager.Instance.PlaySfx(Sfx.Merge);

        if (storedItem.IsMaxLevel)
        {
            GameManager.Instance.ShakeCamera();
            ParticleBurst.Play(targetPos, storedItem.Sprite);
        }

        Merged?.Invoke(storedItem);
    }
}
