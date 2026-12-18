using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody)), RequireComponent(typeof(BoxCollider))]
public class FlyingDebrisHazard : MonoBehaviour
{
    [SerializeField] private Transform visual;
    private readonly HashSet<PlayerLives> hitPlayers = new HashSet<PlayerLives>();
    private Rigidbody body;
    private Vector3 origin;
    private Vector3 direction;
    private float speed;
    private float travelled;
    public bool IsCleared { get; private set; }
    private void Awake() => body = GetComponent<Rigidbody>();
    public void Initialize(Vector3 travelDirection, float travelSpeed)
    {
        origin = transform.position;
        direction = travelDirection;
        speed = travelSpeed;
    }
    private void FixedUpdate()
    {
        if (IsCleared || speed <= 0f) return;
        travelled += speed * Time.fixedDeltaTime;
        body.MovePosition(origin + direction * travelled + Vector3.up * (.12f * Mathf.Sin(travelled * 1.8f)));
        visual.Rotate(new Vector3(160,210,130) * Time.fixedDeltaTime,Space.Self);
        if (travelled < 24f) return;
        IsCleared = true;
        GetComponent<BoxCollider>().enabled = false;
        Destroy(gameObject);
    }
    public void TryHit(PlayerLives player)
    {
        if (IsCleared || hitPlayers.Contains(player) || player.IsInvulnerable) return;
        int lives = player.CurrentLives;
        player.TakeHit(direction);
        if (player.CurrentLives < lives) hitPlayers.Add(player);
    }
}
