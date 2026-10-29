
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LivesHUD : MonoBehaviour
{
    #region Properties

    [SerializeField]
    private PlayerLives playerLives;

    [SerializeField]
    private Image[] lifeIcons;

    [Header("Life Loss Animation")]
    [Min(0.01f)]
    [SerializeField]
    private float shrinkDuration = 0.35f;

    [Min(1f)]
    [SerializeField]
    private float growScaleMultiplier = 1.3f;

    [Range(0.01f, 0.99f)]
    [SerializeField]
    private float growDurationRatio = 0.5f;

    private int displayedLives = -1;
    private Coroutine[] shrinkCoroutines;
    private Vector3[] originalScales;

    #endregion


    #region Unity Methods

    private void Awake()
    {
        shrinkCoroutines =
            new Coroutine[lifeIcons.Length];

        originalScales =
            new Vector3[lifeIcons.Length];

        for (int i = 0; i < lifeIcons.Length; i++)
        {
            if (lifeIcons[i] != null)
            {
                originalScales[i] =
                    lifeIcons[i].rectTransform.localScale;
            }
        }
    }

    private void Start()
    {
        SubscribeEvents();
        RefreshLives();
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

        ActionsManager.Instance.
            OnPlayerLivesChanged += UpdateLives;
    }

    private void UnsubscribeEvents()
    {
        if (ActionsManager.Instance == null)
        {
            return;
        }

        ActionsManager.Instance.
            OnPlayerLivesChanged -= UpdateLives;
    }

    #endregion


    #region HUD

    private void RefreshLives()
    {
        if (playerLives == null)
        {
            return;
        }

        UpdateLives(
            playerLives.CurrentLives,
            playerLives.MaxLives
        );
    }

    private void UpdateLives(
        int currentLives,
        int maxLives)
    {
        currentLives =
            Mathf.Clamp(currentLives, 0, lifeIcons.Length);

        // Initial synchronization: no animation.
        if (displayedLives < 0)
        {
            SetLivesImmediately(currentLives);
            displayedLives = currentLives;
            return;
        }

        // Animate only the hearts that were lost.
        if (currentLives < displayedLives)
        {
            for (int i = currentLives;
                 i < displayedLives; i++)
            {
                if (lifeIcons[i] == null)
                {
                    continue;
                }

                StopShrinkAnimation(i);

                shrinkCoroutines[i] =
                    StartCoroutine(ShrinkLife(i));
            }
        }
        else if (currentLives > displayedLives)
        {
            // Restore hearts immediately if lives increase.
            SetLivesImmediately(currentLives);
        }

        displayedLives = currentLives;
    }

    private void SetLivesImmediately(int currentLives)
    {
        for (int i = 0; i < lifeIcons.Length; i++)
        {
            if (lifeIcons[i] == null)
            {
                continue;
            }

            StopShrinkAnimation(i);

            lifeIcons[i].rectTransform.localScale =
                originalScales[i];

            lifeIcons[i].enabled =
                i < currentLives;
        }
    }

    #endregion


    #region Animations


    private IEnumerator ShrinkLife(int index)
    {
        Image icon = lifeIcons[index];
        RectTransform rectTransform = icon.rectTransform;

        Vector3 initialScale = rectTransform.localScale;

        Vector3 enlargedScale = initialScale * growScaleMultiplier;

        float growDuration = shrinkDuration * growDurationRatio;

        float shrinkPhaseDuration = shrinkDuration - growDuration;

        float elapsed = 0f;

        icon.enabled = true;

        // Phase 1: Grow slightly
        while (elapsed < growDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsed / growDuration
            );

            progress = Mathf.SmoothStep(0f, 1f, progress);

            rectTransform.localScale = Vector3.Lerp(
                initialScale,
                enlargedScale,
                progress
            );

            yield return null;
        }

        rectTransform.localScale = enlargedScale;

        // Phase 2: Shrink until disappearing
        elapsed = 0f;

        while (elapsed < shrinkPhaseDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsed / shrinkPhaseDuration
            );

            progress = Mathf.SmoothStep(0f, 1f, progress);

            rectTransform.localScale = Vector3.Lerp(
                enlargedScale,
                Vector3.zero,
                progress
            );

            yield return null;
        }

        rectTransform.localScale = originalScales[index];
        icon.enabled = false;

        shrinkCoroutines[index] = null;
    }

    private void StopShrinkAnimation(int index)
    {
        if (shrinkCoroutines[index] != null)
        {
            StopCoroutine(shrinkCoroutines[index]);
            shrinkCoroutines[index] = null;
        }
    }

    #endregion
}
