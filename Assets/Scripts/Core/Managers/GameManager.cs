using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    #region Properties

    [SerializeField]
    private ScenesAdministrator scenesAdministrator;

    public bool IsGamePaused { get; private set; } = false;

    private bool isGameOver = false;

    #endregion


    #region Unity Methods

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            TogglePause();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Time.timeScale = 1f;

            scenesAdministrator.LoadMenu();
        }
    }

    #endregion


    #region Game State

    public void TogglePause()
    {
        IsGamePaused = !IsGamePaused;

        Time.timeScale = IsGamePaused ? 0f : 1f;
    }

    public void GameOver()
    {
        if (isGameOver)
        {
            return;
        }

        isGameOver = true;

        GameSession.CurrentLevelScene =
            SceneManager.GetActiveScene().name;

        ActionsManager.Instance?.GameOver();

        Time.timeScale = 1f;

        scenesAdministrator.LoadGameOver();
    }

    #endregion
}