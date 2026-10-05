using System;
using System.Collections.Generic;
using UnityEngine;

public class TransitionMovement : MonoBehaviour
{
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


    [Header("Automatic Movement")]

    [SerializeField]
    private float forwardSpeed = 5f;

    [SerializeField]
    private float waypointReachDistance = 0.1f;


    [Header("Lane Movement")]

    [SerializeField]
    private float laneOffset = 1.5f;

    [SerializeField]
    private float laneChangeSpeed = 7f;


    [Header("Jump")]

    [SerializeField]
    private float jumpHeight = 1.5f;

    [SerializeField]
    private float jumpDuration = 0.8f;


    private Rigidbody rb;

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


    #region Events

    public event Action TransitionCompleted;

    #endregion


    #region Unity Methods

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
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
        if (!isActive)
        {
            return;
        }

        UpdateCameraTarget();
    }

    #endregion


    #region Transition

    public void StartTransition(TransitionRoute route)
    {
        if (route == null ||
            route.Waypoints.Count < 2)
        {
            Debug.LogWarning(
                "Transition route needs at least 2 waypoints."
            );

            return;
        }

        waypoints = route.Waypoints;

        /*
         * Point0 represents the center of the street
         * at the beginning of the transition.
         */
        pathPosition = waypoints[0].position;

        targetWaypointIndex = 1;

        groundY = rb.position.y;

        SetInitialLane();

        isJumping = false;
        jumpTimer = 0f;

        isActive = true;

        ApplyPosition(0f);
        UpdateCameraTarget();
    }

    private void FinishTransition()
    {
        isActive = false;

        TransitionCompleted?.Invoke();
    }

    #endregion


    #region Initial Lane

    private void SetInitialLane()
    {
        Vector3 forward =
            GetCurrentDirection();

        Vector3 right =
            GetRightDirection(forward);

        Vector3 playerOffset =
            rb.position - pathPosition;

        float signedOffset =
            Vector3.Dot(
                playerOffset,
                right
            );

        /*
         * Start in whichever lane is closer
         * to the player's current position.
         */
        if (signedOffset >= 0f)
        {
            currentLane = Lane.Right;

            currentLateralOffset = laneOffset;
            targetLateralOffset = laneOffset;
        }
        else
        {
            currentLane = Lane.Left;

            currentLateralOffset = -laneOffset;
            targetLateralOffset = -laneOffset;
        }
    }

    #endregion


    #region Automatic Movement

    private void MoveAlongPath()
    {
        if (targetWaypointIndex >=
            waypoints.Count)
        {
            return;
        }

        Vector3 targetPosition =
            waypoints[targetWaypointIndex].position;

        pathPosition =
            Vector3.MoveTowards(
                pathPosition,
                targetPosition,
                forwardSpeed *
                Time.fixedDeltaTime
            );

        float distance =
            Vector3.Distance(
                pathPosition,
                targetPosition
            );

        if (distance >
            waypointReachDistance)
        {
            return;
        }

        pathPosition = targetPosition;

        targetWaypointIndex++;

        if (targetWaypointIndex >=
            waypoints.Count)
        {
            FinishTransition();
        }
    }

    #endregion


    #region Lane Movement

    public void MoveLeft()
    {
        if (!isActive ||
            currentLane == Lane.Left)
        {
            return;
        }

        currentLane = Lane.Left;

        targetLateralOffset =
            -laneOffset;

        ActionsManager.Instance?
            .PlayerMoved();
    }

    public void MoveRight()
    {
        if (!isActive ||
            currentLane == Lane.Right)
        {
            return;
        }

        currentLane = Lane.Right;

        targetLateralOffset =
            laneOffset;

        ActionsManager.Instance?
            .PlayerMoved();
    }

    private void UpdateLaneMovement()
    {
        currentLateralOffset =
            Mathf.MoveTowards(
                currentLateralOffset,
                targetLateralOffset,
                laneChangeSpeed *
                Time.fixedDeltaTime
            );
    }

    #endregion


    #region Jump

    public void Jump()
    {
        if (!isActive ||
            isJumping)
        {
            return;
        }

        isJumping = true;
        jumpTimer = 0f;

        ActionsManager.Instance?
            .PlayerJump();
    }

    private float UpdateJump()
    {
        if (!isJumping)
        {
            return 0f;
        }

        jumpTimer +=
            Time.fixedDeltaTime;

        float progress =
            Mathf.Clamp01(
                jumpTimer /
                jumpDuration
            );

        float jumpOffset =
            Mathf.Sin(
                progress * Mathf.PI
            ) * jumpHeight;

        if (progress >= 1f)
        {
            isJumping = false;
            jumpTimer = 0f;

            return 0f;
        }

        return jumpOffset;
    }

    #endregion


    #region Position

    private void ApplyPosition(
        float jumpOffset)
    {
        Vector3 forward =
            GetCurrentDirection();

        if (forward.sqrMagnitude < 0.001f)
        {
            forward = transform.forward;
        }

        Vector3 right = GetRightDirection(forward);

        Vector3 newPosition = pathPosition + right * currentLateralOffset;

        newPosition.y = groundY + jumpOffset;

        rb.MovePosition(
            newPosition
        );

        UpdateVisualRotation(forward);
    }

    private Vector3 GetCurrentDirection()
    {
        if (waypoints == null ||
            waypoints.Count < 2)
        {
            return transform.forward;
        }

        if (targetWaypointIndex >=
            waypoints.Count)
        {
            Vector3 finalDirection =
                waypoints[waypoints.Count - 1].position -
                waypoints[waypoints.Count - 2].position;

            finalDirection.y = 0f;

            return
                finalDirection.normalized;
        }

        Vector3 direction =
            waypoints[targetWaypointIndex].position -
            pathPosition;

        direction.y = 0f;

        if (direction.sqrMagnitude <
            0.001f)
        {
            return transform.forward;
        }

        return direction.normalized;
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

        Vector3 forward =
            GetCurrentDirection();

        if (forward.sqrMagnitude <
            0.001f)
        {
            forward =
                transform.forward;
        }

        cameraTarget.position =
            pathPosition +
            forward *
            cameraLookAhead +
            Vector3.up *
            cameraTargetHeight;

        cameraTarget.rotation =
            Quaternion.LookRotation(
                forward,
                Vector3.up
            );
    }

    #endregion

    #region Visual
    private void UpdateVisualRotation(
        Vector3 forward)
    {
        if (characterVisual == null)
        {
            return;
        }

        if (forward.sqrMagnitude < 0.001f)
        {
            return;
        }

        characterVisual.rotation =
            Quaternion.LookRotation(
                forward,
                Vector3.up
            )
            *
            Quaternion.Euler(
                0f,
                visualRotationOffsetY,
                0f
            );
    }

    #endregion
}