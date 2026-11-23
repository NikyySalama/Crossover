using UnityEngine;

public class VehicleSpawner : MonoBehaviour
{
    #region Properties

    [SerializeField]
    private TrafficLane lane;

    [SerializeField]
    private VehicleCatalog vehicleCatalog;

    [SerializeField]
    private float spawnCheckRadius = 1.5f;

    [SerializeField]
    private LayerMask vehicleLayer;

    public TrafficLane Lane => lane;

    #endregion


    #region Spawn

    public bool CanSpawn()
    {
        return !Physics.CheckSphere(
            transform.position,
            spawnCheckRadius,
            vehicleLayer,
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

        return Instantiate(
            vehiclePrefab,
            transform.position,
            transform.rotation
        );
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
        Gizmos.DrawWireSphere(
            transform.position,
            spawnCheckRadius
        );
    }

    #endregion
}
