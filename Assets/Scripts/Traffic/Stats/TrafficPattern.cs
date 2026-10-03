using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "TrafficPattern",
    menuName = "Traffic/Traffic Pattern"
)]
public class TrafficPattern : ScriptableObject
{
    [SerializeField]
    private List<TrafficStep> steps;

    public List<TrafficStep> Steps => steps;
}