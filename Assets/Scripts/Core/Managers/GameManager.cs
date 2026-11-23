using UnityEngine;

public class GameManager : MonoBehaviour
{
    #region Singleton

    public static GameManager Instance { get; private set; }

    #endregion


    #region Properties

    [SerializeField]
    private ScenesAdministrator scenesAdministrator;

    public bool IsGamePaused { get; private set; }
    public bool IsGameWon { get; private set; }

    private bool isGameOver;

    #endregion


    #region Unity Methods

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (ActionsManager.Instance != null)
        {
            ActionsManager.Instance.OnGameWon += HandleGameWon;
        }
    }

    private void Update()
    {
        HandlePauseInput();
        HandleMenuInput();
    }

    private void OnDestroy()
    {
        if (ActionsManager.Instance != null)
        {
            ActionsManager.Instance.OnGameWon -= HandleGameWon;
        }

        if (Instance == this)
        {
            Instance = null;
        }
    }

    #endregion


    #region Input

    private void HandlePauseInput()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            TogglePause();
        }
    }

    private void HandleMenuInput()
    {
        if (!Input.GetKeyDown(KeyCode.Escape))
        {
            return;
        }

        ResumeGame();
        scenesAdministrator.LoadMenu();
    }

    #endregion


    #region Game State

    public void TogglePause()
    {
        if (IsGameWon)
        {
            return;
        }

        IsGamePaused = !IsGamePaused;
        Time.timeScale = IsGamePaused ? 0f : 1f;
    }

    public void GameOver()
    {
        if (isGameOver || IsGameWon)
        {
            return;
        }

        isGameOver = true;
        ResumeGame();

        ActionsManager.Instance?.GameOver();
        scenesAdministrator.LoadGameOver();
    }

    private void ResumeGame()
    {
        IsGamePaused = false;
        Time.timeScale = 1f;
    }

    private void HandleGameWon()
    {
        IsGameWon = true;
        ResumeGame();
    }

    #endregion
}
