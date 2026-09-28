using UnityEngine;

public class Turn : MonoBehaviour, IMovement
{
    private Player player;

    public float Speed => player.Stats.TurnSpeed;

    private void Awake()
    {
        player = GetComponent<Player>();
    }

    public void Move(Vector3 direction)
    {
        transform.Rotate(direction * Speed * Time.deltaTime);
    }
}