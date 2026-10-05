using System.Collections.Generic;
using UnityEngine;

public class TransitionRoute : MonoBehaviour
{
    #region Properties

    [SerializeField]
    private List<Transform> waypoints;

    public IReadOnlyList<Transform> Waypoints => waypoints;

    #endregion
}