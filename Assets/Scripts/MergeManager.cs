using System.Collections;
using DG.Tweening;
using UnityEngine;

public class MergeManager : MonoBehaviour
{
    private static MergeManager instance;
    public static MergeManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<MergeManager>();
                if (instance == null)
                    instance = new GameObject(nameof(MergeManager)).AddComponent<MergeManager>();
            }
            return instance;
        }
    }

    private const float ComboWindow = 2f;
    private const int MaxCombo = 5;

    private int combo;
    private float lastMergeTime = float.NegativeInfinity;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    public void MergeItem(GameObject draggedItem, Vector2Int gridIndex)
    {
        GameObject storedItem = GridHandler.Instance.GetItem(gridIndex);
        StartCoroutine(DirectMerging(draggedItem, storedItem));
    }

    private IEnumerator DirectMerging(GameObject draggedItem, GameObject storedItem)
    {
        const float duration = 0.2f;

        Icon storedItemIcon = storedItem.GetComponent<Icon>();
        storedItemIcon.IsBusy = true;

        Vector3 targetPos = storedItem.transform.position;

        draggedItem.transform.DOKill();
        yield return draggedItem.transform.DOMove(targetPos, duration).SetEase(Ease.OutBack).WaitForCompletion();

        Icon draggedIcon = draggedItem.GetComponent<Icon>();
        PoolingManager.Instance.ItemPool.Release(draggedIcon);

        storedItemIcon.SetVisible(false);
        FusionEffect effect = PoolingManager.Instance.EffectPool.Get();
        yield return StartCoroutine(effect.PlayAndWait(targetPos));

        int combo = RegisterCombo();
        int score = storedItemIcon.GetScore() * combo;
        GameManager.Instance.UiHandler.AddScore(score);
        storedItemIcon.SetVisible(true);
        storedItemIcon.UpgradeItem();
        storedItemIcon.PlayPunch();

        FloatingText.Show(targetPos, combo > 1 ? $"+{score}\nCombo x{combo}" : $"+{score}");
        AudioManager.Instance.PlaySfx(Sfx.Merge);

        if (storedItemIcon.GetSpriteIndex() == 4)
        {
            GameManager.Instance.ShakeCamera();
            ParticleBurst.Play(targetPos, storedItem.GetComponent<SpriteRenderer>().sprite);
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
