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
        score.SetText("Score : 0");
    }

    void OnEnable()
    {
        GameManager.Instance.ScoreChanged += ShowScore;
    }

    void OnDisable()
    {
        if (GameManager.HasInstance)
            GameManager.Instance.ScoreChanged -= ShowScore;
    }

    private void ShowScore(int current)
    {
        // 표시 점수를 현재 점수까지 카운트업한다.
        countUpTween?.Kill();
        countUpTween = DOTween.To(() => displayed, v =>
        {
            displayed = v;
            score.SetText("Score : {0}", displayed);
        }, current, CountUpDuration).SetEase(Ease.OutQuad).SetLink(gameObject);
    }
}
