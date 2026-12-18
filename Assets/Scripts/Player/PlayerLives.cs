using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Player))]
public class PlayerLives : MonoBehaviour
{
    #region Properties

    [Header("Damage Feedback")]
    [SerializeField]
    private Transform visualRoot;

    private Player player;
    private Renderer[] renderers;

    private Coroutine blinkCoroutine;

    public int CurrentLives { get; private set; }

    public int MaxLives => player.Stats.MaxLives;

    public bool IsInvulnerable { get; private set; }

    #endregion


    #region Unity Methods

    private void Awake()
    {
        player = GetComponent<Player>();

        if (player.Stats == null)
        {
            Debug.LogError(
                "PlayerLives requires PlayerStats.",
                this
            );

            enabled = false;
            return;
        }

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
        TakeHit(Vector3.zero);
    }

    public void TakeHit(Vector3 impactDirection)
    {
        if (IsInvulnerable ||
            CurrentLives <= 0 ||
            (GameManager.Instance != null && GameManager.Instance.IsGameWon))
        {
            return;
        }

        CurrentLives--;

        NotifyLivesChanged();

        if (CurrentLives <= 0)
        {
            GameManager.Instance?.GameOver(impactDirection);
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

    public void CaughtByTornado(Vector3 center, Vector3 travelDirection)
    {
        if (CurrentLives <= 0 || GameManager.Instance == null ||
            GameManager.Instance.IsGameWon || GameManager.Instance.IsGameOver) return;
        if (blinkCoroutine != null) StopCoroutine(blinkCoroutine);
        blinkCoroutine = null;
        IsInvulnerable = false;
        SetVisible(true);
        CurrentLives = 0;
        NotifyLivesChanged();
        GameManager.Instance.GameOverFromTornado(center, travelDirection);
    }

    private IEnumerator InvulnerabilityRoutine()
    {
        IsInvulnerable = true;

        float elapsedTime = 0f;
        bool isVisible = false;

        while (elapsedTime <
               player.Stats.InvulnerabilityDuration)
        {
            SetVisible(isVisible);

            isVisible = !isVisible;

            yield return new WaitForSeconds(
                player.Stats.BlinkInterval
            );

            elapsedTime += player.Stats.BlinkInterval;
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
