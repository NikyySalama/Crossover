public class JumpCommand : ICommand
{
    #region Properties
    private readonly IPlayerMovement movement;

    #endregion

    #region Constructor

    public JumpCommand(IPlayerMovement movement)
    {
        this.movement = movement;
    }

    #endregion

    #region ICommand

    public void Execute()
    {
        movement.Jump();
    }

    #endregion
}
