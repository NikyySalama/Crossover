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

    [SerializeField]
    private int levelNumber = 1;

    #endregion


    #region Unity Methods

    private void Start()
    {
        levelText.text = "LEVEL " + levelNumber;

        SetProgress(0f);

        levelCompletePanel.SetActive(false);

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
        if (ActionsManager.Instance == null)
        {
            return;
        }

        ActionsManager.Instance.OnLevelCompleted +=
            ShowLevelComplete;
    }

    private void UnsubscribeEvents()
    {
        if (ActionsManager.Instance == null)
        {
            return;
        }

        ActionsManager.Instance.OnLevelCompleted -=
            ShowLevelComplete;
    }

    #endregion

    #region Progress

    public void SetProgress(float progress)
    {
        progressBarFill.fillAmount = Mathf.Clamp01(progress);
    }

    public void SetLevel(int level)
    {
        levelNumber = level;

        levelText.text =
                "LEVEL " + levelNumber;
    }

    #endregion

    #region Level Complete

    private void ShowLevelComplete()
    {
        levelCompletePanel.SetActive(true);
    }

    #endregion
}