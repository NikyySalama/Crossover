using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class VehicleMovement : MonoBehaviour
{
    #region Constants

    private const float DETECTION_GIZMO_RADIUS = 0.08f;

    #endregion

    #region Properties

    [SerializeField]
    private CarStats stats;

    [SerializeField]
    private float carDetectionDistance = 1f;

    [SerializeField]
    private LayerMask carLayer;

    [SerializeField]
    private Transform carDetectionOrigin;

    private Rigidbody rb;

    #endregion


    #region Unity Methods

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (stats == null ||
            IsCarAhead())
        {
            return;
        }

        Vector3 movement =
            transform.forward *
            stats.Speed *
            Time.fixedDeltaTime;

        rb.MovePosition(
            rb.position + movement
        );
    }

    #endregion


    #region Detection

    private bool IsCarAhead()
    {
        if (carDetectionOrigin == null)
        {
            return false;
        }

        return Physics.Raycast(
            carDetectionOrigin.position,
            carDetectionOrigin.forward,
            carDetectionDistance,
            carLayer,
            QueryTriggerInteraction.Collide
        );
    }

    #endregion


    #region Gizmos

    private void OnDrawGizmosSelected()
    {
        if (carDetectionOrigin == null)
        {
            return;
        }

        Gizmos.DrawSphere(
            carDetectionOrigin.position,
            DETECTION_GIZMO_RADIUS
        );

        Gizmos.DrawRay(
            carDetectionOrigin.position,
            carDetectionOrigin.forward *
            carDetectionDistance
        );

        Gizmos.DrawWireSphere(
            carDetectionOrigin.position +
            carDetectionOrigin.forward *
            carDetectionDistance,
            DETECTION_GIZMO_RADIUS
        );
    }

    #endregion
}