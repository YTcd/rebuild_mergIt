using System.Collections.Generic;
using UnityEngine;

public class GridHandler : Singleton<GridHandler>
{
    public Board<Icon> Board { get; } = new Board<Icon>(GameManager.GridSize, GameManager.MaxLevel);

    private Vector2[,] gridPositions = new Vector2[GameManager.GridSize, GameManager.GridSize];
    private readonly List<Icon> highlighted = new List<Icon>();

    public void SetPosition(int x, int y, Vector2 pos)
    {
        gridPositions[x, y] = pos;
    }

    // 드래그 중인 아이콘과 합성 가능한(같은 레벨, 대기 중) 아이콘을 강조한다.
    public void HighlightMergeable(Icon dragged)
    {
        foreach (Icon icon in Board.MergeCandidates(dragged))
        {
            icon.SetHighlight(true);
            highlighted.Add(icon);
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
}
