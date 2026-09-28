using UnityEngine;

public class GridMovement : MonoBehaviour
{
    [Header("Grid Positions")]
    [SerializeField] private Transform topLeft;
    [SerializeField] private Transform topRight;
    [SerializeField] private Transform bottomLeft;
    [SerializeField] private Transform bottomRight;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody rb;

    private int currentRow = 0;
    private int currentColumn = 0;

    private Vector3 targetPosition;
    private bool isMoving = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        targetPosition = GetCellPosition();

        rb.position = targetPosition;
    }

    private void FixedUpdate()
    {
        if (!isMoving)
            return;

        Vector3 newPosition = Vector3.MoveTowards(
            rb.position,
            targetPosition,
            moveSpeed * Time.fixedDeltaTime
        );

        rb.MovePosition(newPosition);

        if (Vector3.Distance(rb.position, targetPosition) < 0.01f)
        {
            rb.position = targetPosition;
            isMoving = false;
        }
    }

    public void Move(GridDirection direction)
    {
        if (isMoving)
            return;

        switch (direction)
        {
            case GridDirection.Up:
                if (currentRow == 0)
                    return;

                currentRow--;
                break;

            case GridDirection.Down:
                if (currentRow == 1)
                    return;

                currentRow++;
                break;

            case GridDirection.Left:
                if (currentColumn == 0)
                    return;

                currentColumn--;
                break;

            case GridDirection.Right:
                if (currentColumn == 1)
                    return;

                currentColumn++;
                break;
        }

        targetPosition = GetCellPosition();
        isMoving = true;
    }

    private Vector3 GetCellPosition()
    {
        if (currentRow == 0 && currentColumn == 0)
            return topLeft.position;

        if (currentRow == 0 && currentColumn == 1)
            return topRight.position;

        if (currentRow == 1 && currentColumn == 0)
            return bottomLeft.position;

        return bottomRight.position;
    }
}