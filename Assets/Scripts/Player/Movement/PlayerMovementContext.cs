using UnityEngine;

[RequireComponent(typeof(GridMovement))]
[RequireComponent(typeof(TransitionMovement))]
public class PlayerMovementContext : MonoBehaviour, IPlayerMovement
{
    #region Properties

    private GridMovement gridMovement;
    private TransitionMovement transitionMovement;

    private IPlayerMovement activeMovement;

    public bool IsUsingGridMovement => ReferenceEquals(activeMovement, gridMovement);

    public bool IsBusy =>
        activeMovement != null &&
        activeMovement.IsBusy;

    #endregion


    #region Unity Methods

    private void Awake()
    {
        gridMovement = GetComponent<GridMovement>();
        transitionMovement = GetComponent<TransitionMovement>();

        UseGridMovement();
    }

    #endregion


    #region Strategy Selection

    public void UseGridMovement()
    {
        activeMovement = gridMovement;
    }

    public void UseTransitionMovement()
    {
        activeMovement = transitionMovement;
    }

    #endregion


    #region IPlayerMovement

    public void Move(GridDirection direction)
    {
        activeMovement?.Move(direction);
    }

    public void Jump()
    {
        activeMovement?.Jump();
    }

    #endregion
}
