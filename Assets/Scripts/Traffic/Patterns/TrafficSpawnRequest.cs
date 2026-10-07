using System;
using UnityEngine;

[Serializable]
public class TrafficSpawnRequest
{
    #region Properties

    [SerializeField]
    private TrafficLane lane;

    [SerializeField]
    private VehicleType vehicleType;

    public TrafficLane Lane => lane;

    public VehicleType VehicleType => vehicleType;

    #endregion
}