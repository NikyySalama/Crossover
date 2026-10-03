using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenesAdministrator : MonoBehaviour
{
    private const string MENU = "Menu";
    private const string GAME = "Game";
    private const string GAME_OVER = "GameOver";

    public void LoadMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(MENU);
    }

    public void LoadGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(GAME);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void LoadGameOver()
    {
        SceneManager.LoadScene(GAME_OVER);
    }
}