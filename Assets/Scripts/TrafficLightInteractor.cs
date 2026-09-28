using UnityEngine;

public class TrafficLightInteractor : MonoBehaviour
{
    [SerializeField]
    private KeyCode interactionKey = KeyCode.Space;

    private TrafficLightController currentTrafficLight;

    private void Update()
    {
        if (Input.GetKeyDown(interactionKey) &&
            currentTrafficLight != null)
        {
            currentTrafficLight.ToggleState();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        TrafficLightController trafficLight =
            other.GetComponentInParent<TrafficLightController>();

        if (trafficLight != null)
        {
            currentTrafficLight = trafficLight;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        TrafficLightController trafficLight =
            other.GetComponentInParent<TrafficLightController>();

        if (trafficLight == currentTrafficLight)
        {
            currentTrafficLight = null;
        }
    }
}
