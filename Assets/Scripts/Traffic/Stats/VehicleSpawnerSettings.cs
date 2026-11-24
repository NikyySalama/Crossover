using UnityEngine;

[CreateAssetMenu(fileName = "VehicleSpawnerSettings", menuName = "Traffic/Vehicle Spawner Settings")]
public class VehicleSpawnerSettings : ScriptableObject
{
    [SerializeField, Min(0f)]
    private float spawnCheckRadius = 1.5f;

    [SerializeField]
    private LayerMask vehicleLayer;

    public float SpawnCheckRadius => spawnCheckRadius;
    public LayerMask VehicleLayer => vehicleLayer;
}
