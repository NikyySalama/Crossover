using UnityEngine;

// Brief, separated clouds carried across the fifth intersection by audible gusts.
public class WindCloudController : MonoBehaviour
{
    public enum CloudRoute
    {
        CrossStreet,
        PerpendicularStreet,
        DiagonalForward,
        DiagonalBackward,
        Foreground
    }

    [SerializeField]
    private GridLayout intersection;
    [SerializeField]
    private Material cloudMaterial;
    [SerializeField]
    private Mesh[] cloudMeshes;
    [SerializeField]
    private AudioSource wind;
    [SerializeField, Min(1f)]
    private float clearInterval = 6.5f;
    [SerializeField, Min(0.1f)]
    private float warningDuration = 0.8f;
    [SerializeField, Min(1f)]
    private float crossingDuration = 3.8f;
    [SerializeField]
    private float cloudHeight = 2.7f;
    private Transform[] clouds;
    private Renderer[] renderers;
    private Vector3 center;
    private float elapsed;
    private bool finished;
    private int lastGust = -1;
    private readonly int[] routeBag =
    {
        0,
        1,
        2,
        3,
        4
    };
    private int routeIndex = 5;
    private System.Random routeRandom;
    private Vector3 routeDirection;
    private Vector3 routeAcross;
    private Vector3 routeCenter;
    private float routeSpan;
    private float routeBend;
    private float routeOffset;
    private float routeHeight;
    public CloudRoute CurrentRoute { get; private set; }
    public float GustDuration => CurrentRoute == CloudRoute.Foreground ? crossingDuration * 0.72f : crossingDuration;
    public bool CloudsVisible { get; private set; }
    public float GustProgress { get; private set; }

    private void Awake()
    {
        foreach (Transform cell in intersection.GetCells())
        {
            center += cell.position * 0.25f;
        }

        routeRandom = new System.Random(System.Environment.TickCount ^ GetInstanceID());
        clouds = new Transform[2];
        renderers = new Renderer[2];
        for (int i = 0; i < clouds.Length; i++)
        {
            var cloud = new GameObject();
            cloud.name = "WindCloud" + (i + 1);
            cloud.transform.SetParent(transform, false);
            cloud.layer = 1;
            cloud.AddComponent<MeshFilter>().sharedMesh = cloudMeshes[i % cloudMeshes.Length];
            clouds[i] = cloud.transform;
            renderers[i] = cloud.AddComponent<MeshRenderer>();
            renderers[i].sharedMaterial = cloudMaterial;
            renderers[i].shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            renderers[i].receiveShadows = true;
            cloud.SetActive(false);
        }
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

    private void LateUpdate()
    {
        bool active = !finished && GameSession.CurrentState == GameplayState.Level5;
        if (!active)
        {
            Hide();
            return;
        }

        if (Time.timeScale == 0f)
        {
            wind.Pause();
            return;
        }

        elapsed += Time.deltaTime;
        float duration = clearInterval + warningDuration + crossingDuration;
        int gust = Mathf.FloorToInt(elapsed / duration);
        float phase = Mathf.Repeat(elapsed, duration) - clearInterval;
        if (phase >= 0f && lastGust != gust)
        {
            lastGust = gust;
            ChooseRoute(Camera.main);
            wind.Stop();
            wind.Play();
        }

        if (phase >= 0f && !wind.isPlaying && wind.time > 0f)
        {
            wind.UnPause();
        }

        wind.volume = 0.55f;
        GustProgress = Mathf.Clamp01((phase - warningDuration) / GustDuration);
        CloudsVisible = phase >= warningDuration && phase < warningDuration + GustDuration;
        Camera view = Camera.main;
        for (int i = 0; i < clouds.Length; i++)
        {
            clouds[i].gameObject.SetActive(CloudsVisible && view != null);
            if (!CloudsVisible || view == null)
            {
                continue;
            }

            bool foreground = CurrentRoute == CloudRoute.Foreground;
            float along = Mathf.Lerp(-routeSpan, routeSpan, GustProgress) - i * (foreground ? 1.7f : 2.4f);
            float across = routeOffset + (i == 0 ? -0.8f : 1.5f) + Mathf.Sin(GustProgress * Mathf.PI) * routeBend;
            clouds[i].position = routeCenter + routeDirection * along + routeAcross * across + (foreground ? Vector3.zero : Vector3.up * (routeHeight + i * 0.25f));
            clouds[i].rotation = Quaternion.Euler(0f, (i == 0 ? -12f : 24f) + gust % 3 * 13f, 0f);
            float fade = Mathf.SmoothStep(0, 1, GustProgress / 0.12f) * (1f - Mathf.SmoothStep(0, 1, (GustProgress - 0.86f) / 0.14f));
            float scale = foreground ? (i == 0 ? 3.4f : 2.7f) : (i == 0 ? 4.8f : 3.8f);
            clouds[i].localScale = Vector3.one * scale * Mathf.Lerp(0.85f, 1f, fade);
        }
    }

    private void ChooseRoute(Camera view)
    {
        // Shuffle a full bag: every five gusts include both streets, diagonals and a near pass.
        if (routeIndex >= routeBag.Length)
        {
            for (int i = routeBag.Length - 1; i > 0; i--)
            {
                int j = routeRandom.Next(i + 1);
                int saved = routeBag[i];
                routeBag[i] = routeBag[j];
                routeBag[j] = saved;
            }

            if (lastGust > 0 && routeBag[0] == (int)CurrentRoute)
            {
                int saved = routeBag[0];
                routeBag[0] = routeBag[1];
                routeBag[1] = saved;
            }

            routeIndex = 0;
        }

        CurrentRoute = (CloudRoute)routeBag[routeIndex++];
        float sign = routeRandom.Next(2) == 0 ? -1f : 1f;
        routeBend = (float)routeRandom.NextDouble() * 1.2f - 0.6f;
        routeOffset = (float)routeRandom.NextDouble() * 1.2f - 0.6f;
        routeHeight = cloudHeight + (float)routeRandom.NextDouble() * 0.35f;
        routeCenter = center;
        routeSpan = 15f;
        switch (CurrentRoute)
        {
            case CloudRoute.PerpendicularStreet:
                routeDirection = Vector3.forward;
                break;
            case CloudRoute.DiagonalForward:
                routeDirection = new Vector3(1, 0, 1).normalized;
                break;
            case CloudRoute.DiagonalBackward:
                routeDirection = new Vector3(1, 0, -1).normalized;
                break;
            case CloudRoute.Foreground:
                if (view != null)
                {
                    float angle = (routeRandom.Next(2) == 0 ? -1f : 1f) * 20f * Mathf.Deg2Rad;
                    routeDirection = view.transform.right * Mathf.Cos(angle) + view.transform.up * Mathf.Sin(angle);
                    routeAcross = view.transform.up * Mathf.Cos(angle) - view.transform.right * Mathf.Sin(angle);
                    const float distance = 3.8f;
                    routeCenter = view.transform.position + view.transform.forward * distance;
                    float halfHeight = view.orthographic ? view.orthographicSize : distance * Mathf.Tan(view.fieldOfView * Mathf.Deg2Rad * 0.5f);
                    routeSpan = halfHeight * Mathf.Max(view.aspect, 1f) + 3.2f;
                    routeOffset *= 0.35f;
                    routeDirection *= sign;
                    return;
                }

                routeDirection = Vector3.right;
                break;
            default:
                routeDirection = Vector3.right;
                break;
        }

        routeDirection *= sign;
        routeAcross = Vector3.Cross(Vector3.up, routeDirection).normalized;
    }

    private void Finish()
    {
        finished = true;
        Hide();
    }

    private void Hide()
    {
        CloudsVisible = false;
        if (clouds != null)
        {
            foreach (Transform cloud in clouds)
            {
                if (cloud != null)
                {
                    cloud.gameObject.SetActive(false);
                }
            }
        }

        if (wind != null)
        {
            wind.Stop();
        }
    }

    private void OnDisable() => Hide();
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
