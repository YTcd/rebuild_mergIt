using DG.Tweening;
using TMPro;
using UnityEngine;

public class UIHandler : MonoBehaviour
{
    private const float CountUpDuration = 0.4f;

    [SerializeField]
    private TMP_Text score;

    private int displayed;
    private Tween countUpTween;

    void Awake()
    {
        score.SetText("Chip : 0");
    }

    void OnEnable()
    {
        GameManager.Instance.ChipsChanged += ShowChips;
    }

    void OnDisable()
    {
        if (GameManager.HasInstance)
            GameManager.Instance.ChipsChanged -= ShowChips;
    }

    private void ShowChips(int current)
    {
        score.transform.DOComplete();
        score.transform.DOPunchScale(Vector3.one * 0.15f, 0.2f, 6, 0.5f);

        // 표시 값을 현재 chip 수까지 카운트업한다.
        countUpTween?.Kill();
        countUpTween = DOTween.To(() => displayed, v =>
        {
            displayed = v;
            score.SetText("Chip : {0}", displayed);
        }, current, CountUpDuration).SetEase(Ease.OutQuad).SetLink(gameObject);
    }

    // chip이 날아갈 목표 지점: 카운터 텍스트 중심의 월드 좌표.
    public Vector3 CounterWorldPosition(Camera worldCamera)
    {
        RectTransform rect = score.rectTransform;
        Canvas canvas = score.canvas;
        Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        Vector2 screen = RectTransformUtility.WorldToScreenPoint(uiCamera, rect.TransformPoint(rect.rect.center));
        Vector3 world = worldCamera.ScreenToWorldPoint(new Vector3(screen.x, screen.y, Mathf.Abs(worldCamera.transform.position.z)));
        world.z = 0f;
        return world;
    }
}
