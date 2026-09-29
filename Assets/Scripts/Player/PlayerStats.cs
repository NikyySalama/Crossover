using UnityEngine;

[CreateAssetMenu(
    fileName = "PlayerStats",
    menuName = "Stats/Player"
)]
public class PlayerStats : ScriptableObject
{
    [SerializeField]
    private float moveSpeed;

    [SerializeField]
    private float jumpHeight;

    [SerializeField]
    private float jumpDuration;

    public float MoveSpeed => moveSpeed;
    public float JumpHeight => jumpHeight;
    public float JumpDuration => jumpDuration;
}