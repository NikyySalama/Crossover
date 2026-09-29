using System.Collections.Generic;
using UnityEngine;

public class EventQueueManager : MonoBehaviour
{
    public static EventQueueManager Instance { get; private set; }

    private Queue<ICommand> commands = new Queue<ICommand>();
    private Queue<ICommand> moveCommands = new Queue<ICommand>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddCommand(ICommand command)
    {
        commands.Enqueue(command);
    }

    public void AddMoveCommand(ICommand command)
    {
        moveCommands.Enqueue(command);
    }

    void Update()
    {
        while (commands.Count > 0)
        {
            commands.Dequeue().Execute();
        }

        while (moveCommands.Count > 0)
        {
            ICommand moveCmd = moveCommands.Dequeue();

            if (GameManager.Instance != null && !GameManager.Instance.IsGamePaused)
            {
                moveCmd.Execute();
            }
        }
    }
}