public static class GameSession
{
    #region Properties

    public static GameplayState CurrentState { get; private set; } =
        GameplayState.Level1;

    #endregion


    #region Session State

    public static void StartNewGame()
    {
        CurrentState = GameplayState.Level1;
    }

    public static void SetState(GameplayState state)
    {
        CurrentState = state;
    }

    #endregion
}
