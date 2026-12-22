using System.Collections.Generic;
using UnityEngine;

public class TransitionPathFollower : MonoBehaviour
{
    #region Constants

    private const float MIN_SQR_DIRECTION_MAGNITUDE = 0.00000001f;

    #endregion


    #region Properties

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

        // Spend only the requested travel distance, including when crossing a waypoint.
        // A proximity threshold must not snap the player through the final stretch.
        distance = Mathf.Max(0f, distance);
        while (targetWaypointIndex < waypoints.Count)
        {
            Vector3 targetPosition = waypoints[targetWaypointIndex].position;
            float remaining = Vector3.Distance(pathPosition, targetPosition);
            if (remaining > distance)
            {
                pathPosition = Vector3.MoveTowards(pathPosition, targetPosition, distance);
                return false;
            }

            pathPosition = targetPosition;
            distance -= remaining;
            targetWaypointIndex++;
        }

        isCompleted = true;
        return true;
    }

    public Vector3 GetCurrentDirection(
        Vector3 fallbackForward)
    {
        if (waypoints == null ||
            waypoints.Count < 2)
        {
            return fallbackForward;
        }

        // Use the segment's direction even when the remaining distance is tiny.
        // Falling back to the character's forward axis would rotate its lane offset.
        int segment = Mathf.Clamp(targetWaypointIndex, 1, waypoints.Count - 1);
        for (int i = segment; i < waypoints.Count; i++)
        {
            Vector3 direction = waypoints[i].position - waypoints[i - 1].position;
            direction.y = 0f;
            if (direction.sqrMagnitude >= MIN_SQR_DIRECTION_MAGNITUDE) return direction.normalized;
        }

        for (int i = segment - 1; i > 0; i--)
        {
            Vector3 direction = waypoints[i].position - waypoints[i - 1].position;
            direction.y = 0f;
            if (direction.sqrMagnitude >= MIN_SQR_DIRECTION_MAGNITUDE) return direction.normalized;
        }

        return fallbackForward;
    }

    #endregion
}
