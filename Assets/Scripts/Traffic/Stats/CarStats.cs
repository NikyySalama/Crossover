using UnityEngine;

[CreateAssetMenu(
    fileName = "CarStats",
    menuName = "Stats/Car"
)]
public class CarStats : ScriptableObject
{
    [SerializeField]
    private float speed;

    public float Speed => speed;
}
