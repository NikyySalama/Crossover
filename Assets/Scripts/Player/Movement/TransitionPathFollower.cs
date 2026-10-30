using System.Collections.Generic;
using UnityEngine;

public class TransitionPathFollower : MonoBehaviour
{
    #region Constants

    private const float MIN_SQR_DIRECTION_MAGNITUDE = 0.001f;

    #endregion


    #region Properties

    [Header("Path")]
    [SerializeField]
    private float waypointReachDistance = 0.1f;

    private IReadOnlyList<Transform> waypoints;
    private int targetWaypointIndex;
    private Vector3 pathPosition;

    private bool isCompleted;

    #endregion


    #region Getters

    public Vector3 PathPosition => pathPosition;
    public bool IsCompleted => isCompleted;

    #endregion


    #region Path

    public bool Initialize(TransitionRoute route)
    {
        if (route == null ||
            route.Waypoints == null ||
            route.Waypoints.Count < 2)
        {
            Debug.LogWarning(
                "Transition route needs at least 2 waypoints.",
                this
            );

            return false;
        }

        waypoints = route.Waypoints;
        pathPosition = waypoints[0].position;
        targetWaypointIndex = 1;
        isCompleted = false;

        return true;
    }

    public bool MoveAlongPath(float distance)
    {
        if (isCompleted || waypoints == null)
        {
            return false;
        }

        if (targetWaypointIndex >= waypoints.Count)
        {
            return false;
        }

        Vector3 targetPosition =
            waypoints[targetWaypointIndex].position;

        pathPosition = Vector3.MoveTowards(
            pathPosition,
            targetPosition,
            distance
        );

        if (Vector3.Distance(
                pathPosition,
                targetPosition
            ) > waypointReachDistance)
        {
            return false;
        }

        pathPosition = targetPosition;
        targetWaypointIndex++;

        if (targetWaypointIndex >= waypoints.Count)
        {
            isCompleted = true;
            return true;
        }

        return false;
    }

    public Vector3 GetCurrentDirection(
        Vector3 fallbackForward)
    {
        if (waypoints == null ||
            waypoints.Count < 2)
        {
            return fallbackForward;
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

        return direction.sqrMagnitude <
            MIN_SQR_DIRECTION_MAGNITUDE
                ? fallbackForward
                : direction.normalized;
    }

    #endregion
}