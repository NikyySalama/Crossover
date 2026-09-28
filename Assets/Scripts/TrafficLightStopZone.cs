using UnityEngine;

public class TrafficLightStopZone : MonoBehaviour
{
    [SerializeField]
    private TrafficLightController trafficLight;

    private void OnTriggerEnter(Collider other)
    {
        CarMovement car = other.GetComponentInParent<CarMovement>();

        if (car != null)
        {
            car.WaitForTrafficLight(trafficLight);
        }
    }
}
