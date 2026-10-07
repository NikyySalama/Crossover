using UnityEngine;

public class VehicleMovement : MonoBehaviour
{
    #region Properties

    [SerializeField]
    private CarStats stats;

    [SerializeField]
    private float carDetectionDistance = 1f;

    [SerializeField]
    private LayerMask carLayer;

    [SerializeField]
    private Transform carDetectionOrigin;

    #endregion


    #region Unity Methods

    private void Update()
    {
        if (stats == null ||
            IsCarAhead())
        {
            return;
        }

        transform.Translate(
            Vector3.forward *
            stats.Speed *
            Time.deltaTime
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
            QueryTriggerInteraction.Ignore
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
            0.08f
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
            0.08f
        );
    }

    #endregion
}
