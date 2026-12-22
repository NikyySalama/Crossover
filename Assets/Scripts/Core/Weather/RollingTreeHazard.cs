using System.Collections.Generic;
using UnityEngine;

public enum TreeApproach
{
    FromWest,
    FromEast,
    FromNorth,
    FromSouth
}

[RequireComponent(typeof(Rigidbody))]
public class RollingTreeHazard : MonoBehaviour
{
    [SerializeField]
    private Transform rollingVisual;
    [SerializeField, Min(0.1f)]
    private float radius = 0.4f;
    private readonly HashSet<PlayerLives> hitPlayers = new HashSet<PlayerLives>();
    private Rigidbody body;
    private BoxCollider[] hitBoxes;
    private Vector3 direction;
    private float speed;
    private float travelled;
    private float distance;
    private bool initialized;
    public bool IsCleared { get; private set; }
    public Vector3 TravelDirection => direction;
    public float Radius => radius;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        hitBoxes = GetComponentsInChildren<BoxCollider>();
    }

    public void Initialize(Vector3 travelDirection, float travelSpeed, float travelDistance)
    {
        direction = travelDirection.normalized;
        speed = travelSpeed;
        distance = travelDistance;
        initialized = true;
    }

    private void FixedUpdate()
    {
        if (!initialized || IsCleared)
        {
            return;
        }

        float step = speed * Time.fixedDeltaTime;
        body.MovePosition(body.position + direction * step);
        rollingVisual.Rotate(Vector3.forward, step / radius * Mathf.Rad2Deg, Space.Self);
        travelled += step;
        if (travelled < distance)
        {
            return;
        }

        IsCleared = true;
        foreach (var hitBox in hitBoxes)
        {
            hitBox.enabled = false;
        }

        Destroy(gameObject);
    }

    public void TryHit(PlayerLives player)
    {
        if (!initialized || IsCleared || hitPlayers.Contains(player) || player.IsInvulnerable)
        {
            return;
        }

        int lives = player.CurrentLives;
        player.TakeHit(direction);
        if (player.CurrentLives < lives)
        {
            hitPlayers.Add(player);
        }
    }
}
