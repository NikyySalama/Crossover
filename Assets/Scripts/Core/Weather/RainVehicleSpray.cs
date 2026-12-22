using UnityEngine;

// Only vehicles spawned during rain receive this lightweight emitter.
public class RainVehicleSpray : MonoBehaviour
{
    private RainWeatherController weather;
    private float cooldown;
    public void Initialize(RainWeatherController controller) => weather = controller;
    private void Update()
    {
        if (weather == null || !weather.IsRaining)
        {
            return;
        }

        cooldown -= Time.deltaTime;
        if (cooldown > 0f || !weather.IsInPuddle(transform.position))
        {
            return;
        }

        cooldown = 0.08f;
        weather.EmitSpray(transform.position, transform.forward);
    }
}
