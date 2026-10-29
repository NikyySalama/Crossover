using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Player))]
public class GridMovement : MonoBehaviour, IPlayerMovement
{
    #region Constants

    private const int MIN_INDEX = 0;
    private const int MAX_INDEX = 1;

    #endregion


    #region Grid References

    [Header("Grid")]
    [SerializeField]
    private GridLayout initialGridLayout;

    private GridLayout currentGridLayout;

    #endregion


    #region Components

    private Rigidbody rb;
    private Player player;

    #endregion


    #region Movement State

    private int currentRow;
    private int currentColumn;

    private Vector3 targetPosition;
    private bool isMoving;

    #endregion


    #region Jump State

    private bool isJumping;
    private float jumpTimer;
    private float groundY;

    #endregion


    #region Public Properties

    public bool IsBusy =>
        isMoving || isJumping;

    public bool IsMoving => isMoving;

    public bool IsJumping => isJumping;

    #endregion


    #region Unity Methods

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        player = GetComponent<Player>();
    }


    private void Start()
    {
        currentGridLayout = initialGridLayout;

        if (currentGridLayout == null)
        {
            Debug.LogError(
                "GridMovement: Initial GridLayout is not assigned.",
                this
            );

            enabled = false;
            return;
        }

        groundY = rb.position.y;
        targetPosition = GetCellPosition();

        rb.position = new Vector3(
            targetPosition.x,
            groundY,
            targetPosition.z
        );
    }

    private void FixedUpdate()
    {
        Vector3 currentPosition = rb.position;

        Vector3 newPosition =
            GetHorizontalPosition(currentPosition);

        ApplyJump(ref newPosition);
        rb.MovePosition(newPosition);
    }

    #endregion


    #region Movement

    public void Move(GridDirection direction)
    {
        if (isMoving ||
            !TryUpdateGridIndex(direction))
        {
            return;
        }

        targetPosition = GetCellPosition();
        isMoving = true;

        ActionsManager.Instance?.PlayerMoved();
    }

    private bool TryUpdateGridIndex(
        GridDirection direction)
    {
        switch (direction)
        {
            case GridDirection.Up:
                return TrySetRow(currentRow - 1);

            case GridDirection.Down:
                return TrySetRow(currentRow + 1);

            case GridDirection.Left:
                return TrySetColumn(currentColumn - 1);

            case GridDirection.Right:
                return TrySetColumn(currentColumn + 1);

            default:
                return false;
        }
    }

    private bool TrySetRow(int newRow)
    {
        if (newRow < MIN_INDEX ||
            newRow > MAX_INDEX)
        {
            return false;
        }

        currentRow = newRow;
        return true;
    }

    private bool TrySetColumn(int newColumn)
    {
        if (newColumn < MIN_INDEX ||
            newColumn > MAX_INDEX)
        {
            return false;
        }

        currentColumn = newColumn;
        return true;
    }

    private Vector3 GetHorizontalPosition(
        Vector3 currentPosition)
    {
        Vector3 horizontalTarget = new Vector3(
            targetPosition.x,
            currentPosition.y,
            targetPosition.z
        );

        Vector3 newPosition = Vector3.MoveTowards(
            currentPosition,
            horizontalTarget,
            player.Stats.GridMoveSpeed *
            Time.fixedDeltaTime
        );

        if (HasReachedTarget(newPosition))
        {
            newPosition.x = targetPosition.x;
            newPosition.z = targetPosition.z;
            isMoving = false;
        }

        return newPosition;
    }

    private bool HasReachedTarget(
        Vector3 position)
    {
        float distance = Vector2.Distance(
            new Vector2(position.x, position.z),
            new Vector2(targetPosition.x, targetPosition.z)
        );

        return distance <
            player.Stats.GridArrivalTolerance;
    }

    #endregion


    #region Jump

    public void Jump()
    {
        if (isJumping)
        {
            return;
        }

        isJumping = true;
        jumpTimer = 0f;

        ActionsManager.Instance?.PlayerJump();
    }

    private void ApplyJump(ref Vector3 position)
    {
        if (!isJumping)
        {
            position.y = groundY;
            return;
        }

        jumpTimer += Time.fixedDeltaTime;

        float progress = Mathf.Clamp01(
            jumpTimer / player.Stats.JumpDuration
        );

        float jumpOffset =
            Mathf.Sin(progress * Mathf.PI) *
            player.Stats.JumpHeight;

        position.y = groundY + jumpOffset;

        if (progress >= 1f)
        {
            isJumping = false;
            jumpTimer = 0f;
            position.y = groundY;
        }
    }

    #endregion


    #region Grid

    private Vector3 GetCellPosition()
    {
        if (currentRow == 0 && currentColumn == 0)
        {
            return currentGridLayout.TopLeft.position;
        }

        if (currentRow == 0 && currentColumn == 1)
        {
            return currentGridLayout.TopRight.position;
        }

        if (currentRow == 1 && currentColumn == 0)
        {
            return currentGridLayout.BottomLeft.position;
        }

        return currentGridLayout.BottomRight.position;
    }

    public void ConfigureGrid(GridLayout gridLayout)
    {
        if (gridLayout == null)
        {
            Debug.LogError(
                "GridMovement: GridLayout is not assigned.",
                this
            );

            return;
        }

        currentGridLayout = gridLayout;

        Transform[] cells = currentGridLayout.GetCells();

        int closestIndex = 0;
        float closestDistance = float.MaxValue;

        for (int i = 0; i < cells.Length; i++)
        {
            float distance = Vector2.SqrMagnitude(
                new Vector2(
                    rb.position.x - cells[i].position.x,
                    rb.position.z - cells[i].position.z
                )
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestIndex = i;
            }
        }

        currentRow = closestIndex / 2;
        currentColumn = closestIndex % 2;

        targetPosition = GetCellPosition();
        isMoving = false;
        isJumping = false;
        jumpTimer = 0f;

        groundY = rb.position.y;

        rb.position = new Vector3(
            targetPosition.x,
            groundY,
            targetPosition.z
        );
    }

    #endregion
}