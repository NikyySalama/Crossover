using UnityEngine;
using UnityEngine.UI;

public class LivesHUD : MonoBehaviour
{
    #region Properties

    [SerializeField]
    private PlayerLives playerLives;

    [SerializeField]
    private Image[] lifeIcons;

    #endregion


    #region Unity Methods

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
            OnPlayerLivesChanged +=
            UpdateLives;
    }

    private void UnsubscribeEvents()
    {
        if (ActionsManager.Instance == null)
        {
            return;
        }

        ActionsManager.Instance.
            OnPlayerLivesChanged -=
            UpdateLives;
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
        for (int i = 0;
             i < lifeIcons.Length;
             i++)
        {
            if (lifeIcons[i] == null)
            {
                continue;
            }

            lifeIcons[i].enabled =
                i < currentLives;
        }
    }

    #endregion
}