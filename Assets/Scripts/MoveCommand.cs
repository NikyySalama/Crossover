using System;
using UnityEngine;

public class MoveCommand : ICommand
{
    private readonly IMovement _movementStrategy;
    private readonly Func<Vector3> _direction;

    public MoveCommand(IMovement movementStrategy, Func<Vector3> direction)
    {
        _movementStrategy = movementStrategy;
        _direction = direction;
    }

    public void Execute()
    {
        _movementStrategy.Move(_direction());
    }
}