using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class VehicleMovement : MonoBehaviour
{
    #region Constants

    private const float DETECTION_GIZMO_RADIUS = 0.08f;
    private const float EXIT_VISIBILITY_MARGIN = 2f;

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

    private bool isRetiring;
    private Camera exitCamera;
    private Renderer[] exitRenderers;
    private Plane[] exitFrustum;

    #endregion


    #region Unity Methods

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (stats == null ||
            (!isRetiring && IsCarAhead()))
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

    private void LateUpdate()
    {
        if (isRetiring && IsOutsideExitCamera())
        {
            Destroy(gameObject);
        }
    }

    #endregion


    #region Exit Cleanup

    public void Retire()
    {
        if (isRetiring)
        {
            return;
        }

        isRetiring = true;
        exitCamera = Camera.main;
        exitRenderers = GetComponentsInChildren<Renderer>(true);
        exitFrustum = new Plane[6];

        // Traffic keeps moving visually after the route ends, without affecting play.
        foreach (Collider vehicleCollider in GetComponentsInChildren<Collider>(true))
        {
            vehicleCollider.enabled = false;
        }
    }

    private bool IsOutsideExitCamera()
    {
        if (exitCamera == null)
        {
            return true;
        }

        GeometryUtility.CalculateFrustumPlanes(exitCamera, exitFrustum);

        foreach (Renderer vehicleRenderer in exitRenderers)
        {
            if (vehicleRenderer == null || !vehicleRenderer.enabled ||
                !vehicleRenderer.gameObject.activeInHierarchy)
            {
                continue;
            }

            Bounds bounds = vehicleRenderer.bounds;
            bounds.Expand(EXIT_VISIBILITY_MARGIN * 2f);

            if (GeometryUtility.TestPlanesAABB(exitFrustum, bounds))
            {
                return false;
            }
        }

        return true;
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
