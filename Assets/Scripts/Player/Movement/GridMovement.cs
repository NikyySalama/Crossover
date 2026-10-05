using UnityEngine;

public class GridMovement : MonoBehaviour
{
    #region Grid Positions

    [Header("Grid Positions")]

    [SerializeField]
    private Transform topLeft;

    [SerializeField]
    private Transform topRight;

    [SerializeField]
    private Transform bottomLeft;

    [SerializeField]
    private Transform bottomRight;

    #endregion


    #region Components

    private Rigidbody rb;
    private Player player;

    #endregion


    #region Movement State

    private int currentRow = 0;
    private int currentColumn = 0;

    private Vector3 targetPosition;

    private bool isMoving = false;

    #endregion


    #region Jump State

    private bool isJumping = false;
    private float jumpTimer = 0f;

    private float groundY;

    #endregion

    public bool IsBusy => isMoving || isJumping;

    #region Unity Methods

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        player = GetComponent<Player>();
    }

    private void Start()
    {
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

        HandleHorizontalMovement(
            currentPosition,
            out Vector3 newPosition
        );

        HandleJump(ref newPosition);

        rb.MovePosition(newPosition);
    }

    #endregion


    #region Movement

    public void Move(GridDirection direction)
    {
        if (isMoving)
        {
            return;
        }

        switch (direction)
        {
            case GridDirection.Up:

                if (currentRow == 0)
                {
                    return;
                }

                currentRow--;
                break;


            case GridDirection.Down:

                if (currentRow == 1)
                {
                    return;
                }

                currentRow++;
                break;


            case GridDirection.Left:

                if (currentColumn == 0)
                {
                    return;
                }

                currentColumn--;
                break;


            case GridDirection.Right:

                if (currentColumn == 1)
                {
                    return;
                }

                currentColumn++;
                break;
        }

        targetPosition = GetCellPosition();
        isMoving = true;
        ActionsManager.Instance?.PlayerMoved();
    }

    private void HandleHorizontalMovement(
        Vector3 currentPosition,
        out Vector3 newPosition)
    {
        Vector3 horizontalTarget = new Vector3(
            targetPosition.x,
            currentPosition.y,
            targetPosition.z
        );

        newPosition = Vector3.MoveTowards(
            currentPosition,
            horizontalTarget,
            player.Stats.MoveSpeed * Time.fixedDeltaTime
        );

        float distanceToTarget = Vector2.Distance(
            new Vector2(newPosition.x, newPosition.z),
            new Vector2(targetPosition.x, targetPosition.z)
        );

        if (distanceToTarget < 0.01f)
        {
            newPosition.x = targetPosition.x;
            newPosition.z = targetPosition.z;

            isMoving = false;
        }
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

    private void HandleJump(ref Vector3 newPosition)
    {
        if (!isJumping)
        {
            newPosition.y = groundY;
            return;
        }

        jumpTimer += Time.fixedDeltaTime;

        float progress =
            jumpTimer / player.Stats.JumpDuration;

        float jumpOffset =
            Mathf.Sin(progress * Mathf.PI)
            * player.Stats.JumpHeight;

        newPosition.y =
            groundY + jumpOffset;

        if (progress >= 1f)
        {
            isJumping = false;
            jumpTimer = 0f;

            newPosition.y = groundY;
        }
    }

    #endregion


    #region Grid

    private Vector3 GetCellPosition()
    {
        if (currentRow == 0 && currentColumn == 0)
        {
            return topLeft.position;
        }

        if (currentRow == 0 && currentColumn == 1)
        {
            return topRight.position;
        }

        if (currentRow == 1 && currentColumn == 0)
        {
            return bottomLeft.position;
        }

        return bottomRight.position;
    }

    #endregion
}