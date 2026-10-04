using System;
using UnityEngine;

public class ActionsManager : MonoBehaviour
{
    public static ActionsManager Instance { get; private set; }

    #region Actions

    public event Action OnPlayerJump;
    public event Action OnPlayerMoved;

    public event Action OnCarPassed;

    public event Action OnButtonClicked;
    public event Action OnButtonHovered;

    public event Action OnGameOver;
    public event Action OnLevelCompleted;

    #endregion


    #region Unity Methods

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    #endregion


    #region Action Invokers

    public void PlayerJump()
    {
        OnPlayerJump?.Invoke();
    }

    public void PlayerMoved()
    {
        OnPlayerMoved?.Invoke();
    }

    public void CarPassed()
    {
        OnCarPassed?.Invoke();
    }

    public void ButtonClicked()
    {
        OnButtonClicked?.Invoke();
    }

    public void ButtonHovered()
    {
        OnButtonHovered?.Invoke();
    }

    public void GameOver()
    {
        OnGameOver?.Invoke();
    }

    public void LevelCompleted()
    {
        OnLevelCompleted?.Invoke();
    }

    #endregion
}