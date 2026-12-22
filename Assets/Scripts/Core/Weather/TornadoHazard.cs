using UnityEngine;

public class TornadoHazard : MonoBehaviour
{
    [SerializeField]
    private Transform funnel;
    [SerializeField]
    private Transform orbitingDebris;
    [SerializeField]
    private ParticleSystem dust;
    [SerializeField]
    private AudioSource rumble;
    private readonly Collider[] overlaps = new Collider[24];
    private Vector3 direction;
    private float speed;
    private float travelled;
    private float travelDistance = 24f;
    private float dustBudget;
    public bool IsCapturing { get; private set; }
    public bool IsCleared { get; private set; }

    public void Initialize(Vector3 travelDirection, float travelSpeed, float distance = 24f)
    {
        direction = travelDirection;
        speed = travelSpeed;
        travelDistance = distance;
        dust.Play();
        rumble.Play();
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
        {
            rumble.Pause();
            return;
        }

        if (!rumble.isPlaying && rumble.time > 0f)
        {
            rumble.UnPause();
        }

        funnel.Rotate(Vector3.up, -310f * Time.deltaTime, Space.Self);
        orbitingDebris.Rotate(Vector3.up, -430f * Time.deltaTime, Space.Self);
        EmitDust();
        if (IsCapturing || IsCleared || speed <= 0f)
        {
            return;
        }

        Vector3 before = transform.position;
        float step = speed * Time.deltaTime;
        transform.position += direction * step;
        travelled += step;
        // A vertical swept volume makes jumping over the funnel unsafe too.
        int count = Physics.OverlapBoxNonAlloc((before + transform.position) * .5f + Vector3.up * 1.9f, new Vector3(.46f, 2f, step * .5f + .46f), overlaps, Quaternion.LookRotation(direction, Vector3.up), ~0, QueryTriggerInteraction.Collide);
        for (int i = 0; i < count; i++)
        {
            var player = overlaps[i].GetComponentInParent<PlayerLives>();
            if (player == null || player.CurrentLives <= 0 || GameManager.Instance == null || GameManager.Instance.IsGameWon || GameManager.Instance.IsGameOver)
            {
                continue;
            }

            IsCapturing = true;
            player.CaughtByTornado(transform.position, direction);
            return;
        }

        if (travelled < travelDistance)
        {
            return;
        }

        IsCleared = true;
        Destroy(gameObject);
    }

    private void EmitDust()
    {
        dustBudget += Time.deltaTime * 100f;
        while (dustBudget >= 1f)
        {
            dustBudget -= 1f;
            float angle = Random.Range(0, Mathf.PI * 2f);
            float height = Random.value < .7f ? Random.Range(.1f, 3.3f) : Random.Range(3.3f, 13f);
            float radius = .22f + .7f * Mathf.Pow(Mathf.Clamp01(height / 3.25f), .82f) + Mathf.Max(0, height - 3.25f) * .07f;
            Vector3 radial = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle));
            dust.Emit(new ParticleSystem.EmitParams { position = transform.position + radial * radius + Vector3.up * height, velocity = Vector3.Cross(radial, Vector3.up) * Random.Range(1.8f, 3f) + Vector3.up * .7f, startLifetime = Random.Range(.35f, .7f), startSize = Random.Range(.28f, .55f), startColor = new Color(.48f, .53f, .6f, .35f) }, 1);
        }
    }

    public void Retire()
    {
        if (IsCapturing)
        {
            Destroy(gameObject, 1.35f);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
