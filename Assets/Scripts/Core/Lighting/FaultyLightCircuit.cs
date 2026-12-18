using UnityEngine;

// Shared timing leaves the entire intersection dark between ignition attempts,
// regardless of how many lamps are placed along the incoming streets.
public sealed class FaultyLightCircuit : MonoBehaviour
{
    [SerializeField] private FaultyStreetLight[] lamps;
    [SerializeField] private Vector2 initialDelay = new Vector2(5f,10f);
    [SerializeField] private Vector2 darkInterval = new Vector2(5f,10f);
    private System.Random random;
    private FaultyStreetLight active;
    private float remaining;
    private int lastLamp = -1;

    private void Awake()
    {
        random = new System.Random(System.Environment.TickCount ^ GetInstanceID());
        remaining = Delay(initialDelay);
    }

    private void Update()
    {
        var game = GameManager.Instance;
        if (GameSession.CurrentState != GameplayState.Level8 ||
            (game != null && (game.IsGameOver || game.IsGameWon)))
        {
            if (active != null) active.CancelAttempt();
            active = null;
            return;
        }
        if (Time.timeScale == 0f) return;
        if (active != null)
        {
            if (active.IsAttempting) return;
            active = null;
            remaining = Delay(darkInterval);
            return;
        }
        remaining -= Time.deltaTime;
        if (remaining > 0f || lamps == null || lamps.Length == 0) return;
        int next = random.Next(lamps.Length);
        if (lamps.Length > 1 && next == lastLamp) next = (next + 1) % lamps.Length;
        lastLamp = next;
        active = lamps[next];
        if (active != null) active.BeginAttempt();
        else remaining = Delay(darkInterval);
    }

    private float Delay(Vector2 range) => Mathf.Lerp(range.x,range.y,(float)random.NextDouble());

    private void OnDisable()
    {
        if (active != null) active.CancelAttempt();
        active = null;
    }
}
