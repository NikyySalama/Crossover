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
    [SerializeField] private SnowWeatherController snow;

    #endregion


    #region Components

    private Rigidbody rb;
    private Player player;
    private CharacterOrientationController orientationController;

    #endregion


    #region Movement State

    private int currentRow;
    private int currentColumn;

    private Vector3 targetPosition;
    private bool isMoving;
    private bool isEnteringGrid;
    private Vector3 moveOrigin;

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

    public bool IsEnteringGrid => isEnteringGrid;

    public bool IsJumping => isJumping;

    public Vector3 CurrentCellPosition => currentGridLayout != null
        ? GetCellPosition() : transform.position;

    // Pure query shared by movement and its visual affordances.
    public bool CanMove(GridDirection direction)
    {
        return TryGetMoveTarget(direction, out _);
    }

    // The real target lets ground markers follow every grid orientation.
    public bool TryGetMoveTarget(GridDirection direction, out Vector3 position)
    {
        position = default;
        if (currentGridLayout == null ||
            !TryGetDestination(direction, out int row, out int column)) return false;
        position = GetCellPosition(row, column);
        return true;
    }

    #endregion


    #region Unity Methods

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        player = GetComponent<Player>();
        orientationController = GetComponent<CharacterOrientationController>();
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

        BeginGridEntry();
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
        if (isEnteringGrid) return;

        if (!TryUpdateGridIndex(direction))
        {
            return;
        }

        moveOrigin = rb.position;
        targetPosition = GetCellPosition();
        isMoving = true;

        ActionsManager.Instance?.PlayerMoved();
    }

    private bool TryUpdateGridIndex(
        GridDirection direction)
    {
        if (!TryGetDestination(direction, out int row, out int column))
        {
            return false;
        }

        currentRow = row;
        currentColumn = column;
        return true;
    }

    private bool TryGetDestination(GridDirection direction, out int row, out int column)
    {
        row = currentRow;
        column = currentColumn;
        switch (direction)
        {
            case GridDirection.Up:
                row--;
                break;

            case GridDirection.Down:
                row++;
                break;

            case GridDirection.Left:
                column--;
                break;

            case GridDirection.Right:
                column++;
                break;

            default:
                return false;
        }
        return row >= MIN_INDEX && row <= MAX_INDEX &&
               column >= MIN_INDEX && column <= MAX_INDEX;
    }

    private Vector3 GetHorizontalPosition(
        Vector3 currentPosition)
    {
        Vector3 horizontalTarget = new Vector3(
            targetPosition.x,
            currentPosition.y,
            targetPosition.z
        );

        float speed = isEnteringGrid
            ? player.Stats.TransitionForwardSpeed
            : player.Stats.GridMoveSpeed * (snow != null
                ? snow.GetMoveSpeedMultiplier(currentGridLayout, moveOrigin, horizontalTarget) : 1f);

        if (isEnteringGrid && orientationController != null)
        {
            orientationController.UpdateOrientation(horizontalTarget - currentPosition);
        }

        Vector3 newPosition = Vector3.MoveTowards(
            currentPosition,
            horizontalTarget,
            speed * Time.fixedDeltaTime
        );

        if (HasReachedTarget(newPosition))
        {
            newPosition.x = targetPosition.x;
            newPosition.z = targetPosition.z;
            isMoving = false;
            if (isEnteringGrid)
            {
                isEnteringGrid = false;
                orientationController?.RestoreOriginalRotation();
            }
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
            (isEnteringGrid ? 0.0001f : player.Stats.GridArrivalTolerance);
    }

    #endregion


    #region Jump

    public void Jump()
    {
        if (isJumping || isEnteringGrid)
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

        float jumpOffset = JumpArc.Evaluate(
            progress,
            player.Stats.JumpHeight
        );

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
        return GetCellPosition(currentRow, currentColumn);
    }

    private Vector3 GetCellPosition(int row, int column)
    {
        if (row == 0 && column == 0)
        {
            return currentGridLayout.TopLeft.position;
        }

        if (row == 0 && column == 1)
        {
            return currentGridLayout.TopRight.position;
        }

        if (row == 1 && column == 0)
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

        BeginGridEntry();
    }

    private void BeginGridEntry()
    {
        targetPosition = GetCellPosition();
        moveOrigin = rb.position;
        isJumping = false;
        jumpTimer = 0f;

        groundY = rb.position.y;

        // Keep the actual position. FixedUpdate walks into the selected cell.
        isEnteringGrid = true;
        isMoving = !HasReachedTarget(rb.position);
        isEnteringGrid = isMoving;

        // Preview placement can interrupt an approach directly at its destination.
        // Restore the visual pose even when no walking step is needed to finish it.
        if (!isEnteringGrid)
        {
            orientationController?.RestoreOriginalRotation();
        }
    }

    #endregion
}
