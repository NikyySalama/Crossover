using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenesAdministrator : MonoBehaviour
{
    private const string MENU = "Menu";
    private const string INFO = "Info";
    private const string GAME = "Game";

    public void LoadMenu()
    {
        SceneManager.LoadScene(MENU);
    }

    public void LoadInfo()
    {
        SceneManager.LoadScene(INFO, LoadSceneMode.Additive);
    }

    public void LoadGame()
    {
        SceneManager.LoadScene(GAME);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}