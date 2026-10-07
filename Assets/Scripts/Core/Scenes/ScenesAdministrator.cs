using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class ScenesAdministrator : MonoBehaviour
{
    #region Scene Navigation

    public void LoadMenu()
    {
        StartCoroutine(LoadSceneAsync(SceneNames.Menu));
    }

    public void StartNewGame()
    {
        GameSession.StartNewGame();
        StartCoroutine(LoadSceneAsync(SceneNames.Game));
    }

    // Kept so an existing Play button can continue calling LoadGame().
    public void LoadGame()
    {
        StartNewGame();
    }

    public void RetryGame()
    {
        StartCoroutine(LoadSceneAsync(SceneNames.Game));
    }

    public void LoadGameOver()
    {
        StartCoroutine(LoadSceneAsync(SceneNames.GameOver));
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    #endregion


    #region Helpers

    private IEnumerator LoadSceneAsync(string sceneName)
    {
        Time.timeScale = 1f;

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

        while (!operation.isDone)
        {
            yield return null;
        }
    }

    #endregion
}
