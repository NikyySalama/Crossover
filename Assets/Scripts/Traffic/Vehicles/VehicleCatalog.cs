using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "VehicleCatalog",
    menuName = "Traffic/Vehicle Catalog"
)]
public class VehicleCatalog : ScriptableObject
{
    #region Properties

    [SerializeField]
    private List<VehicleEntry> vehicles;

    #endregion


    #region Public Methods

    public GameObject GetPrefab(
        VehicleType vehicleType)
    {
        foreach (VehicleEntry vehicle in vehicles)
        {
            if (vehicle.Type == vehicleType)
            {
                return vehicle.Prefab;
            }
        }

        Debug.LogError(
            "No prefab configured for vehicle type: "
            + vehicleType
        );

        return null;
    }

    #endregion
}


[Serializable]
public class VehicleEntry
{
    #region Properties

    [SerializeField]
    private VehicleType type;

    [SerializeField]
    private GameObject prefab;

    public VehicleType Type => type;

    public GameObject Prefab => prefab;

    #endregion
}