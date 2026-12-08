using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverScreen : MonoBehaviour
{
    private const string HighScoreKey = "HighScore";

    [SerializeField]
    private TMP_Text resultText;

    // 최종 점수와 최고 점수를 표시하고, 기록을 넘었으면 최고 점수를 저장한다.
    public void Show(int score)
    {
        int highScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        bool isNewRecord = score > highScore;
        if (isNewRecord)
        {
            highScore = score;
            PlayerPrefs.SetInt(HighScoreKey, highScore);
            PlayerPrefs.Save();
        }

        string result = $"Time Over!\n\nScore : {score}\nBest : {highScore}";
        if (isNewRecord) result += "\nNew Record!";
        resultText.SetText(result);

        transform.SetAsLastSibling();
        gameObject.SetActive(true);

        AudioManager.Instance.StopBgm();
        AudioManager.Instance.PlaySfx(Sfx.GameOver);
    }

    // 씬을 다시 로드해 보드와 점수를 초기화하고, 시작 화면 없이 바로 플레이한다.
    public void Restart()
    {
        StartScreen.SkipOnLoad = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
