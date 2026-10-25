
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelHUD : MonoBehaviour
{
    #region Animator States

    private static readonly int LevelCompleteIntro =
        Animator.StringToHash("LevelCompleteIntro");

    private static readonly int ProgressComplete =
        Animator.StringToHash("ProgressComplete");

    private static readonly int ProgressWaiting =
        Animator.StringToHash("Waiting");

    #endregion


    #region Properties

    [SerializeField]
    private TMP_Text levelText;

    [SerializeField]
    private Image progressBarFill;

    [Header("Level Complete")]
    [SerializeField]
    private GameObject levelCompletePanel;

    [SerializeField]
    private Animator levelCompleteAnimator;

    [Header("Progress Animation")]
    [SerializeField]
    private Animator progressBarAnimator;

    #endregion


    #region Unity Methods

    private void Start()
    {
        HideLevelComplete();
        SubscribeEvents();
    }

    private void OnDestroy()
    {
        UnsubscribeEvents();
    }

    #endregion


    #region Subscriptions

    private void SubscribeEvents()
    {
        if (ActionsManager.Instance != null)
        {
            ActionsManager.Instance.OnLevelCompleted +=
                ShowLevelComplete;
        }
    }

    private void UnsubscribeEvents()
    {
        if (ActionsManager.Instance != null)
        {
            ActionsManager.Instance.OnLevelCompleted -=
                ShowLevelComplete;
        }
    }

    #endregion


    #region HUD API

    public void Prepare(int levelNumber)
    {
        SetLevel(levelNumber);
        SetProgress(0f);
        HideLevelComplete();

        if (progressBarAnimator != null)
        {
            progressBarAnimator.Play(
                ProgressWaiting, 0, 0f
            );
        }
    }

    public void SetProgress(float progress)
    {
        progressBarFill.fillAmount =
            Mathf.Clamp01(progress);
    }

    public void SetLevel(int levelNumber)
    {
        levelText.text =
            "LEVEL " + levelNumber;
    }

    public void HideLevelComplete()
    {
        levelCompletePanel.SetActive(false);
    }

    #endregion


    #region Listeners

    private void ShowLevelComplete()
    {
        // Asegurar que visualmente esté completa.
        SetProgress(1f);

        // Reproducir la animación de la barra.
        if (progressBarAnimator != null)
        {
            progressBarAnimator.Play(
                ProgressComplete, 0, 0f
            );
        }

        // Mostrar y animar LEVEL COMPLETE.
        levelCompletePanel.SetActive(true);

        if (levelCompleteAnimator != null)
        {
            levelCompleteAnimator.Play(
                LevelCompleteIntro, 0, 0f
            );
        }
    }

    #endregion
}