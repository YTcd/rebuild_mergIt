using DG.Tweening;
using UnityEngine;

public class Dragger : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Icon iconScript;

    public bool CanDrag => !iconScript.IsBusy;

    void Awake()
    {
        iconScript = GetComponent<Icon>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void OnDragged(Vector3 clampedPos)
    {
        transform.position = clampedPos;
    }

    public void OnDragStart()
    {
        transform.DOKill(true);
        spriteRenderer.sortingOrder = 3;
        transform.localScale = iconScript.BaseScale * 1.2f;
        GridHandler.Instance.HighlightMergeable(iconScript);
    }

    public void OnDragEnd()
    {
        transform.localScale = iconScript.BaseScale;
        GridHandler.Instance.ClearHighlight();
        iconScript.SnapToNearestCell();
    }

    public void OnDoubleClicked()
    {
        if (iconScript.GetSpriteIndex() != 4) return;

        int score = iconScript.GetScore();
        GameManager.Instance.UiHandler.AddScore(score);
        FloatingText.Show(transform.position, $"+{score}");
        AudioManager.Instance.PlaySfx(Sfx.Convert);
        PoolingManager.Instance.ItemPool.Release(iconScript);
    }
}
