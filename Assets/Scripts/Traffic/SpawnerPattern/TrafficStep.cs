using System;
using System.Collections.Generic;

[Serializable]
public class TrafficStep
{
    public List<TrafficLane> lanes;

    public float delayAfterStep = 1f;
}