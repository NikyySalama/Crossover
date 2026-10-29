using Unity.Cinemachine;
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

    [SerializeField]
    private TrafficPatternController level2Traffic;

    [SerializeField]
    private LevelProgressController level2Progress;

    [Header("Level 2 Grid Positions")]
    [SerializeField]
    private Transform level2TopLeft;

    [SerializeField]
    private Transform level2TopRight;

    [SerializeField]
    private Transform level2BottomLeft;

    [SerializeField]
    private Transform level2BottomRight;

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

    [SerializeField]
    private GameObject level2Camera;

    [Header("Countdown")]
    [SerializeField]
    private CountdownController countdownController;

    [Header("Level Completion")]
    [SerializeField]
    private LevelFlowSettings levelFlowSettings;

    [Header("Cinemachine")]
    [SerializeField]
    private CinemachineBrain cinemachineBrain;

    private bool transitionRouteCompleted;
    private bool transitionTrafficCompleted;
    private bool level1Completed;
    private bool level2Completed;

    #endregion


    #region Unity Methods

    private void Start()
    {
        SubscribeEvents();

        PrepareLevel1();
        StartLevel1();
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

        level2Traffic.PatternCompleted += 
            OnLevel2Completed;
    }

    private void UnsubscribeEvents()
    {
        level1Traffic.PatternCompleted -=
            OnLevel1IntersectionCompleted;

        transition1To2Traffic.PatternCompleted -=
            OnTransitionTrafficCompleted;

        transitionMovement.TransitionCompleted -=
            OnTransitionRouteCompleted;

        level2Traffic.PatternCompleted -= 
            OnLevel2Completed;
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

        // Stop player input during level completion.
        playerInputManager.enabled = false;

        // Disable destroy zones from the transition.
        transition1To2DestroyZones.SetActive(false);

        // Show LEVEL COMPLETE and play HUD animations.
        ActionsManager.Instance?.LevelCompleted();

        // Continue automatically after completion.
        StartCoroutine(CompleteLevel1Sequence());
    }



    private IEnumerator CompleteLevel1Sequence()
    {
        // Wait while LEVEL COMPLETE is displayed.
        yield return new WaitForSeconds(
            levelFlowSettings.LevelCompleteDuration
        );

        // Hide completion panel.
        level1Progress.HideLevelComplete();

        // Switch Cinemachine cameras.
        transitionCamera.SetActive(false);
        level2Camera.SetActive(true);

        // Allow Cinemachine to process the camera change.
        yield return null;

        // Wait until the camera transition finishes.
        yield return new WaitUntil(
            () => !cinemachineBrain.IsBlending
        );

        // Prepare and start Level 2.
        PrepareLevel2();
        StartLevel2();
    }

    #endregion


    #region Level 2

    private void PrepareLevel2()
    {
        level2Completed = false;

        GameSession.SetState(
            GameplayState.Level2
        );

        // Enable the destroy zones of the second level.
        transition1To2DestroyZones.SetActive(false);
        level2DestroyZones.SetActive(true);

        // Configure the new grid positions.
        gridMovement.ConfigureGrid(
            level2TopLeft,
            level2TopRight,
            level2BottomLeft,
            level2BottomRight
        );

        // Switch back to grid movement.
        movementContext.UseGridMovement();
        gridMovement.enabled = true;

        // Keep the Level 2 camera active.
        level1Camera.SetActive(false);
        transitionCamera.SetActive(false);
        level2Camera.SetActive(true);

        // Reset the HUD for Level 2.
        level2Progress.ResetFromSegment(0);
    }

    private void StartLevel2()
    {
        StartCoroutine(
            StartLevel2Sequence()
        );
    }

    private IEnumerator StartLevel2Sequence()
    {
        // The player cannot move during the countdown.
        playerInputManager.enabled = false;

        yield return countdownController.PlayCountdown();

        // Enable player input.
        playerInputManager.enabled = true;

        // Start the Level 2 traffic pattern.
        level2Traffic.StartPattern();
    }


    private void OnLevel2Completed()
    {
        if (level2Completed)
        {
            return;
        }

        level2Completed = true;

        // Prevent new player inputs.
        playerInputManager.enabled = false;

        // Trigger the existing HUD completion animations.
        ActionsManager.Instance?.LevelCompleted();
    }

    #endregion
}
