using UnityEngine;

// Rain belongs to the fourth level and its approach; puddles remain through its exit.
public class RainWeatherController : MonoBehaviour
{
    public static RainWeatherController Instance { get; private set; }

    [Header("Scene")]
    [SerializeField]
    private Transform player;
    [SerializeField]
    private GridLayout rainyIntersection;
    [SerializeField]
    private ParticleSystem rain;
    [SerializeField]
    private ParticleSystem spray;
    [SerializeField]
    private GameObject puddles;
    [SerializeField]
    private AudioSource ambience;
    [SerializeField]
    private Material rainCurtainMaterial;
    [Header("Shower cycle (seconds)")]
    [SerializeField, Min(1f)]
    private float calmDuration = 6f;
    [SerializeField, Min(1f)]
    private float showerDuration = 4f;
    [SerializeField, Min(0.1f)]
    private float fadeDuration = 2f;
    [SerializeField, Min(0f)]
    private float calmEmission = 650f;
    [SerializeField, Min(0f)]
    private float showerEmission = 1900f;
    public float Intensity { get; private set; }
    public bool IsRaining => Intensity > 0.05f;

    private float elapsed;
    private bool finished;
    private bool capturedFog;
    private bool originalFog;
    private FogMode originalMode;
    private Color originalColor;
    private float originalStart, originalEnd, originalDensity;
    private Vector3 intersectionCenter;
    private Transform curtain;
    private MeshRenderer curtainRenderer;
    private MaterialPropertyBlock curtainProperties;
    private float weatherTime;
    private Transform[] puddleSurfaces;
    public float CurtainStrength { get; private set; }

    private void Awake()
    {
        Instance = this;
        foreach (Transform cell in rainyIntersection.GetCells())
        {
            intersectionCenter += cell.position * 0.25f;
        }

        rain.gameObject.SetActive(false);
        spray.gameObject.SetActive(false);
        rain.gameObject.layer = 1; // TransparentFX: excluded from the water reflection capture.
        spray.gameObject.layer = 1;
        puddles.SetActive(false);
        var surfaces = puddles.GetComponentsInChildren<MeshRenderer>(true);
        puddleSurfaces = new Transform[surfaces.Length];
        for (int i = 0; i < surfaces.Length; i++)
        {
            puddleSurfaces[i] = surfaces[i].transform;
        }

        gameObject.AddComponent<PuddlePlanarReflection>().Initialize(surfaces);
        if (rainCurtainMaterial != null)
        {
            var sheet = GameObject.CreatePrimitive(PrimitiveType.Quad);
            sheet.name = "ApproachRainCurtains";
            sheet.layer = 1;
            Destroy(sheet.GetComponent<Collider>());
            curtain = sheet.transform;
            curtainRenderer = sheet.GetComponent<MeshRenderer>();
            curtainRenderer.sharedMaterial = rainCurtainMaterial;
            curtainRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            curtainRenderer.receiveShadows = false;
            curtainProperties = new MaterialPropertyBlock();
            sheet.SetActive(false);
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
        bool approach = GameSession.CurrentState == GameplayState.Transition3To4;
        bool active = !finished && (approach || GameSession.CurrentState == GameplayState.Level4);
        float target = 0f;
        if (active)
        {
            if (!capturedFog)
            {
                CaptureFog();
            }

            elapsed += Time.deltaTime;
            // Calm -> build-up -> heavy shower -> clearing. No abrupt visibility cuts.
            float cycle = Mathf.Repeat(elapsed, calmDuration + showerDuration + 2f * fadeDuration);
            float shower = Mathf.SmoothStep(0f, 1f, (cycle - calmDuration) / fadeDuration) * (1f - Mathf.SmoothStep(0f, 1f, (cycle - calmDuration - fadeDuration - showerDuration) / fadeDuration));
            target = approach ? 0.35f : Mathf.Lerp(0.4f, 1f, shower);
        }

        Intensity = Mathf.MoveTowards(Intensity, target, Time.deltaTime / fadeDuration);
        weatherTime += Time.deltaTime;
        UpdateCurtains();
        bool visible = Intensity > 0.001f;
        rain.gameObject.SetActive(visible);
        spray.gameObject.SetActive(visible);
        // Wet ground outlasts the shower, until the outgoing transition completes.
        puddles.SetActive(approach || GameSession.CurrentState == GameplayState.Level4 ||
            GameSession.CurrentState == GameplayState.Transition4To5);
        if (visible)
        {
            rain.transform.position = player.position + Vector3.up * 12f;
            if (!rain.isPlaying)
            {
                rain.Play();
            }

            if (!spray.isPlaying)
            {
                spray.Play();
            }

            var emission = rain.emission;
            emission.rateOverTime = Mathf.Lerp(calmEmission, showerEmission, Intensity) * Mathf.Clamp01(Intensity * 3f);
            var main = rain.main;
            main.startColor = new Color(0.68f, 0.83f, 1f, Mathf.Lerp(0.16f, 0.34f, Intensity));
            // Atmospheric background only; localized curtains provide the visibility challenge.
            if (active)
            {
                RenderSettings.fog = true;
                RenderSettings.fogMode = FogMode.Linear;
                RenderSettings.fogColor = Color.Lerp(originalColor, new Color(0.19f, 0.26f, 0.34f), Intensity);
                RenderSettings.fogStartDistance = Mathf.Lerp(30f, 14f, Intensity);
                RenderSettings.fogEndDistance = Mathf.Lerp(70f, 38f, Intensity);
            }
            else if (capturedFog)
            {
                RestoreFog();
            }
        }
        else if (capturedFog)
        {
            RestoreFog();
        }

        if (ambience != null)
        {
            float sfx = AudioManager.Instance != null ? AudioManager.Instance.SFXVolume : 1f;
            // Mixer routing handles the user's SFX volume; this only handles pause and weather.
            ambience.volume = Intensity * 0.32f;
            if (Time.timeScale == 0f || !visible || sfx <= 0f)
            {
                ambience.Pause();
            }
            else if (!ambience.isPlaying)
            {
                ambience.Play();
            }
        }
    }

    public void AttachVehicleSpray(GameObject vehicle)
    {
        if (!IsRaining)
        {
            return;
        }

        vehicle.AddComponent<RainVehicleSpray>().Initialize(this);
    }

    private void UpdateCurtains()
    {
        CurtainStrength = GameSession.CurrentState == GameplayState.Level4 ? Mathf.SmoothStep(0f, 1f, (Intensity - 0.42f) / 0.58f) : 0f;
        if (curtain == null)
        {
            return;
        }

        Camera view = Camera.main;
        bool show = view != null && CurtainStrength > 0.001f;
        curtain.gameObject.SetActive(show);
        if (!show)
        {
            return;
        }

        curtain.SetParent(view.transform, false);
        float distance = view.nearClipPlane + 0.1f;
        float height = view.orthographic ? view.orthographicSize * 2f : 2f * distance * Mathf.Tan(view.fieldOfView * Mathf.Deg2Rad * 0.5f);
        curtain.localPosition = Vector3.forward * distance;
        curtain.localRotation = Quaternion.identity;
        curtain.localScale = new Vector3(height * view.aspect, height, 1f);
        curtainProperties.SetVector("_IntersectionCenter", intersectionCenter);
        curtainProperties.SetFloat("_Intensity", CurtainStrength);
        curtainProperties.SetFloat("_WeatherTime", weatherTime);
        curtainRenderer.SetPropertyBlock(curtainProperties);
    }

    public bool IsInPuddle(Vector3 position)
    {
        // Follow the actual scattered patches instead of the former four large strips.
        foreach (Transform surface in puddleSurfaces)
        {
            Vector3 local = surface.InverseTransformPoint(position);
            if (local.x * local.x + local.y * local.y < 0.16f)
            {
                return true;
            }
        }

        return false;
    }

    public void EmitSpray(Vector3 position, Vector3 forward)
    {
        if (!IsRaining || !spray.gameObject.activeInHierarchy)
        {
            return;
        }

        Vector3 right = Vector3.Cross(Vector3.up, forward);
        for (int side = -1; side <= 1; side += 2)
        {
            for (int i = 0; i < 5; i++)
            {
                var particle = new ParticleSystem.EmitParams
                {
                    position = position + right * (side * 0.6f) + Vector3.up * 0.12f,
                    velocity = right * (side * Random.Range(1.2f, 2.5f)) - forward * 0.8f + Vector3.up * Random.Range(1.2f, 2.8f),
                    startSize = Random.Range(0.22f, 0.45f),
                    startLifetime = Random.Range(0.35f, 0.65f),
                    startColor = new Color(0.7f, 0.84f, 0.95f, 0.24f)
                };
                spray.Emit(particle, 1);
            }
        }
    }

    private void Finish() => finished = true;
    private void CaptureFog()
    {
        originalFog = RenderSettings.fog;
        originalMode = RenderSettings.fogMode;
        originalColor = RenderSettings.fogColor;
        originalStart = RenderSettings.fogStartDistance;
        originalEnd = RenderSettings.fogEndDistance;
        originalDensity = RenderSettings.fogDensity;
        capturedFog = true;
    }

    private void RestoreFog()
    {
        RenderSettings.fog = originalFog;
        RenderSettings.fogMode = originalMode;
        RenderSettings.fogColor = originalColor;
        RenderSettings.fogStartDistance = originalStart;
        RenderSettings.fogEndDistance = originalEnd;
        RenderSettings.fogDensity = originalDensity;
        capturedFog = false;
    }

    private void OnDisable()
    {
        if (capturedFog)
        {
            RestoreFog();
        }

        if (rain != null)
        {
            rain.gameObject.SetActive(false);
        }

        if (spray != null)
        {
            spray.gameObject.SetActive(false);
        }

        if (puddles != null)
        {
            puddles.SetActive(false);
        }

        if (ambience != null)
        {
            ambience.Stop();
        }

        Intensity = 0f;
        CurtainStrength = 0f;
        if (curtain != null)
        {
            curtain.gameObject.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }

        if (curtain != null)
        {
            Destroy(curtain.gameObject);
        }

        if (ActionsManager.Instance == null)
        {
            return;
        }

        ActionsManager.Instance.OnGameWon -= Finish;
        ActionsManager.Instance.OnGameOver -= Finish;
    }
}
