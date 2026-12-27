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
        // 표시 값을 현재 chip 수까지 카운트업한다.
        countUpTween?.Kill();
        countUpTween = DOTween.To(() => displayed, v =>
        {
            displayed = v;
            score.SetText("Chip : {0}", displayed);
        }, current, CountUpDuration).SetEase(Ease.OutQuad).SetLink(gameObject);
    }
}
