using System.Collections.Generic;
using UnityEngine;

public interface IMergeable
{
    int Level { get; }
    bool IsBusy { get; }
}

// 보드 칸 상태와 합성 규칙. MonoBehaviour에 의존하지 않아 EditMode 테스트로 검증한다.
public sealed class Board<T> where T : class, IMergeable
{
    private readonly T[,] cells;
    private readonly bool[,] blocked;
    private readonly int maxLevel;

    public int Size { get; }

    public Board(int size, int maxLevel)
    {
        Size = size;
        this.maxLevel = maxLevel;
        cells = new T[size, size];
        blocked = new bool[size, size];
    }

    public bool IsInside(Vector2Int cell) =>
        cell.x >= 0 && cell.x < Size && cell.y >= 0 && cell.y < Size;

    public T Get(Vector2Int cell) => IsInside(cell) ? cells[cell.x, cell.y] : null;

    public void Set(Vector2Int cell, T item)
    {
        if (IsInside(cell) && !blocked[cell.x, cell.y]) cells[cell.x, cell.y] = item;
    }

    public void Clear(Vector2Int cell) => Set(cell, null);

    // 막힌 칸(목표 타일 자리)에는 아이템을 둘 수 없고 빈칸으로도 세지 않는다.
    public void Block(Vector2Int cell)
    {
        if (IsInside(cell)) blocked[cell.x, cell.y] = true;
    }

    public bool IsBlocked(Vector2Int cell) => IsInside(cell) && blocked[cell.x, cell.y];

    public void ResetBlocks() => System.Array.Clear(blocked, 0, blocked.Length);

    public void CollectEmptyCells(List<Vector2Int> result)
    {
        result.Clear();
        for (int x = 0; x < Size; x++)
            for (int y = 0; y < Size; y++)
                if (cells[x, y] == null && !blocked[x, y]) result.Add(new Vector2Int(x, y));
    }

    // 같은 레벨이고 둘 다 대기 중이며 최고 레벨이 아니면 합성할 수 있다.
    public bool CanMerge(T a, T b) =>
        a != b && a.Level == b.Level && a.Level < maxLevel && !a.IsBusy && !b.IsBusy;

    public IEnumerable<T> Items
    {
        get
        {
            foreach (T item in cells)
                if (item != null) yield return item;
        }
    }

    public IEnumerable<T> MergeCandidates(T dragged)
    {
        foreach (T item in cells)
            if (item != null && CanMerge(dragged, item)) yield return item;
    }

    // x, y 순으로 훑어 처음 발견한 합성 가능 쌍을 돌려준다.
    public bool TryFindMergePair(out Vector2Int first, out Vector2Int second)
    {
        int count = Size * Size;
        for (int i = 0; i < count - 1; i++)
        {
            first = new Vector2Int(i / Size, i % Size);
            T a = Get(first);
            if (a == null) continue;

            for (int j = i + 1; j < count; j++)
            {
                second = new Vector2Int(j / Size, j % Size);
                T b = Get(second);
                if (b != null && CanMerge(a, b)) return true;
            }
        }

        first = second = default;
        return false;
    }
}
