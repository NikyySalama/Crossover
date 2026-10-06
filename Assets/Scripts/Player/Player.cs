using UnityEngine;

public class Player : MonoBehaviour
{
    #region Properties

    [SerializeField]
    private PlayerStats stats;

    public PlayerStats Stats => stats;

    #endregion
}