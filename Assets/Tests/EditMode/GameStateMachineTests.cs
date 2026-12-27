using System.Collections.Generic;
using NUnit.Framework;

public class GameStateMachineTests
{
    [Test]
    public void StartsAtTitle()
    {
        Assert.AreEqual(GameState.Title, new GameStateMachine().State);
    }

    [Test]
    public void FullRound_TitleToPlayingToPausedToPlayingToGameOver()
    {
        var machine = new GameStateMachine();
        var seen = new List<GameState>();
        machine.Changed += seen.Add;

        Assert.IsTrue(machine.TryChange(GameState.Playing));
        Assert.IsTrue(machine.TryChange(GameState.Paused));
        Assert.IsTrue(machine.TryChange(GameState.Playing));
        Assert.IsTrue(machine.TryChange(GameState.GameOver));

        CollectionAssert.AreEqual(
            new[] { GameState.Playing, GameState.Paused, GameState.Playing, GameState.GameOver }, seen);
        Assert.AreEqual(GameState.GameOver, machine.State);
    }

    [TestCase(GameState.Title, GameState.Paused)]
    [TestCase(GameState.Title, GameState.GameOver)]
    [TestCase(GameState.Paused, GameState.GameOver)]
    [TestCase(GameState.GameOver, GameState.Playing)]
    [TestCase(GameState.Playing, GameState.Playing)]
    public void IllegalTransition_IsRejectedAndStateUnchanged(GameState from, GameState to)
    {
        var machine = Reach(from);
        bool raised = false;
        machine.Changed += _ => raised = true;

        Assert.IsFalse(machine.TryChange(to));
        Assert.AreEqual(from, machine.State);
        Assert.IsFalse(raised);
    }

    private static GameStateMachine Reach(GameState target)
    {
        var machine = new GameStateMachine();
        if (target == GameState.Title) return machine;
        machine.TryChange(GameState.Playing);
        if (target != GameState.Playing) machine.TryChange(target);
        Assert.AreEqual(target, machine.State, "test setup");
        return machine;
    }
}
