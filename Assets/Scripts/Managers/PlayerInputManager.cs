using UnityEngine;

public class PlayerInputManager : MonoBehaviour
{

    #region Key Bindings
    [Header("Movement Controls")]
    [SerializeField]
    private KeyCode moveForward = KeyCode.W;

    [SerializeField]
    private KeyCode moveBack = KeyCode.S;

    [SerializeField]
    private KeyCode turnLeft = KeyCode.A;

    [SerializeField]
    private KeyCode turnRight = KeyCode.D;
    #endregion

    #region Strategies
    private IMovement walkStrategy;
    private IMovement turnStrategy;
    #endregion

    #region Commands
    private ICommand moveForwardCommand;
    private ICommand moveBackwardCommand;
    private ICommand turnLeftCommand;
    private ICommand turnRightCommand;
    #endregion

    #region Unity Methods
    void Start()
    {
        walkStrategy = GetComponent<Walk>();
        turnStrategy = GetComponent<Turn>();

        moveForwardCommand =
            new MoveCommand(walkStrategy, () => transform.forward);

        moveBackwardCommand =
            new MoveCommand(walkStrategy, () => -transform.forward);

        turnRightCommand =
            new MoveCommand(turnStrategy, () => Vector3.up);

        turnLeftCommand =
            new MoveCommand(turnStrategy, () => Vector3.down);
    }

    void Update()
    {
        HandleInput();
    }
    #endregion

    #region Actions
    private void HandleInput()
    {
        if (Input.GetKey(moveForward))
        {
            EventQueueManager.Instance.AddMoveCommand(moveForwardCommand);
        }
        else if (Input.GetKey(moveBack))
        {
            EventQueueManager.Instance.AddMoveCommand(moveBackwardCommand);
        }

        if (Input.GetKey(turnRight))
        {
            EventQueueManager.Instance.AddMoveCommand(turnRightCommand);
        }
        else if (Input.GetKey(turnLeft))
        {
            EventQueueManager.Instance.AddMoveCommand(turnLeftCommand);
        }
    }
    #endregion
}