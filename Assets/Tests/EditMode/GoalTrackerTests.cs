using NUnit.Framework;
using UnityEngine;

public class GoalTrackerTests
{
    private static GoalTracker Make(params (int x, int y, int level)[] goals)
    {
        var specs = new GoalSpec[goals.Length];
        for (int i = 0; i < goals.Length; i++)
            specs[i] = new GoalSpec(new Vector2Int(goals[i].x, goals[i].y), goals[i].level);
        return new GoalTracker(specs);
    }

    [Test]
    public void NewTracker_AllGoalsWaiting()
    {
        GoalTracker tracker = Make((0, 0, 1), (8, 8, 2));
        Assert.AreEqual(2, tracker.Count);
        Assert.AreEqual(GoalState.Waiting, tracker.StateOf(0));
        Assert.AreEqual(GoalState.Waiting, tracker.StateOf(1));
        Assert.IsFalse(tracker.AllCollected);
    }

    [Test]
    public void TryClaim_MatchingLevel_FillsThatGoal()
    {
        GoalTracker tracker = Make((0, 0, 1), (8, 8, 2));

        Assert.IsTrue(tracker.TryClaim(2, new Vector2Int(4, 4), out int index));
        Assert.AreEqual(1, index);
        Assert.AreEqual(GoalState.Filled, tracker.StateOf(1));
        Assert.AreEqual(GoalState.Waiting, tracker.StateOf(0));
    }

    [Test]
    public void TryClaim_NoGoalForLevel_ReturnsFalseAndChangesNothing()
    {
        GoalTracker tracker = Make((0, 0, 1));
        Assert.IsFalse(tracker.TryClaim(3, Vector2Int.zero, out _));
        Assert.AreEqual(GoalState.Waiting, tracker.StateOf(0));
    }

    [Test]
    public void TryClaim_SameLevelGoals_PicksNearestThenTheOther()
    {
        GoalTracker tracker = Make((0, 0, 2), (8, 8, 2));

        Assert.IsTrue(tracker.TryClaim(2, new Vector2Int(7, 6), out int first));
        Assert.AreEqual(1, first);
        Assert.IsTrue(tracker.TryClaim(2, new Vector2Int(7, 6), out int second));
        Assert.AreEqual(0, second);
        Assert.IsFalse(tracker.TryClaim(2, new Vector2Int(7, 6), out _), "both goals are already filled");
    }

    [Test]
    public void TryClaim_EqualDistance_PicksLowerIndex()
    {
        GoalTracker tracker = Make((0, 4, 1), (8, 4, 1));
        Assert.IsTrue(tracker.TryClaim(1, new Vector2Int(4, 4), out int index));
        Assert.AreEqual(0, index);
    }

    [Test]
    public void Collect_OnlyFromFilled_AndAllCollectedAfterLast()
    {
        GoalTracker tracker = Make((0, 0, 1), (8, 8, 1));

        Assert.IsFalse(tracker.Collect(0), "a waiting goal cannot be collected");

        tracker.TryClaim(1, Vector2Int.zero, out int a);
        Assert.IsTrue(tracker.Collect(a));
        Assert.IsFalse(tracker.Collect(a), "already collected");
        Assert.AreEqual(GoalState.Collected, tracker.StateOf(a));
        Assert.IsFalse(tracker.AllCollected);

        tracker.TryClaim(1, Vector2Int.zero, out int b);
        Assert.IsTrue(tracker.Collect(b));
        Assert.IsTrue(tracker.AllCollected);
    }

    [Test]
    public void CollectedGoal_IsNotClaimedAgain()
    {
        GoalTracker tracker = Make((0, 0, 1));
        tracker.TryClaim(1, Vector2Int.zero, out int index);
        tracker.Collect(index);
        Assert.IsFalse(tracker.TryClaim(1, Vector2Int.zero, out _));
    }
}
