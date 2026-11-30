using TMPro;
using UnityEngine;

public class GameTimer : MonoBehaviour
{
    [SerializeField]
    private float timeLimit = 120f;
    [SerializeField]
    private TMP_Text timerText;
    [SerializeField]
    private GameOverScreen gameOverScreen;

    private float remaining;
    public bool IsPlaying { get; private set; }

    void Awake()
    {
        remaining = timeLimit;
        UpdateText();
    }

    // 남은 시간을 줄이고, 0이 되면 플레이를 멈추고 게임오버 화면을 띄운다.
    void Update()
    {
        if (!IsPlaying) return;

        remaining -= Time.deltaTime;
        if (remaining <= 0f)
        {
            remaining = 0f;
            IsPlaying = false;
            gameOverScreen.Show(GameManager.Instance.UiHandler.Current);
        }
        UpdateText();
    }

    public void StartTimer()
    {
        remaining = timeLimit;
        IsPlaying = true;
    }

    private void UpdateText()
    {
        timerText.SetText("Time : {0}", Mathf.CeilToInt(remaining));
    }
}
