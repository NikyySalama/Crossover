using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    #region Singleton

    public static GameManager Instance { get; private set; }

    #endregion


    #region Properties

    [SerializeField]
    private ScenesAdministrator scenesAdministrator;

    [Header("Defeat Sequence")]
    [SerializeField]
    private PlayerDefeatPhysics playerDefeatPhysics;

    [SerializeField, Min(0.1f)]
    private float defeatDuration = 2.5f;

    public bool IsGamePaused { get; private set; }
    public bool IsGameWon { get; private set; }

    public bool IsGameOver { get; private set; }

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
        if (IsGameWon || IsGameOver)
        {
            return;
        }

        IsGamePaused = !IsGamePaused;
        Time.timeScale = IsGamePaused ? 0f : 1f;
    }

    public void GameOver(Vector3 impactDirection)
    {
        BeginGameOver(impactDirection, false, Vector3.zero);
    }

    public void GameOverFromTornado(Vector3 center, Vector3 travelDirection)
    {
        BeginGameOver(travelDirection, true, center);
    }

    private void BeginGameOver(Vector3 impactDirection, bool tornado, Vector3 tornadoCenter)
    {
        if (IsGameOver || IsGameWon)
        {
            return;
        }

        IsGameOver = true;
        ResumeGame();

        ActionsManager.Instance?.GameOver();
        if (tornado) playerDefeatPhysics.PlayTornado(tornadoCenter, impactDirection);
        else playerDefeatPhysics.Play(impactDirection);
        StartCoroutine(FinishGameOver());
    }

    private IEnumerator FinishGameOver()
    {
        yield return new WaitForSeconds(defeatDuration);

        scenesAdministrator.LoadGameOver();
    }

    private void ResumeGame()
    {
        IsGamePaused = false;
        Time.timeScale = 1f;
    }

    private void HandleGameWon()
    {
        if (IsGameOver)
        {
            return;
        }

        IsGameWon = true;
        ResumeGame();
    }

    #endregion
}
