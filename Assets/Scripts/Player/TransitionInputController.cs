using UnityEngine;

[RequireComponent(typeof(TransitionMovement))]
public class TransitionInputController : MonoBehaviour
{
    #region Properties

    private TransitionMovement transitionMovement;

    #endregion


    #region Unity Methods

    private void Awake()
    {
        transitionMovement =
            GetComponent<TransitionMovement>();
    }

    private void Update()
    {
        HandleLaneMovement();
        HandleJump();
    }

    #endregion


    #region Input

    private void HandleLaneMovement()
    {
        if (Input.GetKeyDown(
            KeyCode.LeftArrow))
        {
            transitionMovement
                .MoveLeft();
        }

        if (Input.GetKeyDown(
            KeyCode.RightArrow))
        {
            transitionMovement
                .MoveRight();
        }
    }

    private void HandleJump()
    {
        if (Input.GetKeyDown(
            KeyCode.Space))
        {
            transitionMovement
                .Jump();
        }
    }

    #endregion
}