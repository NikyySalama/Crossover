using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenesAdministrator : MonoBehaviour
{
    #region Scene Navigation

    public void LoadMenu()
    {
        LoadScene(SceneNames.Menu);
    }

    public void StartNewGame()
    {
        GameSession.StartNewGame();
        LoadScene(SceneNames.Game);
    }

    // Kept so an existing Play button can continue calling LoadGame().
    public void LoadGame()
    {
        StartNewGame();
    }

    public void RetryGame()
    {
        LoadScene(SceneNames.Game);
    }

    public void LoadGameOver()
    {
        LoadScene(SceneNames.GameOver);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    #endregion


    #region Helpers

    private static void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    #endregion
}
