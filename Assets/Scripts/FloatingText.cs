using DG.Tweening;
using TMPro;
using UnityEngine;

// 지정 위치에서 위로 떠오르며 사라지는 월드 텍스트 (+8 등)
public class FloatingText : MonoBehaviour
{
    private const float Duration = 0.8f;

    private TextMeshPro text;

    void Awake()
    {
        float tileSize = GameManager.Instance.TileSpriteSize;

        text = gameObject.AddComponent<TextMeshPro>();
        text.alignment = TextAlignmentOptions.Center;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.fontSize = tileSize * 4f;
        text.fontStyle = FontStyles.Bold;
        text.outlineWidth = 0.2f;
        text.outlineColor = Color.black;
        text.sortingOrder = 5;
        text.rectTransform.sizeDelta = new Vector2(tileSize * 3f, tileSize);
    }

    public static void Show(Vector3 position, string message)
    {
        PoolingManager.Instance.FloatingTextPool.Get().Play(position, message);
    }

    private void Play(Vector3 position, string message)
    {
        transform.position = position;
        text.SetText(message);
        text.alpha = 1f;

        float rise = GameManager.Instance.TileSpriteSize * 0.8f;
        DOTween.Sequence()
            .Append(transform.DOMoveY(position.y + rise, Duration).SetEase(Ease.OutCubic))
            .Insert(Duration * 0.5f, DOTween.To(() => text.alpha, a => text.alpha = a, 0f, Duration * 0.5f))
            .OnComplete(() => PoolingManager.Instance.FloatingTextPool.Release(this))
            .SetTarget(transform);
    }
}
