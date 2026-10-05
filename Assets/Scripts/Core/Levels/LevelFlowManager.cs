using System.Collections;
using UnityEngine;

public class LevelFlowManager : MonoBehaviour
{
    #region Properties

    [Header("Level 1")]

    [SerializeField]
    private TrafficPatternController level1Traffic;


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
            OnLevel1PatternCompleted;

        transitionMovement.TransitionCompleted +=
            OnTransition1To2Completed;
    }

    private void UnsubscribeEvents()
    {
        level1Traffic.PatternCompleted -=
            OnLevel1PatternCompleted;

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
    }

    private void StartLevel1()
    {
        Debug.Log("Starting Level 1");

        level1Traffic.StartPattern();
    }

    private void OnLevel1PatternCompleted()
    {
        Debug.Log("Level 1 completed");

        ActionsManager.Instance?.LevelCompleted();

        StartCoroutine(
            StartTransitionWhenPlayerIsReady()
        );
    }

    #endregion


    #region Transition 1 To 2

    private void StartTransition1To2()
    {
        Debug.Log(
            "Starting transition 1 -> 2"
        );

        gridMovement.enabled = false;

        transitionInputController.enabled = true;

        transitionMovement.StartTransition(
            transition1To2Route
        );

        transitionCamera.SetActive(true);
        level1Camera.SetActive(false);
    }

    private void OnTransition1To2Completed()
    {
        Debug.Log(
            "Transition 1 -> 2 completed"
        );

        transitionInputController.enabled = false;

        // Próximo paso:
        // StartLevel2();
    }

    private IEnumerator StartTransitionWhenPlayerIsReady()
    {
        // Bloqueamos nuevos comandos del jugador.
        playerInputManager.enabled = false;

        // Pero GridMovement sigue activo para poder
        // terminar un salto o movimiento ya iniciado.
        yield return new WaitUntil(
            () => !gridMovement.IsBusy
        );

        StartTransition1To2();
    }

    #endregion
}