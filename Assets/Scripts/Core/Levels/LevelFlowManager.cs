using System.Collections;
using UnityEngine;

public class LevelFlowManager : MonoBehaviour
{
    #region Properties

    [Header("Level 1")]

    [SerializeField]
    private TrafficPatternController level1Traffic;

    [Header("Transition 1 to 2")]

    [SerializeField]
    private TrafficPatternController transition1To2Traffic;

    [SerializeField]
    private GameObject transition1To2DestroyZones;

    [Header("Level 2")]

    [SerializeField]
    private GameObject level2DestroyZones;

    [Header("Player")]

    [SerializeField]
    private PlayerInputManager playerInputManager;

    [SerializeField]
    private GridMovement gridMovement;

    [SerializeField]
    private TransitionInputController transitionInputController;

    [SerializeField]
    private TransitionMovement transitionMovement;


    [Header("Transitions")]

    [SerializeField]
    private TransitionRoute transition1To2Route;

    [Header("Cameras")]

    [SerializeField]
    private GameObject level1Camera;

    [SerializeField]
    private GameObject transitionCamera;

    [Header("HUD")]

    [SerializeField]
    private LevelHUD levelHUD;


    private int level1CompletedSteps;
    private int transition1To2CompletedSteps;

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
            OnLevel1PatternCompleted;

        level1Traffic.ProgressChanged +=
            OnLevel1ProgressChanged;

        transition1To2Traffic.ProgressChanged +=
            OnTransition1To2ProgressChanged;

        transitionMovement.TransitionCompleted +=
            OnTransition1To2Completed;
    }

    private void UnsubscribeEvents()
    {
        level1Traffic.PatternCompleted -=
            OnLevel1PatternCompleted;

        level1Traffic.ProgressChanged -=
            OnLevel1ProgressChanged;

        transition1To2Traffic.ProgressChanged -=
            OnTransition1To2ProgressChanged;

        transitionMovement.TransitionCompleted -=
            OnTransition1To2Completed;
    }

    #endregion


    #region Level 1

    private void PrepareLevel1()
    {
        playerInputManager.enabled = true;

        gridMovement.enabled = true;

        transitionInputController.enabled = false;

        level1Camera.SetActive(true);
        transitionCamera.SetActive(false);

        level2DestroyZones.SetActive(false);

        transition1To2DestroyZones.SetActive(false);


        level1CompletedSteps = 0;
        transition1To2CompletedSteps = 0;

        UpdateLevel1Progress();
    }

    private void StartLevel1()
    {
        GameSession.CurrentState =
            GameplayState.Level1;

        level1Traffic.StartPattern();
    }

    private void OnLevel1PatternCompleted()
    {
        Debug.Log("Level 1 intersection completed");

        StartCoroutine(
            StartTransitionWhenPlayerIsReady()
        );
    }

    private void OnLevel1ProgressChanged(
        int completedSteps,
        int totalSteps)
    {
        level1CompletedSteps =
            completedSteps;

        UpdateLevel1Progress();
    }

    #endregion


    #region Transition 1 To 2

    private void PrepareTransition1To2()
    {
        playerInputManager.enabled = false;
        gridMovement.enabled = false;

        transitionInputController.enabled = true;

        level1Camera.SetActive(false);
        transitionCamera.SetActive(true);

        level2DestroyZones.SetActive(false);
        transition1To2DestroyZones.SetActive(true);


        level1CompletedSteps =
            level1Traffic.TotalSteps;

        transition1To2CompletedSteps = 0;

        UpdateLevel1Progress();
    }

    private void StartTransition1To2()
    {
        GameSession.CurrentState =
            GameplayState.Transition1To2;

        transitionMovement.StartTransition(
            transition1To2Route
        );

        transition1To2Traffic.StartPattern();
    }

    private void OnTransition1To2Completed()
    {
        Debug.Log(
            "Level 1 completed"
        );

        transitionInputController.enabled = false;

        transition1To2Traffic.StopPattern();

        transition1To2DestroyZones.SetActive(false);

        level2DestroyZones.SetActive(true);

        ActionsManager.Instance?.LevelCompleted();

        // Próximo paso:
        // PrepareLevel2();
        // StartLevel2();
    }

    private IEnumerator StartTransitionWhenPlayerIsReady()
    {
        playerInputManager.enabled = false;

        yield return new WaitUntil(
            () => !gridMovement.IsBusy
        );

        PrepareTransition1To2();
        StartTransition1To2();
    }

    private void OnTransition1To2ProgressChanged(
        int completedSteps,
        int totalSteps)
    {
        transition1To2CompletedSteps =
            completedSteps;

        UpdateLevel1Progress();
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
                //PrepareLevel2();
                //StartLevel2();
                break;
        }
    }

    #endregion

    private void UpdateLevel1Progress()
    {
        int totalSteps =
            level1Traffic.TotalSteps +
            transition1To2Traffic.TotalSteps;

        int completedSteps =
            level1CompletedSteps +
            transition1To2CompletedSteps;

        float progress =
            (float)completedSteps /
            totalSteps;

        levelHUD.SetProgress(progress);
    }
}