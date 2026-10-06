using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class TrafficStep
{
    #region Properties

    [SerializeField]
    private List<TrafficLane> lanes;

    [SerializeField]
    private float delayAfterStep = 1f;

    public IReadOnlyList<TrafficLane> Lanes => lanes;
    public float DelayAfterStep => delayAfterStep;

    #endregion
}
