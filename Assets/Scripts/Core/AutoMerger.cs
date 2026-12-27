using UnityEngine;

public class AutoMerger : MonoBehaviour
{
    public void AutoMerge()
    {
        if (!GameManager.Instance.IsPlaying) return;

        Board<Icon> board = GridHandler.Instance.Board;
        if (!board.TryFindMergePair(out Vector2Int draggedIndex, out Vector2Int storedIndex)) return;

        Icon item = board.Get(draggedIndex);
        item.PrepareMerge();
        MergeManager.Instance.MergeItem(item, storedIndex);
    }
}
