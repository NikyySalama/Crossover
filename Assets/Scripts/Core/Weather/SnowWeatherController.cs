using System.Collections.Generic;
using UnityEngine;

// Snow affects both endpoints of a grid step, so entering and leaving a drift
// take equally long. The penalty follows the remaining snow, including mid-step.
public class SnowWeatherController : MonoBehaviour
{
    [SerializeField]
    private GridLayout intersection;
    [SerializeField]
    private TrafficPatternController traffic;
    [SerializeField]
    private ParticleSystem snowfall;
    [SerializeField]
    private ParticleSystem impactSnow;
    [SerializeField]
    private Mesh snowballMesh;
    [SerializeField]
    private Mesh moundMesh;
    [SerializeField]
    private Mesh warningMesh;
    [SerializeField]
    private Material snowMaterial;
    [SerializeField]
    private Material warningMaterial;
    [SerializeField, Min(2f)]
    private float dropInterval = 4.5f;
    [SerializeField, Min(1f)]
    private float meltDuration = 11f;
    [SerializeField, Range(.15f, 1f)]
    private float freshSnowSpeed = .4f;
    [SerializeField, Min(.3f)]
    private float warningDuration = .8f;
    [SerializeField, Min(.3f)]
    private float fallDuration = 1.05f;
    private Transform[] cells;
    private readonly Transform[] mounds = new Transform[4];
    private readonly float[] amounts = new float[4];
    private Transform ball;
    private Transform warning;
    private Vector2 cellSize;
    private float nextDrop = 2f;
    private float dropAge;
    private int target = -1;
    private int previousTarget = -1;
    private bool finished;
    private Vector3 previousBallPosition;
    private readonly Collider[] hitColliders = new Collider[16];
    private readonly HashSet<PlayerLives> hitPlayers = new HashSet<PlayerLives>();
    public int FallingCell => target;
    public int ImpactCount { get; private set; }

    public float SnowAmount(int cell) => amounts[cell];
    private void Awake()
    {
        cells = intersection.GetCells();
        Vector3 across = intersection.TopRight.position - intersection.TopLeft.position;
        Vector3 along = intersection.BottomLeft.position - intersection.TopLeft.position;
        cellSize = new Vector2(across.magnitude, along.magnitude);
        Quaternion orientation = Quaternion.LookRotation(along.normalized, Vector3.up);
        for (int i = 0; i < 4; i++)
        {
            mounds[i] = MakeVisual("SnowDrift" + i, moundMesh, snowMaterial);
            mounds[i].position = cells[i].position + Vector3.up * .015f;
            mounds[i].rotation = orientation;
            mounds[i].gameObject.SetActive(false);
        }

        ball = MakeVisual("FallingSnowball", snowballMesh, snowMaterial);
        warning = MakeVisual("SnowLandingWarning", warningMesh, warningMaterial);
        warning.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        ball.gameObject.SetActive(false);
        warning.gameObject.SetActive(false);
        snowfall.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        impactSnow.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    private Transform MakeVisual(string label, Mesh mesh, Material material)
    {
        var visual = new GameObject(label);
        visual.transform.SetParent(transform, false);
        visual.AddComponent<MeshFilter>().sharedMesh = mesh;
        visual.AddComponent<MeshRenderer>().sharedMaterial = material;
        return visual.transform;
    }

    private void Start()
    {
        if (ActionsManager.Instance == null)
        {
            return;
        }

        ActionsManager.Instance.OnGameWon += Finish;
        ActionsManager.Instance.OnGameOver += Finish;
    }

    private void Update()
    {
        if (finished || GameSession.CurrentState != GameplayState.Level7)
        {
            ClearSnow();
            return;
        }

        if (!snowfall.isPlaying && Time.timeScale > 0f)
        {
            snowfall.Play();
        }

        if (Time.timeScale == 0f)
        {
            return;
        }

        for (int i = 0; i < 4; i++)
        {
            amounts[i] = Mathf.Max(0f, amounts[i] - Time.deltaTime / meltDuration);
            bool visible = amounts[i] > 0f;
            mounds[i].gameObject.SetActive(visible);
            if (visible)
            {
                float footprint = Mathf.Sqrt(amounts[i]);
                mounds[i].localScale = new Vector3(cellSize.x * footprint, amounts[i] * .38f, cellSize.y * footprint);
            }
        }

        if (target >= 0)
        {
            dropAge += Time.deltaTime;
            Vector3 ground = cells[target].position;
            warning.localScale = Vector3.one * (1.15f + Mathf.Sin(dropAge * 9f) * .06f);
            if (dropAge >= warningDuration)
            {
                ball.gameObject.SetActive(true);
                float fall = Mathf.Clamp01((dropAge - warningDuration) / fallDuration);
                ball.position = ground + Vector3.up * Mathf.Lerp(9f, .56f, fall * fall);
                ball.rotation = Quaternion.Euler(fall * 95f, fall * 35f, 15f);
                ball.localScale = Vector3.one * 1.2f;
                CheckBallHits();
                if (finished || target < 0)
                {
                    return;
                }

                if (fall >= 1f)
                {
                    Land();
                }
            }
        }
        else if (traffic.IsRunning)
        {
            nextDrop -= Time.deltaTime;
            if (nextDrop <= 0f)
            {
                BeginDrop();
            }
        }
    }

    private void BeginDrop()
    {
        // Prefer clear quadrants and avoid repeating the last landing.
        int start = Random.Range(0, 4);
        target = start;
        float lowest = float.MaxValue;
        for (int n = 0; n < 4; n++)
        {
            int cell = (start + n) % 4;
            float weight = amounts[cell] + (cell == previousTarget ? 2f : 0f);
            if (weight < lowest)
            {
                lowest = weight;
                target = cell;
            }
        }

        previousTarget = target;
        previousBallPosition = cells[target].position + Vector3.up * 9f;
        hitPlayers.Clear();
        dropAge = 0f;
        warning.position = cells[target].position + Vector3.up * .025f;
        warning.gameObject.SetActive(true);
    }

    private void Land()
    {
        amounts[target] = 1f;
        ImpactCount++;
        if (!impactSnow.isPlaying)
        {
            impactSnow.Play();
        }

        for (int i = 0; i < 24; i++)
        {
            Vector3 spread = Random.insideUnitSphere;
            spread.y = Mathf.Abs(spread.y);
            impactSnow.Emit(new ParticleSystem.EmitParams { position = cells[target].position + Vector3.up * .2f, velocity = spread * Random.Range(1f, 2.6f), startSize = Random.Range(.07f, .17f), startLifetime = Random.Range(.35f, .65f), startColor = Color.white }, 1);
        }

        ball.gameObject.SetActive(false);
        warning.gameObject.SetActive(false);
        target = -1;
        nextDrop = dropInterval - warningDuration - fallDuration;
    }

    private void CheckBallHits()
    {
        // Sweep the visible ball's radius between frames so a fast falling ball
        // cannot skip the player's head at a low frame rate.
        int count = Physics.OverlapCapsuleNonAlloc(previousBallPosition, ball.position, .6f, hitColliders, ~0, QueryTriggerInteraction.Collide);
        previousBallPosition = ball.position;
        for (int i = 0; i < count; i++)
        {
            var player = hitColliders[i].GetComponentInParent<PlayerLives>();
            if (player == null || hitPlayers.Contains(player) || player.IsInvulnerable)
            {
                continue;
            }

            int lives = player.CurrentLives;
            player.TakeHit(Vector3.down);
            if (player.CurrentLives < lives)
            {
                hitPlayers.Add(player);
            }

            // The final life can synchronously end the level and clear this drop.
            if (finished || target < 0)
            {
                return;
            }
        }
    }

    public float GetMoveSpeedMultiplier(GridLayout grid, Vector3 from, Vector3 to)
    {
        if (finished || grid != intersection || GameSession.CurrentState != GameplayState.Level7)
        {
            return 1f;
        }

        float depth = Mathf.Max(amounts[ClosestCell(from)], amounts[ClosestCell(to)]);
        return Mathf.Lerp(1f, freshSnowSpeed, depth);
    }

    private int ClosestCell(Vector3 position)
    {
        int closest = 0;
        float distance = float.MaxValue;
        for (int i = 0; i < cells.Length; i++)
        {
            Vector3 delta = cells[i].position - position;
            delta.y = 0f;
            if (delta.sqrMagnitude < distance)
            {
                distance = delta.sqrMagnitude;
                closest = i;
            }
        }

        return closest;
    }

    private void ClearSnow()
    {
        target = -1;
        for (int i = 0; i < 4; i++)
        {
            amounts[i] = 0f;
            if (mounds[i] != null)
            {
                mounds[i].gameObject.SetActive(false);
            }
        }

        if (ball != null)
        {
            ball.gameObject.SetActive(false);
        }

        if (warning != null)
        {
            warning.gameObject.SetActive(false);
        }

        if (snowfall != null && (snowfall.isPlaying || snowfall.particleCount > 0))
        {
            snowfall.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        if (impactSnow != null && (impactSnow.isPlaying || impactSnow.particleCount > 0))
        {
            impactSnow.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }

    private void Finish()
    {
        finished = true;
        ClearSnow();
    }

    private void OnDisable() => ClearSnow();
    private void OnDestroy()
    {
        if (ActionsManager.Instance == null)
        {
            return;
        }

        ActionsManager.Instance.OnGameWon -= Finish;
        ActionsManager.Instance.OnGameOver -= Finish;
    }
}
