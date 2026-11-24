using System.Collections.Generic;
using UnityEngine;

public class EventQueueManager : MonoBehaviour
{
    #region Singleton

    public static EventQueueManager Instance { get; private set; }

    #endregion


    #region Queues

    private readonly Queue<ICommand> commands =
        new Queue<ICommand>();

    private readonly Queue<ICommand> movementCommands =
        new Queue<ICommand>();

    #endregion


    #region Unity Methods

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Update()
    {
        ProcessGeneralCommands();
        ProcessMovementCommands();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    #endregion


    #region Queue API

    public void AddCommand(ICommand command)
    {
        if (command != null)
        {
            commands.Enqueue(command);
        }
    }

    public void AddMoveCommand(ICommand command)
    {
        if (command != null)
        {
            movementCommands.Enqueue(command);
        }
    }

    public void ClearMovementCommands()
    {
        movementCommands.Clear();
    }

    #endregion


    #region Processing

    private void ProcessGeneralCommands()
    {
        while (commands.Count > 0)
        {
            commands.Dequeue().Execute();
        }
    }

    private void ProcessMovementCommands()
    {
        while (movementCommands.Count > 0)
        {
            ICommand command =
                movementCommands.Dequeue();

            if (CanExecuteMovement())
            {
                command.Execute();
            }
        }
    }

    private bool CanExecuteMovement()
    {
        return GameManager.Instance == null ||
               (!GameManager.Instance.IsGamePaused &&
                !GameManager.Instance.IsGameOver &&
                !GameManager.Instance.IsGameWon);
    }

    #endregion
}
