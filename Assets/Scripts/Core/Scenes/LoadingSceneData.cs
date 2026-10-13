public static class LoadingSceneData
{
    #region Properties

    public static string TargetScene { get; private set; }

    public static bool WaitForConfirmation { get; private set; }

    #endregion


    #region Methods

    public static void SetTargetScene(
        string sceneName,
        bool waitForConfirmation)
    {
        TargetScene = sceneName;
        WaitForConfirmation = waitForConfirmation;
    }

    public static void Clear()
    {
        TargetScene = null;
        WaitForConfirmation = false;
    }

    #endregion
}