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
    private VehicleDetectionSettings detectionSettings;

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
        if (stats == null || detectionSettings == null ||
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
            detectionSettings.DetectionDistance,
            detectionSettings.VehicleLayer,
            QueryTriggerInteraction.Collide
        );
    }

    #endregion


    #region Gizmos

    private void OnDrawGizmosSelected()
    {
        if (carDetectionOrigin == null || detectionSettings == null)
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
            detectionSettings.DetectionDistance
        );

        Gizmos.DrawWireSphere(
            carDetectionOrigin.position +
            carDetectionOrigin.forward *
            detectionSettings.DetectionDistance,
            DETECTION_GIZMO_RADIUS
        );
    }

    #endregion
}
