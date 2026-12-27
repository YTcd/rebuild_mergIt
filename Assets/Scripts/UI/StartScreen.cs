using UnityEngine;

public class StartScreen : MonoBehaviour
{
    void Awake()
    {
        transform.SetAsLastSibling();
    }

    public void StartGame()
    {
        gameObject.SetActive(false);
        GameManager.Instance.ChangeState(GameState.Playing);
        AudioManager.Instance.PlayBgm();
    }
}
