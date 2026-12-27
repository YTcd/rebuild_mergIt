using System.Collections.Generic;
using UnityEngine;

public class GridHandler : MonoBehaviour
{
    private static GridHandler instance;
    public static GridHandler Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<GridHandler>();
                if (instance == null)
                    instance = new GameObject(nameof(GridHandler)).AddComponent<GridHandler>();
            }
            return instance;
        }
    }

    private GameObject[,] cells = new GameObject[GameManager.GridSize, GameManager.GridSize];
    private Vector2[,] gridPositions = new Vector2[GameManager.GridSize, GameManager.GridSize];
    private readonly List<Icon> highlighted = new List<Icon>();
    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    public void SetPosition(int x, int y, Vector2 pos)
    {
        gridPositions[x, y] = pos;
    }

    // 드래그 중인 아이콘과 합성 가능한(같은 레벨, 대기 중) 아이콘을 강조한다.
    public void HighlightMergeable(Icon dragged)
    {
        if (dragged.GetSpriteIndex() == 4) return;

        for (int x = 0; x < GameManager.GridSize; x++)
        {
            for (int y = 0; y < GameManager.GridSize; y++)
            {
                GameObject item = cells[x, y];
                if (item == null || item == dragged.gameObject) continue;

                Icon icon = item.GetComponent<Icon>();
                if (icon.IsBusy || icon.GetSpriteIndex() != dragged.GetSpriteIndex()) continue;

                icon.SetHighlight(true);
                highlighted.Add(icon);
            }
        }
    }

    public void ClearHighlight()
    {
        foreach (Icon icon in highlighted)
            icon.SetHighlight(false);
        highlighted.Clear();
    }

    public Vector2 GetPosition(Vector2Int gridIndex)
    {
        return gridPositions[gridIndex.x, gridIndex.y];
    }

    public void StoreItem(Vector2Int gridIndex, GameObject item)
    {
        if (!IsValidIndex(gridIndex)) return;
        cells[gridIndex.x, gridIndex.y] = item;
    }

    public void ReleaseItem(Vector2Int gridIndex)
    {
        if (!IsValidIndex(gridIndex)) return;
        cells[gridIndex.x, gridIndex.y] = null;
    }

    public bool HasItem(Vector2Int gridIndex)
    {
        if (!IsValidIndex(gridIndex)) return false;
        return cells[gridIndex.x, gridIndex.y] != null;
    }

    public GameObject GetItem(Vector2Int gridIndex)
    {
        return cells[gridIndex.x, gridIndex.y];
    }

    private bool IsValidIndex(Vector2Int gridIndex)
    {
        return gridIndex.x >= 0 && gridIndex.x < GameManager.GridSize && gridIndex.y >= 0 && gridIndex.y < GameManager.GridSize;
    }
}
