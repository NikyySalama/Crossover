using UnityEngine;

public class VehicleSpawner : MonoBehaviour
{
    #region Properties

    [SerializeField]
    private TrafficLane lane;

    [SerializeField]
    private VehicleCatalog vehicleCatalog;

    [SerializeField]
    private VehicleSpawnerSettings settings;

    public TrafficLane Lane => lane;

    #endregion


    #region Spawn

    public bool CanSpawn()
    {
        return !Physics.CheckBox(
            transform.position + transform.rotation * settings.SpawnCheckCenter,
            settings.SpawnCheckSize * 0.5f,
            transform.rotation,
            settings.VehicleLayer,
            QueryTriggerInteraction.Collide
        );
    }

    public GameObject Spawn(VehicleType vehicleType)
    {
        GameObject vehiclePrefab =
            vehicleCatalog.GetPrefab(
                vehicleType
            );

        if (vehiclePrefab == null)
        {
            return null;
        }

        GameObject vehicle = Instantiate(
            vehiclePrefab,
            transform.position,
            transform.rotation
        );

        RainWeatherController.Instance?.AttachVehicleSpray(vehicle);
        return vehicle;
    }

    public bool TrySpawn(
        VehicleType vehicleType)
    {
        if (!CanSpawn())
        {
            return false;
        }

        return Spawn(vehicleType) != null;
    }

    #endregion


    #region Gizmos

    private void OnDrawGizmosSelected()
    {
        if (settings == null)
        {
            return;
        }

        Matrix4x4 previousMatrix = Gizmos.matrix;

        Gizmos.matrix = Matrix4x4.TRS(
            transform.position,
            transform.rotation,
            Vector3.one
        );

        Gizmos.DrawWireCube(
            settings.SpawnCheckCenter,
            settings.SpawnCheckSize
        );

        Gizmos.matrix = previousMatrix;
    }

    #endregion
}
