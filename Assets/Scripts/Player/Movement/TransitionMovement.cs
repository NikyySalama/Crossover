using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Player))]
[RequireComponent(typeof(TransitionPathFollower))]
public class TransitionMovement : MonoBehaviour, IPlayerMovement
{
    #region Enums

    private enum Lane
    {
        Left,
        Right
    }

    #endregion


    #region Constants

    private const float MIN_SQR_DIRECTION_MAGNITUDE = 0.001f;

    #endregion


    #region Properties

    [Header("Orientation")]
    [SerializeField]
    private CharacterOrientationController orientationController;

    [Header("Camera Target")]
    [SerializeField]
    private TransitionCameraTargetController cameraTargetController;

    private Rigidbody rb;
    private Player player;
    private TransitionPathFollower pathFollower;

    private float currentLateralOffset;
    private float targetLateralOffset;
    private Lane currentLane;

    private bool isActive;
    private bool isEnteringRoute;
    private Vector3 routeEntryPosition;
    private bool isJumping;
    private float jumpTimer;
    private float groundY;

    #endregion


    #region Getters

    public bool IsBusy =>
        isEnteringRoute || isJumping ||
        !Mathf.Approximately(
            currentLateralOffset,
            targetLateralOffset
        );

    public bool IsActive => isActive;

    public bool IsEnteringRoute => isEnteringRoute;

    public bool IsJumping => isJumping;

    #endregion


    #region Events

    public event Action TransitionCompleted;

    #endregion


    #region Unity Methods

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        player = GetComponent<Player>();
        pathFollower = GetComponent<TransitionPathFollower>();
    }

    private void FixedUpdate()
    {
        if (!isActive)
        {
            return;
        }

        if (isEnteringRoute)
        {
            Vector3 direction = routeEntryPosition - rb.position;
            Vector3 position = Vector3.MoveTowards(rb.position, routeEntryPosition,
                player.Stats.TransitionForwardSpeed * Time.fixedDeltaTime);
            rb.MovePosition(position);
            orientationController?.UpdateOrientation(direction);
            isEnteringRoute = (position - routeEntryPosition).sqrMagnitude > 0.00000001f;
            return;
        }

        MoveAlongPath();
        UpdateLaneMovement();

        float jumpOffset = UpdateJump();

        if (pathFollower.IsCompleted && !IsBusy)
        {
            FinishTransition();
            return;
        }

        ApplyPosition(jumpOffset);
    }

    private void LateUpdate()
    {
        if (!isActive ||
            cameraTargetController == null)
        {
            return;
        }

        UpdateCameraTarget();
    }

    #endregion


    #region Transition

    public void StartTransition(TransitionRoute route)
    {
        if (!pathFollower.Initialize(route))
        {
            return;
        }

        groundY = rb.position.y;

        SetInitialLane();
        ResetJump();

        isActive = true;
        routeEntryPosition = pathFollower.PathPosition +
            GetRightDirection(GetCurrentDirection()) * currentLateralOffset;
        routeEntryPosition.y = groundY;
        isEnteringRoute = (rb.position - routeEntryPosition).sqrMagnitude > 0.00000001f;

        UpdateCameraTarget();
    }

    private void FinishTransition()
    {
        currentLateralOffset = targetLateralOffset;
        ResetJump();

        // Commit the grounded endpoint before notifying the next movement mode.
        ApplyPosition(0f, true);
        isActive = false;
        isEnteringRoute = false;

        if (orientationController != null)
        {
            orientationController.RestoreOriginalRotation();
        }

        if (cameraTargetController != null)
        {
            cameraTargetController.UpdateCameraTarget(
                pathFollower.PathPosition,
                GetCurrentDirection(),
                transform.forward
            );
        }

        TransitionCompleted?.Invoke();
    }

    #endregion


    #region IPlayerMovement

    public void Move(GridDirection direction)
    {
        if (!isActive || isEnteringRoute || pathFollower.IsCompleted)
        {
            return;
        }

        switch (direction)
        {
            case GridDirection.Left:
                MoveToLane(Lane.Left);
                break;

            case GridDirection.Right:
                MoveToLane(Lane.Right);
                break;
        }
    }

    public void Jump()
    {
        if (!isActive || isEnteringRoute || pathFollower.IsCompleted || isJumping)
        {
            return;
        }

        isJumping = true;
        jumpTimer = 0f;

        ActionsManager.Instance?.PlayerJump();
    }

    #endregion


    #region Initial Lane

    private void SetInitialLane()
    {
        Vector3 forward = GetCurrentDirection();
        Vector3 right = GetRightDirection(forward);

        Vector3 playerOffset =
            rb.position - pathFollower.PathPosition;

        float signedOffset = Vector3.Dot(
            playerOffset,
            right
        );

        Lane initialLane =
            signedOffset >= 0f
                ? Lane.Right
                : Lane.Left;

        currentLane = initialLane;

        currentLateralOffset =
            GetLaneOffset(initialLane);

        targetLateralOffset =
            currentLateralOffset;
    }

    #endregion


    #region Automatic Movement

    private void MoveAlongPath()
    {
        float distance =
            player.Stats.TransitionForwardSpeed *
            Time.fixedDeltaTime;

        pathFollower.MoveAlongPath(distance);
    }

    #endregion


    #region Lane Movement

    private void MoveToLane(Lane lane)
    {
        if (currentLane == lane)
        {
            return;
        }

        currentLane = lane;
        targetLateralOffset = GetLaneOffset(lane);

        ActionsManager.Instance?.PlayerMoved();
    }

    private float GetLaneOffset(Lane lane)
    {
        float offset =
            player.Stats.TransitionLaneOffset;

        return lane == Lane.Left
            ? -offset
            : offset;
    }

    private void UpdateLaneMovement()
    {
        currentLateralOffset = Mathf.MoveTowards(
            currentLateralOffset,
            targetLateralOffset,
            player.Stats.TransitionLaneChangeSpeed *
            Time.fixedDeltaTime
        );
    }

    #endregion


    #region Jump

    private float UpdateJump()
    {
        if (!isJumping)
        {
            return 0f;
        }

        jumpTimer += Time.fixedDeltaTime;

        float progress = Mathf.Clamp01(
            jumpTimer / player.Stats.JumpDuration
        );

        float jumpOffset = JumpArc.Evaluate(
            progress,
            player.Stats.JumpHeight
        );

        if (progress >= 1f)
        {
            ResetJump();
            return 0f;
        }

        return jumpOffset;
    }

    private void ResetJump()
    {
        isJumping = false;
        jumpTimer = 0f;
    }

    #endregion


    #region Position

    private void UpdateCameraTarget()
    {
        if (cameraTargetController == null) return;

        Vector3 forward = GetCurrentDirection();
        // During entry, follow the actual walk rather than jumping to the route start.
        Vector3 position = isEnteringRoute
            ? rb.position - GetRightDirection(forward) * currentLateralOffset
            : pathFollower.PathPosition;
        position.y = pathFollower.PathPosition.y;
        cameraTargetController.UpdateCameraTarget(position, forward, transform.forward);
    }

    private void ApplyPosition(float jumpOffset, bool snap = false)
    {
        Vector3 forward = GetCurrentDirection();

        if (forward.sqrMagnitude <
            MIN_SQR_DIRECTION_MAGNITUDE)
        {
            forward = transform.forward;
        }

        Vector3 right = GetRightDirection(forward);

        Vector3 newPosition =
            pathFollower.PathPosition +
            right * currentLateralOffset;

        newPosition.y = groundY + jumpOffset;

        if (snap)
        {
            rb.position = newPosition;
        }
        else
        {
            rb.MovePosition(newPosition);
        }

        if (isActive && orientationController != null)
        {
            orientationController.UpdateOrientation(forward);
        }
    }

    private Vector3 GetCurrentDirection()
    {
        return pathFollower.GetCurrentDirection(
            transform.forward
        );
    }

    private Vector3 GetRightDirection(
        Vector3 forward)
    {
        return Vector3.Cross(
            Vector3.up,
            forward
        ).normalized;
    }

    #endregion
}
