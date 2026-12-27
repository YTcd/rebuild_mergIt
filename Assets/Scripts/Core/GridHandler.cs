using System.Collections.Generic;
using UnityEngine;

public class GridHandler : Singleton<GridHandler>
{
    // GameConfig는 Awake 이전에 읽을 수 없어 처음 접근할 때 만든다.
    private Board<Icon> board;
    public Board<Icon> Board => board ??= new Board<Icon>(GameConfig.Current.GridSize, GameConfig.Current.MaxLevel);

    private Vector2[,] gridPositions;
    private Vector2[,] GridPositions => gridPositions ??= new Vector2[Board.Size, Board.Size];
    private readonly List<Icon> highlighted = new List<Icon>();

    public void SetPosition(int x, int y, Vector2 pos)
    {
        GridPositions[x, y] = pos;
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
        return GridPositions[gridIndex.x, gridIndex.y];
    }
}
