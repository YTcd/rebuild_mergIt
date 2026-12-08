using UnityEngine;

public class StartScreen : MonoBehaviour
{
    public static bool SkipOnLoad;

    void Awake()
    {
        transform.SetAsLastSibling();
    }

    void Start()
    {
        if (!SkipOnLoad) return;
        SkipOnLoad = false;
        StartGame();
    }

    public void StartGame()
    {
        gameObject.SetActive(false);
        GameManager.Instance.Timer.StartTimer();
        AudioManager.Instance.PlayBgm();
    }
}
