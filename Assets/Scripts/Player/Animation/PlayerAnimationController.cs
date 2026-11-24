
using UnityEngine;

[RequireComponent(typeof(GridMovement))]
[RequireComponent(typeof(TransitionMovement))]
public class PlayerAnimationController : MonoBehaviour
{
    #region Animator Parameters

    private static readonly int IsMoving =
        Animator.StringToHash("IsMoving");

    private static readonly int IsRunning =
        Animator.StringToHash("IsRunning");

    private static readonly int IsJumping =
        Animator.StringToHash("IsJumping");

    private static readonly int Hit =
        Animator.StringToHash("Hit");

    private static readonly int Victory =
        Animator.StringToHash("Victory");

    private static readonly int Defeat =
        Animator.StringToHash("Defeat");

    #endregion


    #region Components

    [Header("Animator")]
    [SerializeField]
    private Animator animator;

    private GridMovement gridMovement;
    private TransitionMovement transitionMovement;
    private bool isDefeated;

    #endregion


    #region Unity Methods

    private void Awake()
    {
        gridMovement = GetComponent<GridMovement>();
        transitionMovement = GetComponent<TransitionMovement>();

        if (animator == null)
        {
            Debug.LogError(
                "PlayerAnimationController: Animator not assigned.",
                this
            );

            enabled = false;
        }
    }

    private void Update()
    {
        if (!isDefeated)
        {
            UpdateAnimationState();
        }
    }


    private void Start()
    {
        if (ActionsManager.Instance != null)
        {
            ActionsManager.Instance.OnPlayerHit += HandlePlayerHit;
            ActionsManager.Instance.OnGameWon += HandleGameWon;
            ActionsManager.Instance.OnGameOver += HandleGameOver;
        }
    }

    private void OnDestroy()
    {
        if (ActionsManager.Instance != null)
        {
            ActionsManager.Instance.OnPlayerHit -= HandlePlayerHit;
            ActionsManager.Instance.OnGameWon -= HandleGameWon;
            ActionsManager.Instance.OnGameOver -= HandleGameOver;
        }
    }

    #endregion


    #region Animation State

    private void UpdateAnimationState()
    {
        bool isInTransition = transitionMovement.IsActive;

        bool isJumping = isInTransition
            ? transitionMovement.IsJumping
            : gridMovement.IsJumping;

        bool isRunning = isInTransition;

        bool isMoving = !isInTransition && gridMovement.IsMoving;

        animator.SetBool(IsJumping, isJumping);
        animator.SetBool(IsRunning, isRunning);
        animator.SetBool(IsMoving, isMoving);
    }

    #endregion

    private void HandlePlayerHit()
    {
        animator.SetTrigger(Hit);
    }

    private void HandleGameWon()
    {
        animator.SetTrigger(Victory);
    }

    private void HandleGameOver()
    {
        isDefeated = true;
        animator.ResetTrigger(Hit);
        animator.SetBool(IsMoving, false);
        animator.SetBool(IsRunning, false);
        animator.SetBool(IsJumping, false);
        animator.SetTrigger(Defeat);
    }
}
