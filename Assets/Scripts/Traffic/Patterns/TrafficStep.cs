using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class TrafficStep
{
    #region Properties

    [SerializeField]
    private List<TrafficSpawnRequest> spawns;

    [SerializeField]
    private float delayAfterStep;

    public IReadOnlyList<TrafficSpawnRequest> Spawns => spawns;

    public float DelayAfterStep => delayAfterStep;

    #endregion
}