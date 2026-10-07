using System.Collections;
using UnityEngine;

public class LevelFlowManager : MonoBehaviour
{
    #region Properties

    [Header("Level 1")]
    [SerializeField]
    private TrafficPatternController level1Traffic;

    [SerializeField]
    private LevelProgressController level1Progress;

    [Header("Transition 1 to 2")]
    [SerializeField]
    private TrafficPatternController transition1To2Traffic;

    [SerializeField]
    private GameObject transition1To2DestroyZones;

    [SerializeField]
    private TransitionRoute transition1To2Route;

    [Header("Level 2")]
    [SerializeField]
    private GameObject level2DestroyZones;

    [Header("Player")]
    [SerializeField]
    private PlayerMovementContext movementContext;

    [SerializeField]
    private GridMovement gridMovement;

    [SerializeField]
    private TransitionMovement transitionMovement;

    [SerializeField]
    private PlayerInputManager playerInputManager;

    [Header("Cameras")]
    [SerializeField]
    private GameObject level1Camera;

    [SerializeField]
    private GameObject transitionCamera;

    [Header("Counrdown")]
    [SerializeField]
    private CountdownController countdownController;

    private bool transitionRouteCompleted;
    private bool transitionTrafficCompleted;
    private bool level1Completed;

    #endregion


    #region Unity Methods

    private void Start()
    {
        SubscribeEvents();
        StartCurrentState();
    }

    private void OnDestroy()
    {
        UnsubscribeEvents();
    }

    #endregion


    #region Subscriptions

    private void SubscribeEvents()
    {
        level1Traffic.PatternCompleted +=
            OnLevel1IntersectionCompleted;

        transition1To2Traffic.PatternCompleted +=
            OnTransitionTrafficCompleted;

        transitionMovement.TransitionCompleted +=
            OnTransitionRouteCompleted;
    }

    private void UnsubscribeEvents()
    {
        level1Traffic.PatternCompleted -=
            OnLevel1IntersectionCompleted;

        transition1To2Traffic.PatternCompleted -=
            OnTransitionTrafficCompleted;

        transitionMovement.TransitionCompleted -=
            OnTransitionRouteCompleted;
    }

    #endregion


    #region State Management

    private void StartCurrentState()
    {
        switch (GameSession.CurrentState)
        {
            case GameplayState.Level1:
                PrepareLevel1();
                StartLevel1();
                break;

            case GameplayState.Transition1To2:
                PrepareTransition1To2();
                StartTransition1To2();
                break;

            case GameplayState.Level2:
                Debug.Log("Level 2 is not implemented yet.");
                break;

            default:
                Debug.LogWarning(
                    "Unsupported gameplay state: " +
                    GameSession.CurrentState
                );
                break;
        }
    }

    #endregion


    #region Level 1

    private void PrepareLevel1()
    {
        gridMovement.enabled = true;
        movementContext.UseGridMovement();

        level1Camera.SetActive(true);
        transitionCamera.SetActive(false);

        transition1To2DestroyZones.SetActive(false);
        level2DestroyZones.SetActive(false);

        level1Progress.ResetFromSegment(0);
    }

    private void StartLevel1()
    {
        StartCoroutine(
            StartLevel1Sequence()
        );
    }

    private IEnumerator StartLevel1Sequence()
    {
        GameSession.SetState(
            GameplayState.Level1
        );

        playerInputManager.enabled = false;

        yield return countdownController.PlayCountdown();

        playerInputManager.enabled = true;

        level1Traffic.StartPattern();
    }

    private void OnLevel1IntersectionCompleted()
    {
        StartCoroutine(
            StartTransitionWhenPlayerIsReady()
        );
    }

    private IEnumerator StartTransitionWhenPlayerIsReady()
    {
        yield return new WaitUntil(
            () => !gridMovement.IsBusy
        );

        PrepareTransition1To2();
        StartTransition1To2();
    }

    #endregion


    #region Transition 1 To 2

    private void PrepareTransition1To2()
    {
        gridMovement.enabled = false;
        movementContext.UseTransitionMovement();

        level1Camera.SetActive(false);
        transitionCamera.SetActive(true);

        level2DestroyZones.SetActive(false);
        transition1To2DestroyZones.SetActive(true);

        level1Progress.ResetFromSegment(1);
    }

    private void StartTransition1To2()
    {
        GameSession.SetState(
            GameplayState.Transition1To2
        );

        transitionRouteCompleted = false;
        transitionTrafficCompleted = false;
        level1Completed = false;

        transitionMovement.StartTransition(
            transition1To2Route
        );

        transition1To2Traffic.StartPattern();
    }

    private void OnTransitionRouteCompleted()
    {
        transitionRouteCompleted = true;
        TryCompleteLevel1();
    }

    private void OnTransitionTrafficCompleted()
    {
        transitionTrafficCompleted = true;
        TryCompleteLevel1();
    }

    private void TryCompleteLevel1()
    {
        if (level1Completed ||
            !transitionRouteCompleted ||
            !transitionTrafficCompleted)
        {
            return;
        }

        level1Completed = true;

        transition1To2DestroyZones.SetActive(false);
        level2DestroyZones.SetActive(true);

        ActionsManager.Instance?.LevelCompleted();

        // Next step:
        // PrepareLevel2();
        // StartLevel2();
    }

    #endregion
}
