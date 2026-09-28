using UnityEngine;

public class PlayerInputManager : MonoBehaviour
{
    #region Key Bindings

    [Header("Movement Controls")]

    [SerializeField]
    private KeyCode moveUp = KeyCode.UpArrow;

    [SerializeField]
    private KeyCode moveDown = KeyCode.DownArrow;

    [SerializeField]
    private KeyCode moveLeft = KeyCode.LeftArrow;

    [SerializeField]
    private KeyCode moveRight = KeyCode.RightArrow;

    #endregion


    #region Commands

    private ICommand moveUpCommand;
    private ICommand moveDownCommand;
    private ICommand moveLeftCommand;
    private ICommand moveRightCommand;

    #endregion


    #region Unity Methods

    private void Start()
    {
        GridMovement movement =
            GetComponent<GridMovement>();

        moveUpCommand =
            new MoveCommand(
                movement,
                GridDirection.Up
            );

        moveDownCommand =
            new MoveCommand(
                movement,
                GridDirection.Down
            );

        moveLeftCommand =
            new MoveCommand(
                movement,
                GridDirection.Left
            );

        moveRightCommand =
            new MoveCommand(
                movement,
                GridDirection.Right
            );
    }

    private void Update()
    {
        HandleInput();
    }

    #endregion


    #region Actions

    private void HandleInput()
    {
        if (Input.GetKeyDown(moveUp))
        {
            EventQueueManager.Instance
                .AddMoveCommand(moveUpCommand);
        }

        if (Input.GetKeyDown(moveDown))
        {
            EventQueueManager.Instance
                .AddMoveCommand(moveDownCommand);
        }

        if (Input.GetKeyDown(moveLeft))
        {
            EventQueueManager.Instance
                .AddMoveCommand(moveLeftCommand);
        }

        if (Input.GetKeyDown(moveRight))
        {
            EventQueueManager.Instance
                .AddMoveCommand(moveRightCommand);
        }
    }

    #endregion
}