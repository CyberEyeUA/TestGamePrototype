using System;

public class GameStateMachine 
{
    public enum GameState { Menu, Wait, Shoot, PlayerMove, GameLoose, GameWin };

    public GameState CurrentState { get; private set; } = GameState.Menu;

    public event Action<GameState> OnStateChanged;

    public void SetState(GameState newState)
    {
        if (CurrentState == newState)
            return;

        CurrentState = newState;
        OnStateChanged?.Invoke(newState);
    }
}
