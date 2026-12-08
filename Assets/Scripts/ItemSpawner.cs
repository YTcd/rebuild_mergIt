using System.Collections;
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
    private Vector2Int[] emptyCells;
    private Coroutine shakeRoutine;
    private Vector2 buttonOriginPos;

    void Awake()
    {
        emptyCells = new Vector2Int[GameManager.GridSize * GameManager.GridSize];
        buttonOriginPos = spawnButton.anchoredPosition;
    }

    public void GenerateIcon()
    {
        Vector2Int validPos = GetEmptyGrid();
        if (validPos.x == -1)
        {
            ShakeButton();
            AudioManager.Instance.PlaySfx(Sfx.Fail);
            return;
        }
        Icon item = poolingManager.ItemPool.Get();
        item.transform.SetParent(iconContainer.transform);
        GridHandler.Instance.StoreItem(validPos, item.gameObject);
        item.SetReady(false);
        StartCoroutine(SpawnRoutine(item, validPos));
    }

    private IEnumerator SpawnRoutine(Icon item, Vector2Int validPos)
    {
        CreateEffect effect = PoolingManager.Instance.CreateEffectPool.Get();
        yield return effect.PlayAndWait(GridHandler.Instance.GetPosition(validPos));
        item.Init(validPos, GetSpawnLevel());
        item.SetReady(true);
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

        return Mathf.Min(level, 3);
    }

    private Vector2Int GetEmptyGrid()
    {
        int emptyCellsCount = 0;
        for (int i = 0; i < GameManager.GridSize; i++)
        {
            for (int j = 0; j < GameManager.GridSize; j++)
            {
                Vector2Int newIndex = new Vector2Int(i, j);
                if (GridHandler.Instance.HasItem(newIndex) == false)
                {
                    emptyCells[emptyCellsCount] = newIndex;
                    emptyCellsCount++;
                }
            }
        }

        if (emptyCellsCount == 0) return new Vector2Int(-1, -1);

        int randomIndex = Random.Range(0, emptyCellsCount);
        return emptyCells[randomIndex];
    }
}
