using System;

public enum GameState { Title, Playing, Paused, Cleared }

// 게임 진행 상태와 허용된 전이. 허용되지 않은 전이는 무시한다.
public sealed class GameStateMachine
{
    public GameState State { get; private set; } = GameState.Title;
    public event Action<GameState> Changed;

    public bool TryChange(GameState next)
    {
        if (!IsAllowed(State, next)) return false;

        State = next;
        Changed?.Invoke(next);
        return true;
    }

    private static bool IsAllowed(GameState from, GameState to) => (from, to) switch
    {
        (GameState.Title, GameState.Playing) => true,
        (GameState.Playing, GameState.Paused) => true,
        (GameState.Paused, GameState.Playing) => true,
        (GameState.Playing, GameState.Cleared) => true,
        (GameState.Cleared, GameState.Playing) => true,
        _ => false,
    };
}
