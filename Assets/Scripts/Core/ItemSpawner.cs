using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject iconContainer;
    [SerializeField]
    private PoolingManager poolingManager;
    [SerializeField]
    private int[] levelThresholds = { 100, 500 };
    [SerializeField]
    private RectTransform spawnButton;
    private readonly List<Vector2Int> emptyCells = new List<Vector2Int>();
    private Coroutine shakeRoutine;
    private Vector2 buttonOriginPos;

    void Awake()
    {
        buttonOriginPos = spawnButton.anchoredPosition;
    }

    public void GenerateIcon()
    {
        GridHandler.Instance.Board.CollectEmptyCells(emptyCells);
        if (emptyCells.Count == 0)
        {
            ShakeButton();
            AudioManager.Instance.PlaySfx(Sfx.Fail);
            return;
        }
        Vector2Int validPos = emptyCells[Random.Range(0, emptyCells.Count)];
        Icon item = poolingManager.ItemPool.Get();
        item.transform.SetParent(iconContainer.transform);
        GridHandler.Instance.Board.Set(validPos, item);
        item.Init(validPos, GetSpawnLevel());
        item.PlayPopIn();
        AudioManager.Instance.PlaySfx(Sfx.Spawn);
    }

    private void ShakeButton()
    {
        if (shakeRoutine != null) StopCoroutine(shakeRoutine);
        shakeRoutine = StartCoroutine(ShakeRoutine());
    }

    private IEnumerator ShakeRoutine()
    {
        const float duration = 0.3f;
        const float strength = 10f;
        const float frequency = 40f;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float damping = 1f - elapsed / duration;
            float offsetX = Mathf.Sin(elapsed * frequency) * strength * damping;
            spawnButton.anchoredPosition = buttonOriginPos + new Vector2(offsetX, 0f);
            yield return null;
        }

        spawnButton.anchoredPosition = buttonOriginPos;
        shakeRoutine = null;
    }

    private int GetSpawnLevel()
    {
        int score = GameManager.Instance.UiHandler.Current;
        int level = 0;
        foreach (int threshold in levelThresholds)
            if (score >= threshold) level++;

        return Mathf.Min(level, GameManager.MaxSpawnLevel);
    }
}
