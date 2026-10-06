public interface IPlayerMovement
{
    bool IsBusy { get; }

    void Move(GridDirection direction);
    void Jump();
}
