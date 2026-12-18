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

    [SerializeField] private bool windTree;
    [SerializeField] private TreeApproach treeApproach;
    [SerializeField] private bool stormWave;
    public bool StormWave => stormWave;

    public bool WindTree => windTree;
    public TreeApproach TreeApproach => treeApproach;

    public IReadOnlyList<TrafficSpawnRequest> Spawns => spawns;

    public float DelayAfterStep => delayAfterStep;

    #endregion
}
