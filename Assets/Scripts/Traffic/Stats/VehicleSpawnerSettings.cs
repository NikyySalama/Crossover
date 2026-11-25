using UnityEngine;

[CreateAssetMenu(fileName = "VehicleSpawnerSettings", menuName = "Traffic/Vehicle Spawner Settings")]
public class VehicleSpawnerSettings : ScriptableObject
{
    [SerializeField]
    private Vector3 spawnCheckSize = new Vector3(1f, 1.8f, 2.6f);

    [SerializeField]
    private Vector3 spawnCheckCenter = new Vector3(0f, 0.9f, 0f);

    [SerializeField]
    private LayerMask vehicleLayer;

    public Vector3 SpawnCheckSize => spawnCheckSize;
    public Vector3 SpawnCheckCenter => spawnCheckCenter;
    public LayerMask VehicleLayer => vehicleLayer;
}
