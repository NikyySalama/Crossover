using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelHUD : MonoBehaviour
{
    #region Animator States

    private static readonly int LevelCompleteIntro = Animator.StringToHash("LevelCompleteIntro");
    private static readonly int ProgressComplete = Animator.StringToHash("ProgressComplete");
    private static readonly int ProgressWaiting = Animator.StringToHash("Waiting");
    private static readonly int NextLevelIdle = Animator.StringToHash("Idle");
    private static readonly int NextLevelArrived = Animator.StringToHash("Arrived");
    private static readonly int ShowNextLevel = Animator.StringToHash("ShowNextLevel");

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

    [Header("Next Level Intro")]
    [SerializeField]
    private GameObject nextLevelIntroPanel;

    [SerializeField]
    private TMP_Text nextLevelText;

    [SerializeField]
    private Animator nextLevelAnimator;

    [Header("Progress Animation")]
    [SerializeField]
    private Animator progressBarAnimator;

    private int introVersion;

    #endregion


    #region Unity Methods

    private void Start()
    {
        CancelNextLevelIntro();
        HideLevelComplete();
        SubscribeEvents();
    }

    private void OnDisable()
    {
        CancelNextLevelIntro();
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
            ActionsManager.Instance.OnLevelCompleted += ShowLevelComplete;
            ActionsManager.Instance.OnGameWon += CompleteProgress;
        }
    }

    private void UnsubscribeEvents()
    {
        if (ActionsManager.Instance != null)
        {
            ActionsManager.Instance.OnLevelCompleted -= ShowLevelComplete;
            ActionsManager.Instance.OnGameWon -= CompleteProgress;
        }
    }

    #endregion


    #region HUD API

    public void Prepare(int levelNumber)
    {
        CancelNextLevelIntro();
        SetLevel(levelNumber);
        SetProgress(0f);
        HideLevelComplete();

        if (progressBarAnimator != null)
        {
            progressBarAnimator.Play(ProgressWaiting, 0, 0f);
        }
    }

    public void SetProgress(float progress)
    {
        progressBarFill.fillAmount = Mathf.Clamp01(progress);
    }

    public void SetLevel(int levelNumber)
    {
        levelText.text = "LEVEL " + levelNumber;
    }

    public IEnumerator PlayNextLevelIntro(int levelNumber)
    {
        Prepare(levelNumber);

        if (nextLevelIntroPanel == null || nextLevelText == null ||
            nextLevelAnimator == null || nextLevelAnimator.runtimeAnimatorController == null)
        {
            yield break;
        }

        // Prepare invalidates previous intros; their cleanup must not hide this one.
        int version = introVersion;
        nextLevelText.text = levelText.text;
        levelText.enabled = false;
        nextLevelIntroPanel.SetActive(true);
        nextLevelAnimator.ResetTrigger(ShowNextLevel);
        nextLevelAnimator.Play(NextLevelIdle, 0, 0f);
        nextLevelAnimator.Update(0f);
        nextLevelAnimator.SetTrigger(ShowNextLevel);

        try
        {
            // Animation clips own the motion and timing; wait for the final state.
            while (version == introVersion && nextLevelAnimator.isActiveAndEnabled &&
                   nextLevelAnimator.GetCurrentAnimatorStateInfo(0).shortNameHash != NextLevelArrived)
            {
                yield return null;
            }
        }
        finally
        {
            if (version == introVersion)
            {
                HideNextLevelIntro();
            }
        }
    }

    #endregion


    #region Visibility

    private void HideLevelComplete()
    {
        levelCompletePanel.SetActive(false);
    }

    private void CancelNextLevelIntro()
    {
        introVersion++;
        HideNextLevelIntro();
    }

    private void HideNextLevelIntro()
    {
        if (nextLevelAnimator != null && nextLevelAnimator.isActiveAndEnabled)
        {
            nextLevelAnimator.ResetTrigger(ShowNextLevel);
        }

        if (nextLevelIntroPanel != null)
        {
            nextLevelIntroPanel.SetActive(false);
        }

        if (levelText != null)
        {
            levelText.enabled = true;
        }
    }

    #endregion


    #region Listeners

    private void CompleteProgress()
    {
        CancelNextLevelIntro();
        SetProgress(1f);

        if (progressBarAnimator != null)
        {
            progressBarAnimator.Play(ProgressComplete, 0, 0f);
        }
    }

    private void ShowLevelComplete()
    {
        CompleteProgress();

        levelCompletePanel.SetActive(true);

        if (levelCompleteAnimator != null)
        {
            levelCompleteAnimator.Play(LevelCompleteIntro, 0, 0f);
        }
    }

    #endregion
}
