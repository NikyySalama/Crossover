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
    private int levelNumber = 1;

    #endregion


    #region Unity Methods

    private void Start()
    {
        levelText.text = "LEVEL " + levelNumber;

        SetProgress(0f);
    }

    #endregion


    #region Methods

    public void SetProgress(float progress)
    {
        progressBarFill.fillAmount = Mathf.Clamp01(progress);
    }

    #endregion
}