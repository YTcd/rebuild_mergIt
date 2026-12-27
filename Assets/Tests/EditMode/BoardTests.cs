using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class BoardTests
{
    private const int Size = 3;
    private const int MaxLevel = 4;

    private class Item : IMergeable
    {
        public int Level { get; set; }
        public bool IsBusy { get; set; }
        public Item(int level, bool busy = false) { Level = level; IsBusy = busy; }
    }

    private Board<Item> board;

    [SetUp]
    public void SetUp() => board = new Board<Item>(Size, MaxLevel);

    private void FillAll(int level)
    {
        for (int x = 0; x < Size; x++)
            for (int y = 0; y < Size; y++)
                board.Set(new Vector2Int(x, y), new Item(level++));
    }

    [Test]
    public void NewBoard_AllCellsEmpty()
    {
        var empty = new List<Vector2Int>();
        board.CollectEmptyCells(empty);
        Assert.AreEqual(Size * Size, empty.Count);
    }

    [Test]
    public void Set_ThenGet_ReturnsItemAndCellIsNoLongerEmpty()
    {
        var item = new Item(0);
        var cell = new Vector2Int(1, 2);
        board.Set(cell, item);

        Assert.AreSame(item, board.Get(cell));
        var empty = new List<Vector2Int>();
        board.CollectEmptyCells(empty);
        CollectionAssert.DoesNotContain(empty, cell);
        Assert.AreEqual(Size * Size - 1, empty.Count);
    }

    [Test]
    public void Clear_MakesCellEmptyAgain()
    {
        var cell = new Vector2Int(0, 0);
        board.Set(cell, new Item(0));
        board.Clear(cell);
        Assert.IsNull(board.Get(cell));
    }

    [Test]
    public void OutsideIndex_IsIgnoredAndReadsEmpty()
    {
        var outside = new Vector2Int(Size, 0);
        board.Set(outside, new Item(0));
        board.Clear(new Vector2Int(-1, -1));
        Assert.IsNull(board.Get(outside));
        Assert.IsNull(board.Get(new Vector2Int(-1, -1)));
    }

    [Test]
    public void Items_ReturnsEveryPlacedItem()
    {
        var a = new Item(0);
        var b = new Item(3);
        board.Set(new Vector2Int(0, 2), a);
        board.Set(new Vector2Int(2, 1), b);

        CollectionAssert.AreEquivalent(new[] { a, b }, board.Items.ToList());
    }

    [Test]
    public void BlockedCell_IsNotEmptyAndRejectsItems()
    {
        var cell = new Vector2Int(1, 1);
        board.Block(cell);
        board.Set(cell, new Item(0));

        Assert.IsTrue(board.IsBlocked(cell));
        Assert.IsNull(board.Get(cell));
        var empty = new List<Vector2Int>();
        board.CollectEmptyCells(empty);
        CollectionAssert.DoesNotContain(empty, cell);
        Assert.AreEqual(Size * Size - 1, empty.Count);
    }

    [Test]
    public void ResetBlocks_FreesBlockedCells()
    {
        var cell = new Vector2Int(2, 0);
        board.Block(cell);
        board.ResetBlocks();

        Assert.IsFalse(board.IsBlocked(cell));
        board.Set(cell, new Item(0));
        Assert.IsNotNull(board.Get(cell));
    }

    [Test]
    public void FullBoard_HasNoEmptyCells()
    {
        FillAll(0);
        var empty = new List<Vector2Int>();
        board.CollectEmptyCells(empty);
        Assert.IsEmpty(empty);
    }

    [Test]
    public void TryFindMergePair_SameLevelIdle_ReturnsBothCells()
    {
        board.Set(new Vector2Int(0, 1), new Item(2));
        board.Set(new Vector2Int(2, 0), new Item(2));

        Assert.IsTrue(board.TryFindMergePair(out Vector2Int a, out Vector2Int b));
        Assert.AreEqual(new Vector2Int(0, 1), a);
        Assert.AreEqual(new Vector2Int(2, 0), b);
    }

    [Test]
    public void TryFindMergePair_DifferentLevels_ReturnsFalse()
    {
        FillAll(0);
        Assert.IsFalse(board.TryFindMergePair(out _, out _));
    }

    [Test]
    public void TryFindMergePair_IgnoresBusyItems()
    {
        board.Set(new Vector2Int(0, 0), new Item(1, busy: true));
        board.Set(new Vector2Int(0, 1), new Item(1));
        Assert.IsFalse(board.TryFindMergePair(out _, out _));
    }

    [Test]
    public void TryFindMergePair_IgnoresMaxLevelItems()
    {
        board.Set(new Vector2Int(0, 0), new Item(MaxLevel));
        board.Set(new Vector2Int(0, 1), new Item(MaxLevel));
        Assert.IsFalse(board.TryFindMergePair(out _, out _));
    }

    [Test]
    public void TryFindMergePair_SkipsBlockedPairAndFindsLaterOne()
    {
        board.Set(new Vector2Int(0, 0), new Item(MaxLevel));
        board.Set(new Vector2Int(0, 1), new Item(MaxLevel));
        board.Set(new Vector2Int(1, 0), new Item(3));
        board.Set(new Vector2Int(2, 2), new Item(3));

        Assert.IsTrue(board.TryFindMergePair(out Vector2Int a, out Vector2Int b));
        Assert.AreEqual(new Vector2Int(1, 0), a);
        Assert.AreEqual(new Vector2Int(2, 2), b);
    }

    [Test]
    public void CanMerge_FollowsMergeRules()
    {
        var idle = new Item(1);
        Assert.IsTrue(board.CanMerge(idle, new Item(1)));
        Assert.IsFalse(board.CanMerge(idle, idle), "an item cannot merge with itself");
        Assert.IsFalse(board.CanMerge(idle, new Item(2)));
        Assert.IsFalse(board.CanMerge(idle, new Item(1, busy: true)));
        Assert.IsFalse(board.CanMerge(new Item(MaxLevel), new Item(MaxLevel)));
    }

    [Test]
    public void MergeCandidates_ReturnsOnlyMergeablePartners()
    {
        var dragged = new Item(1);
        var partner = new Item(1);
        board.Set(new Vector2Int(0, 0), dragged);
        board.Set(new Vector2Int(0, 1), partner);
        board.Set(new Vector2Int(1, 1), new Item(1, busy: true));
        board.Set(new Vector2Int(2, 2), new Item(2));

        CollectionAssert.AreEquivalent(new[] { partner }, board.MergeCandidates(dragged).ToList());
    }
}
