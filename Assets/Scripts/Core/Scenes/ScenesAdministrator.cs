using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class ScenesAdministrator : MonoBehaviour
{
    private bool isLoading;

    #region Scene Navigation

    public void LoadMenu()
    {
        StartCoroutine(LoadSceneAsync(SceneNames.Menu));
    }

    public void StartNewGame()
    {
        if (isLoading)
        {
            return;
        }
        GameSession.StartNewGame();

        LoadThroughLoading(
            SceneNames.Game,
            true
        );
    }

    public void LoadGame()
    {
        StartNewGame();
    }

    public void RetryGame()
    {
        if (isLoading)
        {
            return;
        }
        GameSession.StartNewGame();

        LoadThroughLoading(
            SceneNames.Game,
            false
        );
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

    #region Loading Scene

    private void LoadThroughLoading(
        string targetScene,
        bool waitForConfirmation)
    {
        Time.timeScale = 1f;

        LoadingSceneData.SetTargetScene(
            targetScene,
            waitForConfirmation
        );

        StartCoroutine(LoadSceneAsync(SceneNames.Loading));
    }

    #endregion


    #region Helpers

    private IEnumerator LoadSceneAsync(string sceneName)
    {
        if (isLoading)
        {
            yield break;
        }
        isLoading = true;
        Time.timeScale = 1f;

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

        while (!operation.isDone)
        {
            yield return null;
        }
    }

    #endregion
}
