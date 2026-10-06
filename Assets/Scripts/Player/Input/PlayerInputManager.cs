using UnityEngine;

[RequireComponent(typeof(PlayerMovementContext))]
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

    [Header("Jump Control")]
    [SerializeField]
    private KeyCode jumpKey = KeyCode.Space;

    #endregion


    #region Commands

    private ICommand moveUpCommand;
    private ICommand moveDownCommand;
    private ICommand moveLeftCommand;
    private ICommand moveRightCommand;
    private ICommand jumpCommand;

    #endregion


    #region Unity Methods

    private void Awake()
    {
        PlayerMovementContext movement =
            GetComponent<PlayerMovementContext>();

        moveUpCommand = new MoveCommand(
            movement,
            GridDirection.Up
        );

        moveDownCommand = new MoveCommand(
            movement,
            GridDirection.Down
        );

        moveLeftCommand = new MoveCommand(
            movement,
            GridDirection.Left
        );

        moveRightCommand = new MoveCommand(
            movement,
            GridDirection.Right
        );

        jumpCommand = new JumpCommand(movement);
    }

    private void Update()
    {
        HandleMovementInput();
        HandleJumpInput();
    }

    #endregion


    #region Input

    private void HandleMovementInput()
    {
        TryQueueCommand(moveUp, moveUpCommand);
        TryQueueCommand(moveDown, moveDownCommand);
        TryQueueCommand(moveLeft, moveLeftCommand);
        TryQueueCommand(moveRight, moveRightCommand);
    }

    private void HandleJumpInput()
    {
        TryQueueCommand(jumpKey, jumpCommand);
    }

    private static void TryQueueCommand(
        KeyCode key,
        ICommand command)
    {
        if (!Input.GetKeyDown(key))
        {
            return;
        }

        EventQueueManager.Instance?
            .AddMoveCommand(command);
    }

    #endregion
}