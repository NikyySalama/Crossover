using UnityEngine;

public class CarMovement : MonoBehaviour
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
        if (IsCarAhead())
        {
            return;
        }

        transform.Translate(
            Vector3.forward * stats.Speed * Time.deltaTime
        );
    }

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
            carDetectionOrigin.forward * carDetectionDistance
        );

        Gizmos.DrawWireSphere(
            carDetectionOrigin.position +
            carDetectionOrigin.forward * carDetectionDistance,
            0.08f
        );
    }

    #endregion


    #region Methods

    private bool IsCarAhead()
    {
        return Physics.Raycast(
            carDetectionOrigin.position,
            carDetectionOrigin.forward,
            carDetectionDistance,
            carLayer
        );
    }

    #endregion
}