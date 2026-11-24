using UnityEngine;

[CreateAssetMenu(fileName = "VehicleDetectionSettings", menuName = "Traffic/Vehicle Detection Settings")]
public class VehicleDetectionSettings : ScriptableObject
{
    [SerializeField, Min(0f)]
    private float detectionDistance = 1f;

    [SerializeField]
    private LayerMask vehicleLayer;

    public float DetectionDistance => detectionDistance;
    public LayerMask VehicleLayer => vehicleLayer;
}
