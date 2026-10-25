using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Player))]
public class PlayerLives : MonoBehaviour
{
    #region Properties

    [Header("Damage Feedback")]
    [SerializeField]
    private Transform visualRoot;

    [SerializeField]
    private float invulnerabilityDuration = 1.5f;

    [SerializeField]
    private float blinkInterval = 0.12f;

    private Player player;
    private Renderer[] renderers;

    private Coroutine blinkCoroutine;

    public int CurrentLives { get; private set; }

    public int MaxLives =>
        player != null &&
        player.Stats != null
            ? player.Stats.MaxLives
            : 3;

    public bool IsInvulnerable { get; private set; }

    #endregion


    #region Unity Methods

    private void Awake()
    {
        player = GetComponent<Player>();

        if (visualRoot == null)
        {
            visualRoot = transform;
        }

        renderers =
            visualRoot.GetComponentsInChildren<Renderer>(
                true
            );

        CurrentLives = MaxLives;
    }

    private void Start()
    {
        NotifyLivesChanged();
    }

    #endregion


    #region Damage

    public void TakeHit()
    {
        if (IsInvulnerable ||
            CurrentLives <= 0)
        {
            return;
        }

        CurrentLives--;

        NotifyLivesChanged();

        if (CurrentLives <= 0)
        {
            GameManager.Instance?.GameOver();
            return;
        }

        ActionsManager.Instance?.PlayerHit();

        blinkCoroutine =
            StartCoroutine(
                InvulnerabilityRoutine()
            );
    }

    #endregion


    #region Invulnerability

    private IEnumerator InvulnerabilityRoutine()
    {
        IsInvulnerable = true;

        float elapsedTime = 0f;
        bool isVisible = false;

        while (elapsedTime <
               invulnerabilityDuration)
        {
            SetVisible(isVisible);

            isVisible = !isVisible;

            yield return new WaitForSeconds(
                blinkInterval
            );

            elapsedTime += blinkInterval;
        }

        SetVisible(true);

        IsInvulnerable = false;
        blinkCoroutine = null;
    }

    private void SetVisible(bool isVisible)
    {
        foreach (Renderer playerRenderer
                 in renderers)
        {
            if (playerRenderer != null)
            {
                playerRenderer.enabled =
                    isVisible;
            }
        }
    }

    #endregion


    #region Events

    private void NotifyLivesChanged()
    {
        ActionsManager.Instance?.
            PlayerLivesChanged(
                CurrentLives,
                MaxLives
            );
    }

    #endregion
}