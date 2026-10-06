using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelHUD : MonoBehaviour
{
    #region Properties

    [SerializeField]
    private TMP_Text levelText;

    [SerializeField]
    private Image progressBarFill;

    [SerializeField]
    private GameObject levelCompletePanel;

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
        levelCompletePanel.SetActive(true);
    }

    #endregion
}
