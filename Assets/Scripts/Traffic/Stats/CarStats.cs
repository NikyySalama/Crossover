using UnityEngine;

[CreateAssetMenu(
    fileName = "CarStats",
    menuName = "Stats/Car"
)]
public class CarStats : ScriptableObject
{
    #region Properties

    [SerializeField]
    private float speed;

    public float Speed => speed;

    #endregion
}