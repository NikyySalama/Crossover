using System;
using UnityEngine;

public class ActionsManager : MonoBehaviour
{
    #region Singleton

    public static ActionsManager Instance { get; private set; }

    #endregion


    #region Actions

    public event Action OnPlayerJump;
    public event Action OnPlayerMoved;
    public event Action OnPlayerHit;

    public event Action OnButtonClicked;
    public event Action OnButtonHovered;

    public event Action OnGameOver;
    public event Action OnGameWon;
    public event Action OnLevelCompleted;
    public event Action OnLevelTextShrinking;

    public event Action OnCountdownTick;
    public event Action OnCountdownGo;

    public event Action<int, int> OnPlayerLivesChanged;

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
        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    #endregion


    #region Action Invokers

    public void PlayerJump() =>
        OnPlayerJump?.Invoke();

    public void PlayerMoved() =>
        OnPlayerMoved?.Invoke();

    public void PlayerHit() =>
        OnPlayerHit?.Invoke();

    public void ButtonClicked() =>
        OnButtonClicked?.Invoke();

    public void ButtonHovered() =>
        OnButtonHovered?.Invoke();

    public void GameOver() =>
        OnGameOver?.Invoke();

    public void GameWon() =>
        OnGameWon?.Invoke();

    public void LevelCompleted() =>
        OnLevelCompleted?.Invoke();

    public void LevelTextShrinking() =>
        OnLevelTextShrinking?.Invoke();

    public void CountdownTick() =>
        OnCountdownTick?.Invoke();

    public void CountdownGo() =>
        OnCountdownGo?.Invoke();

    public void PlayerLivesChanged(int currentLives, int maxLives) =>
        OnPlayerLivesChanged?.Invoke(currentLives, maxLives);

    #endregion
}
