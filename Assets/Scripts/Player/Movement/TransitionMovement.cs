using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Player))]
public class TransitionMovement : MonoBehaviour, IPlayerMovement
{
    #region Constants

    private const float MIN_SQR_DIRECTION_MAGNITUDE = 0.001f;

    #endregion

    #region Enums

    private enum Lane
    {
        Left,
        Right
    }

    #endregion


    #region Properties

    [Header("Visual")]
    [SerializeField]
    private Transform characterVisual;

    [SerializeField]
    private float visualRotationOffsetY = 90f;

    [Header("Camera Target")]
    [SerializeField]
    private Transform cameraTarget;

    [SerializeField]
    private float cameraTargetHeight = 1f;

    [SerializeField]
    private float cameraLookAhead = 1.5f;

    [Header("Path")]
    [SerializeField]
    private float waypointReachDistance = 0.1f;

    private Rigidbody rb;
    private Player player;

    private Quaternion originalVisualRotation;

    private IReadOnlyList<Transform> waypoints;
    private int targetWaypointIndex;
    private Vector3 pathPosition;

    private float currentLateralOffset;
    private float targetLateralOffset;
    private Lane currentLane;

    private bool isActive;
    private bool isJumping;
    private float jumpTimer;
    private float groundY;

    #endregion


    #region Public Properties

    public bool IsBusy =>
        isJumping ||
        !Mathf.Approximately(
            currentLateralOffset,
            targetLateralOffset
        );

    public bool IsActive => isActive;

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

        if (characterVisual != null)
        {
            originalVisualRotation = characterVisual.localRotation;
        }
    }

    private void FixedUpdate()
    {
        if (!isActive)
        {
            return;
        }

        MoveAlongPath();
        UpdateLaneMovement();

        float jumpOffset = UpdateJump();
        ApplyPosition(jumpOffset);
    }

    private void LateUpdate()
    {
        if (isActive)
        {
            UpdateCameraTarget();
        }
    }

    #endregion


    #region Transition

    public void StartTransition(TransitionRoute route)
    {
        if (!IsValidRoute(route))
        {
            Debug.LogWarning(
                "Transition route needs at least 2 waypoints."
            );
            return;
        }

        waypoints = route.Waypoints;
        pathPosition = waypoints[0].position;
        targetWaypointIndex = 1;
        groundY = rb.position.y;

        SetInitialLane();
        ResetJump();

        isActive = true;

        ApplyPosition(0f);
        UpdateCameraTarget();
    }

    private bool IsValidRoute(TransitionRoute route)
    {
        return route != null &&
               route.Waypoints != null &&
               route.Waypoints.Count >= 2;
    }

    private void FinishTransition()
    {
        isActive = false;

        if (characterVisual != null)
        {
            characterVisual.localRotation = originalVisualRotation;
        }

        TransitionCompleted?.Invoke();
    }

    #endregion


    #region IPlayerMovement

    public void Move(GridDirection direction)
    {
        if (!isActive)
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
        if (!isActive || isJumping)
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
            rb.position - pathPosition;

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
        if (targetWaypointIndex >= waypoints.Count)
        {
            return;
        }

        Vector3 targetPosition =
            waypoints[targetWaypointIndex].position;

        pathPosition = Vector3.MoveTowards(
            pathPosition,
            targetPosition,
            player.Stats.TransitionForwardSpeed *
            Time.fixedDeltaTime
        );

        if (Vector3.Distance(
                pathPosition,
                targetPosition
            ) > waypointReachDistance)
        {
            return;
        }

        pathPosition = targetPosition;
        targetWaypointIndex++;

        if (targetWaypointIndex >= waypoints.Count)
        {
            FinishTransition();
        }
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

        float jumpOffset =
            Mathf.Sin(progress * Mathf.PI) *
            player.Stats.JumpHeight;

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

    private void ApplyPosition(float jumpOffset)
    {
        Vector3 forward = GetCurrentDirection();

        if (forward.sqrMagnitude < MIN_SQR_DIRECTION_MAGNITUDE)
        {
            forward = transform.forward;
        }

        Vector3 right = GetRightDirection(forward);

        Vector3 newPosition =
            pathPosition +
            right * currentLateralOffset;

        newPosition.y = groundY + jumpOffset;

        rb.MovePosition(newPosition);
        UpdateVisualRotation(forward);
    }

    private Vector3 GetCurrentDirection()
    {
        if (waypoints == null ||
            waypoints.Count < 2)
        {
            return transform.forward;
        }

        if (targetWaypointIndex >= waypoints.Count)
        {
            Vector3 finalDirection =
                waypoints[waypoints.Count - 1].position -
                waypoints[waypoints.Count - 2].position;

            finalDirection.y = 0f;
            return finalDirection.normalized;
        }

        Vector3 direction =
            waypoints[targetWaypointIndex].position -
            pathPosition;

        direction.y = 0f;

        return direction.sqrMagnitude < MIN_SQR_DIRECTION_MAGNITUDE
            ? transform.forward
            : direction.normalized;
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


    #region Camera

    private void UpdateCameraTarget()
    {
        if (cameraTarget == null)
        {
            return;
        }

        Vector3 forward = GetCurrentDirection();

        if (forward.sqrMagnitude < MIN_SQR_DIRECTION_MAGNITUDE)
        {
            forward = transform.forward;
        }

        cameraTarget.position =
            pathPosition +
            forward * cameraLookAhead +
            Vector3.up * cameraTargetHeight;

        cameraTarget.rotation =
            Quaternion.LookRotation(
                forward,
                Vector3.up
            );
    }

    #endregion


    #region Visual


    private void UpdateVisualRotation(Vector3 forward)
    {
        if (!isActive ||
            characterVisual == null ||
            forward.sqrMagnitude < MIN_SQR_DIRECTION_MAGNITUDE)
        {
            return;
        }

        characterVisual.rotation =
            Quaternion.LookRotation(forward, Vector3.up) *
            Quaternion.Euler(0f, visualRotationOffsetY, 0f);
    }

    #endregion
}