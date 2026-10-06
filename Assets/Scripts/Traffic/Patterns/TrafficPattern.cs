using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "TrafficPattern",
    menuName = "Traffic/Traffic Pattern"
)]
public class TrafficPattern : ScriptableObject
{
    #region Properties

    [SerializeField]
    private List<TrafficStep> steps;

    public IReadOnlyList<TrafficStep> Steps => steps;
    public int StepCount => steps != null ? steps.Count : 0;

    #endregion
}
