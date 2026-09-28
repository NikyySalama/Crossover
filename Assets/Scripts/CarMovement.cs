using UnityEngine;

public class CarMovement : MonoBehaviour
{
    [SerializeField]
    private CarStats stats;
    [SerializeField]
    private float carDetectionDistance = 1f;
    [SerializeField]
    private LayerMask carLayer;
    [SerializeField]
    private Transform carDetectionOrigin;
    private TrafficLightController trafficLightToObey;
    public void WaitForTrafficLight(TrafficLightController trafficLight)
    {
        trafficLightToObey = trafficLight;
    }
    void Update()
    {
        if (IsCarAhead())
        {
            return;
        }
        if (trafficLightToObey != null)
        {
            // Mientras esté rojo o amarillo, espera.
            if (!trafficLightToObey.CanCarsMove)
            {
                return;
            }

            // Llegó el verde.
            // A partir de ahora el auto ya tiene permiso para cruzar
            // y deja de consultar este semáforo.
            trafficLightToObey = null;
        }

        transform.Translate(
            Vector3.forward * stats.Speed * Time.deltaTime
        );
    }
    private bool IsCarAhead()
    {
        return Physics.Raycast(
            carDetectionOrigin.position,
            carDetectionOrigin.forward,
            carDetectionDistance,
            carLayer
        );
    }

    private void OnDrawGizmosSelected()
    {
        if (carDetectionOrigin == null)
            return;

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
}