using System;
using UnityEngine;

public class MoveCommand : ICommand
{
    private readonly GridMovement movement;
    private readonly GridDirection direction;

    public MoveCommand(
        GridMovement movement,
        GridDirection direction)
    {
        this.movement = movement;
        this.direction = direction;
    }

    public void Execute()
    {
        movement.Move(direction);
    }
}