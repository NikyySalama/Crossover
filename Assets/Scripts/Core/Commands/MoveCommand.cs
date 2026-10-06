public class MoveCommand : ICommand
{
    #region Properties

    private readonly IPlayerMovement movement;
    private readonly GridDirection direction;

    #endregion

    #region Constructor

    public MoveCommand(
        IPlayerMovement movement,
        GridDirection direction)
    {
        this.movement = movement;
        this.direction = direction;
    }

    #endregion

    #region ICommand

    public void Execute()
    {
        movement.Move(direction);
    }

    #endregion
}