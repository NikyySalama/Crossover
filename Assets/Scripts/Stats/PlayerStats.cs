using UnityEngine;

[CreateAssetMenu(
    fileName = "PlayerStats",
    menuName = "Stats/Player"
)]
public class PlayerStats : ScriptableObject
{
    [SerializeField]
    private float walkSpeed;

    [SerializeField]
    private float turnSpeed;

    public float WalkSpeed => walkSpeed;
    public float TurnSpeed => turnSpeed;
}