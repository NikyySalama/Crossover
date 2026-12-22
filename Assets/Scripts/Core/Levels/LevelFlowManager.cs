using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class LevelFlowManager : MonoBehaviour
{
    #region Properties

    [Header("Stages")]
    [SerializeField]
    private List<StageDefinition> stages;

    [Header("Player")]
    [SerializeField]
    private PlayerMovementContext movementContext;

    [SerializeField]
    private GridMovement gridMovement;

    [SerializeField]
    private TransitionMovement transitionMovement;

    [SerializeField]
    private PlayerInputManager playerInputManager;

    [Header("Countdown")]
    [SerializeField]
    private CountdownController countdownController;

    [Header("Level Completion")]
    [SerializeField]
    private LevelFlowSettings levelFlowSettings;

    [Header("Cinemachine")]
    [SerializeField]
    private CinemachineBrain cinemachineBrain;

    private StageDefinition currentStage;

    private LevelProgressController activeLevelProgress;

    private bool trafficCompleted;
    private bool routeCompleted;

    #endregion


    #region Unity Methods

    private void Start()
    {
        if (!ValidateConfiguration())
        {
            enabled = false;
            return;
        }

        SubscribeEvents();
        StartCoroutine(RunGameSequence());
    }

    private void OnDestroy()
    {
        UnsubscribeEvents();
    }

    #endregion


    #region Initialization

    private bool ValidateConfiguration()
    {
        if (stages == null || stages.Count == 0)
        {
            Debug.LogError(
                "LevelFlowManager: No stages configured.",
                this
            );

            return false;
        }

        if (movementContext == null ||
            gridMovement == null ||
            transitionMovement == null ||
            playerInputManager == null ||
            countdownController == null ||
            levelFlowSettings == null ||
            cinemachineBrain == null)
        {
            Debug.LogError(
                "LevelFlowManager: Missing required reference.",
                this
            );

            return false;
        }

        foreach (StageDefinition stage in stages)
        {
            if (stage == null ||
                stage.Traffic == null ||
                stage.Camera == null ||
                stage.LevelProgress == null)
            {
                Debug.LogError(
                    "LevelFlowManager: Invalid stage configuration.",
                    this
                );

                return false;
            }

            if (stage.Type == StageType.Intersection &&
                stage.GridLayout == null)
            {
                Debug.LogError(
                    "LevelFlowManager: Intersection requires GridLayout.",
                    stage
                );

                return false;
            }

            if (stage.Type == StageType.Transition &&
                (stage.Route == null ||
                 stage.Route.Waypoints == null ||
                 stage.Route.Waypoints.Count < 2))
            {
                Debug.LogError(
                    "LevelFlowManager: Transition requires a valid route.",
                    stage
                );

                return false;
            }

            if (stage.ProgressSegmentIndex < 0)
            {
                Debug.LogError(
                    "LevelFlowManager: Invalid progress segment index.",
                    stage
                );

                return false;
            }
        }

        return true;
    }

    #endregion


    #region Subscriptions

    private void SubscribeEvents()
    {
        transitionMovement.TransitionCompleted +=
            OnTransitionCompleted;

        if (ActionsManager.Instance != null)
        {
            ActionsManager.Instance.OnGameOver += StopGameSequence;
        }
    }

    private void UnsubscribeEvents()
    {
        if (ActionsManager.Instance != null)
        {
            ActionsManager.Instance.OnGameOver -= StopGameSequence;
        }

        if (transitionMovement != null)
        {
            transitionMovement.TransitionCompleted -=
                OnTransitionCompleted;
        }

        if (currentStage != null &&
            currentStage.Traffic != null)
        {
            currentStage.Traffic.PatternCompleted -=
                OnTrafficCompleted;
        }
    }

    #endregion


    #region Game Sequence

    private IEnumerator RunGameSequence()
    {
        playerInputManager.enabled = false;

        int firstStageIndex = 0;
#if UNITY_EDITOR
        int previewLevel = UnityEditor.SessionState.GetInt("Crossover.PreviewLevel", 1);
        if (previewLevel > 1)
        {
            int index = stages.FindIndex(stage => stage.Type == StageType.Intersection &&
                stage.LevelProgress.LevelNumber == previewLevel);
            if (index >= 0)
            {
                firstStageIndex = index;
                // Let GridMovement.Start finish before positioning and configuring the preview.
                yield return null;
                gridMovement.GetComponent<Rigidbody>().position = stages[index].GridLayout.TopLeft.position;
                gridMovement.ConfigureGrid(stages[index].GridLayout);
            }
        }
#endif

        for (int i = firstStageIndex; i < stages.Count; i++)
        {
            StageDefinition stage = stages[i];

            if (i > firstStageIndex)
            {
                yield return PrepareCameraChange(stage);
            }

            PrepareStage(stage, i == 0);

            StageDefinition followingStage = i + 1 < stages.Count ? stages[i + 1] : null;
            yield return RunStage(stage, followingStage);

            if (stage.CompletesLevel || i == stages.Count - 1)
            {
                StageDefinition nextStage = i + 1 < stages.Count
                    ? stages[i + 1]
                    : null;

                yield return CompleteLevel(stage, nextStage);

                if (i == stages.Count - 1)
                {
                    yield break;
                }
            }
        }

        playerInputManager.enabled = false;
    }

    private IEnumerator RunStage(StageDefinition stage, StageDefinition followingStage)
    {
        trafficCompleted = false;
        routeCompleted = false;

        if (stage.Type == StageType.Intersection)
        {
            playerInputManager.enabled = false;

            yield return new WaitUntil(() => !gridMovement.IsBusy);

            yield return countdownController.PlayCountdown();

            playerInputManager.enabled = true;

            stage.Traffic.PatternCompleted +=
                OnTrafficCompleted;

            // Fill the next stretch before the final spawns and intersection clearance.
            System.Action startFollowingTraffic = () => StartFollowingTraffic(stage, followingStage);
            stage.Traffic.SpawningFinishing += startFollowingTraffic;

            stage.Traffic.StartPattern(levelFlowSettings.TransitionTrafficLeadTime);

            try
            {
                yield return new WaitUntil(() => trafficCompleted);
            }
            finally
            {
                stage.Traffic.SpawningFinishing -= startFollowingTraffic;
            }

            stage.Traffic.PatternCompleted -=
                OnTrafficCompleted;

            playerInputManager.enabled = false;
            EventQueueManager.Instance?.ClearMovementCommands();

            yield return new WaitUntil(
                () => !gridMovement.IsBusy
            );
        }
        else
        {
            playerInputManager.enabled = false;

            transitionMovement.StartTransition(
                stage.Route
            );

            yield return new WaitUntil(() => !transitionMovement.IsEnteringRoute);
            playerInputManager.enabled = true;

            stage.Traffic.StartPattern();

            yield return new WaitUntil(
                () => routeCompleted
            );

            // Reaching the route endpoint completes the transition.
            // Remaining vehicles belong to the stretch the player has left.
            stage.Traffic.StopAndRetirePattern();

            playerInputManager.enabled = false;
            EventQueueManager.Instance?.ClearMovementCommands();
        }
    }

    #endregion


    #region Stage Preparation


    private void StartFollowingTraffic(StageDefinition stage, StageDefinition followingStage)
    {
        if (stage.CompletesLevel || followingStage == null || followingStage.Type != StageType.Transition)
        {
            return;
        }

        if (followingStage.DestroyZones != null)
        {
            followingStage.DestroyZones.SetActive(true);
        }

        followingStage.Traffic.StartPattern();
    }


    private void PrepareStage(
        StageDefinition stage,
        bool isFirstStage)
    {
        currentStage = stage;

        GameSession.SetState(
            stage.GameplayState
        );

        ConfigureDestroyZones(stage);
        ConfigureCamera(stage);

        if (stage.Type == StageType.Intersection)
        {
            PrepareIntersection(stage, isFirstStage);
        }
        else
        {
            PrepareTransition();
        }

        ConfigureLevelProgress(stage);
    }

    private void ConfigureLevelProgress(
        StageDefinition stage)
    {
        LevelProgressController nextProgress =
            stage.LevelProgress;

        if (activeLevelProgress != nextProgress)
        {
            if (activeLevelProgress != null)
            {
                activeLevelProgress.Deactivate();
            }

            activeLevelProgress = nextProgress;

            activeLevelProgress.Activate(
                stage.ProgressSegmentIndex
            );
        }
        else
        {
            activeLevelProgress.ResetFromSegment(
                stage.ProgressSegmentIndex
            );
        }
    }

    private void PrepareIntersection(
        StageDefinition stage,
        bool isFirstStage)
    {
        if (!isFirstStage)
        {
            gridMovement.ConfigureGrid(
                stage.GridLayout
            );
        }

        movementContext.UseGridMovement();
        gridMovement.enabled = true;
    }

    private void PrepareTransition()
    {
        gridMovement.enabled = false;
        movementContext.UseTransitionMovement();
    }

    private void ConfigureDestroyZones(
        StageDefinition activeStage)
    {
        foreach (StageDefinition stage in stages)
        {
            if (stage.DestroyZones != null)
            {
                stage.DestroyZones.SetActive(false);
            }
        }

        if (activeStage.DestroyZones != null)
        {
            activeStage.DestroyZones.SetActive(true);
        }
    }

    private void ConfigureCamera(
        StageDefinition activeStage)
    {
        foreach (StageDefinition stage in stages)
        {
            stage.Camera.SetActive(
                stage == activeStage
            );
        }
    }

    #endregion


    #region Camera Transition

    private IEnumerator PrepareCameraChange(
        StageDefinition nextStage)
    {
        playerInputManager.enabled = false;

        if (currentStage == null ||
            !currentStage.CompletesLevel)
        {
            yield break;
        }

        ConfigureCamera(nextStage);

        // Allow Cinemachine to detect the camera change.
        yield return null;

        // Wait for the current Cinemachine blend.
        yield return new WaitUntil(
            () => !cinemachineBrain.IsBlending
        );
    }

    #endregion


    #region Level Completion

    private IEnumerator CompleteLevel(
        StageDefinition stage,
        StageDefinition nextStage)
    {
        playerInputManager.enabled = false;

        if (stage.DestroyZones != null)
        {
            stage.DestroyZones.SetActive(false);
        }

        if (nextStage == null)
        {
            ActionsManager.Instance?.GameWon();
            yield break;
        }

        ActionsManager.Instance?.LevelCompleted();

        yield return new WaitForSeconds(
            levelFlowSettings.LevelCompleteDuration
        );

        yield return stage.LevelProgress.PlayNextLevelIntro(
            nextStage.LevelProgress.LevelNumber
        );
    }

    #endregion


    #region Event Listeners

    private void StopGameSequence()
    {
        StopAllCoroutines();
        playerInputManager.enabled = false;
        EventQueueManager.Instance?.ClearMovementCommands();
        countdownController.CancelCountdown();

        foreach (StageDefinition stage in stages)
        {
            stage.Traffic.StopPattern();
        }

        if (activeLevelProgress != null)
        {
            activeLevelProgress.Deactivate();
        }
    }

    private void OnTrafficCompleted()
    {
        if (currentStage != null)
        {
            trafficCompleted = true;
        }
    }

    private void OnTransitionCompleted()
    {
        if (currentStage != null &&
            currentStage.Type == StageType.Transition)
        {
            routeCompleted = true;
        }
    }

    #endregion
}
