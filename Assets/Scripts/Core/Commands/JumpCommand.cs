public class JumpCommand : ICommand
{
    private readonly GridMovement movement;

    public JumpCommand(GridMovement movement)
    {
        this.movement = movement;
    }

    public void Execute()
    {
        movement.Jump();
    }
}
