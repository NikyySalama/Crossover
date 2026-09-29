using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenesAdministrator : MonoBehaviour
{
    private const string MENU = "Menu";
    private const string GAME = "Game";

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
}