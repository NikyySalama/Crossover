using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Editor-only shortcut. Nothing in this file is included in a player build.
[InitializeOnLoad]
public static class LevelPreview
{
    private const string PreviewLevel = "Crossover.PreviewLevel";
    private const string AutoStart = "Crossover.PreviewAutoStart";

    static LevelPreview()
    {
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    [MenuItem("Crossover/Pruebas/Probar nivel 4")]
    public static void PlayLevel4()
    {
        PlayLevel(4);
    }

    [MenuItem("Crossover/Pruebas/Probar nivel 5")]
    public static void PlayLevel5()
    {
        PlayLevel(5);
    }

    [MenuItem("Crossover/Pruebas/Probar nivel 5", true)]
    private static bool CanPreviewLevel5() => CanPreview();

    [MenuItem("Crossover/Pruebas/Probar nivel 6")]
    public static void PlayLevel6() => PlayLevel(6);

    [MenuItem("Crossover/Pruebas/Probar nivel 6", true)]
    private static bool CanPreviewLevel6() => CanPreview();

    [MenuItem("Crossover/Pruebas/Probar nivel 7")]
    public static void PlayLevel7() => PlayLevel(7);

    [MenuItem("Crossover/Pruebas/Probar nivel 7", true)]
    private static bool CanPreviewLevel7() => CanPreview();

    [MenuItem("Crossover/Pruebas/Probar nivel 8")]
    public static void PlayLevel8() => PlayLevel(8);

    [MenuItem("Crossover/Pruebas/Probar nivel 8", true)]
    private static bool CanPreviewLevel8() => CanPreview();

    private static void PlayLevel(int level)
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.OpenScene("Assets/Scenes/Menu.unity");
        SessionState.SetInt(PreviewLevel, level);
        SessionState.SetBool(AutoStart, true);
        EditorApplication.EnterPlaymode();
    }

    [MenuItem("Crossover/Pruebas/Probar nivel 4", true)]
    private static bool CanPreview() => !EditorApplication.isPlayingOrWillChangePlaymode;

    private static void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredEditMode)
        {
            SessionState.EraseInt(PreviewLevel);
            SessionState.EraseBool(AutoStart);
        }
        else if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(AutoStart, false))
        {
            SessionState.EraseBool(AutoStart);
            // Boot through Menu so audio and event managers exist, then skip confirmation.
            EditorApplication.update += StartPreview;
        }
    }

    private static void StartPreview()
    {
        EditorApplication.update -= StartPreview;
        if (!EditorApplication.isPlaying) return;
        var navigation = Object.FindFirstObjectByType<ScenesAdministrator>();
        if (navigation != null) navigation.RetryGame();
    }
}
