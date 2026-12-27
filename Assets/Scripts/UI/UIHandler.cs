using DG.Tweening;
using TMPro;
using UnityEngine;

public class UIHandler : MonoBehaviour
{
    private const float CountUpDuration = 0.4f;

    [SerializeField]
    private TMP_Text score;
    public int Current { get; private set; }

    private int displayed;
    private Tween countUpTween;

    void Awake()
    {
        score.SetText("Score : 0");
    }

    public void AddScore(int num)
    {
        if (num == 0) return;
        if (!GameManager.Instance.Timer.IsPlaying) return;

        Current += num;

        // 표시 점수를 현재 점수까지 카운트업한다.
        countUpTween?.Kill();
        countUpTween = DOTween.To(() => displayed, v =>
        {
            displayed = v;
            score.SetText("Score : {0}", displayed);
        }, Current, CountUpDuration).SetEase(Ease.OutQuad).SetLink(gameObject);
    }
}
