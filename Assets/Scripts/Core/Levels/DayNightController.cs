using System;
using UnityEngine;
using UnityEngine.Rendering;

public class DayNightController : MonoBehaviour
{
    public static DayNightController Instance { get; private set; }

    public static event Action<DayNightController> InstanceChanged;

    public event Action<float> NightAmountChanged;

    public float NightAmount { get; private set; }

    #region Properties

    [Header("Skybox")]
    [SerializeField]
    private Shader skyboxBlendShader;

    [SerializeField]
    private Material nightSkybox;

    [Header("Transition to Level 3")]
    [SerializeField]
    private TransitionRoute transitionRoute;

    [Header("Dawn on the way to Level 5")]
    [SerializeField] private TransitionRoute dawnRoute;

    [SerializeField] private TransitionRoute finalNightRoute;

    [SerializeField]
    private TransitionMovement transitionMovement;

    [Header("Sun and Moon")]
    [SerializeField]
    private Light directionalLight;

    [SerializeField]
    private Color sunsetLightColor = new Color(1f, 0.7f, 0.48f);

    [SerializeField]
    private Color moonlightColor = new Color(0.62f, 0.74f, 1f);

    [Min(0f)]
    [SerializeField]
    private float moonlightIntensity = 0.35f;

    [SerializeField]
    private Vector3 moonlightAngles = new Vector3(35f, -65f, 0f);

    [Header("Night Environment")]
    [SerializeField]
    private Color nightAmbientMultiplier = new Color(0.2f, 0.27f, 0.45f);

    [SerializeField]
    private Color nightFogColor = new Color(0.035f, 0.045f, 0.085f);

    [Range(0f, 1f)]
    [SerializeField]
    private float nightReflectionMultiplier = 0.25f;

    private Material daySkybox;
    private TransitionPathFollower pathFollower;
    private Material runtimeSkybox;
    private SphericalHarmonicsL2 dayAmbientProbe;
    private Color dayFogColor;
    private float dayReflectionIntensity;
    private Color dayLightColor;
    private float dayLightIntensity;
    private float dayColorTemperature;
    private float dayShadowStrength;
    private Quaternion dayLightRotation;
    private bool dayUsesColorTemperature;
    private float routeLength;
    private float currentProgress = -1f;
    private bool initialized;

    #endregion


    #region Unity Methods

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Instance = null;
        InstanceChanged = null;
    }

    private void OnEnable()
    {
        Instance = this;
        InstanceChanged?.Invoke(this);
    }

    private void Start()
    {
        if (transitionMovement != null)
        {
            pathFollower = transitionMovement.GetComponent<TransitionPathFollower>();
        }

        if (directionalLight == null ||
            nightSkybox == null ||
            skyboxBlendShader == null ||
            pathFollower == null ||
            transitionRoute == null ||
            transitionRoute.Waypoints == null ||
            transitionRoute.Waypoints.Count < 2 ||
            RenderSettings.skybox == null ||
            !RenderSettings.skybox.HasProperty("_Tex") ||
            !nightSkybox.HasProperty("_Tex"))
        {
            Debug.LogError("DayNightController: Missing lighting or transition reference.", this);
            enabled = false;
            return;
        }

        var waypoints = transitionRoute.Waypoints;
        for (int i = 1; i < waypoints.Count; i++)
        {
            if (waypoints[i - 1] == null || waypoints[i] == null)
            {
                Debug.LogError("DayNightController: Missing route waypoint.", this);
                enabled = false;
                return;
            }

            routeLength += Vector3.Distance(waypoints[i - 1].position, waypoints[i].position);
        }

        if (routeLength <= Mathf.Epsilon)
        {
            Debug.LogError("DayNightController: Transition route has no length.", this);
            enabled = false;
            return;
        }

        daySkybox = RenderSettings.skybox;
        dayAmbientProbe = RenderSettings.ambientProbe;
        dayFogColor = RenderSettings.fogColor;
        dayReflectionIntensity = RenderSettings.reflectionIntensity;
        dayLightColor = directionalLight.color;
        dayLightIntensity = directionalLight.intensity;
        dayColorTemperature = directionalLight.colorTemperature;
        dayUsesColorTemperature = directionalLight.useColorTemperature;
        dayShadowStrength = directionalLight.shadowStrength;
        dayLightRotation = directionalLight.transform.rotation;
        initialized = true;
    }

    private void LateUpdate()
    {
        if (!initialized)
        {
            return;
        }

        switch (GameSession.CurrentState)
        {
            case GameplayState.Transition7To8:
                if (finalNightRoute != null) ApplyProgress(GetRouteProgress(finalNightRoute));
                break;
            case GameplayState.Level8:
                ApplyProgress(1f);
                break;
            case GameplayState.Transition2To3:
                ApplyProgress(GetRouteProgress());
                break;

            case GameplayState.Level3:
            case GameplayState.Transition3To4:
            case GameplayState.Level4:
                ApplyProgress(1f);
                break;
            case GameplayState.Transition4To5:
                ApplyProgress(1f - GetRouteProgress(dawnRoute));
                break;
            case GameplayState.Level5:
            case GameplayState.Transition5To6:
            case GameplayState.Level6:
            case GameplayState.Transition6To7:
            case GameplayState.Level7:
                ApplyProgress(0f);
                break;
        }
    }

    private void OnDisable()
    {
        SetNightAmount(0f);

        if (Instance == this)
        {
            Instance = null;
            InstanceChanged?.Invoke(null);
        }

        if (!initialized || runtimeSkybox == null)
        {
            return;
        }

        // A newly loaded scene may already have installed its own environment.
        if (RenderSettings.skybox == runtimeSkybox)
        {
            RenderSettings.skybox = daySkybox;
            RenderSettings.ambientProbe = dayAmbientProbe;
            RenderSettings.fogColor = dayFogColor;
            RenderSettings.reflectionIntensity = dayReflectionIntensity;
        }

        if (directionalLight != null)
        {
            directionalLight.color = dayLightColor;
            directionalLight.intensity = dayLightIntensity;
            directionalLight.colorTemperature = dayColorTemperature;
            directionalLight.useColorTemperature = dayUsesColorTemperature;
            directionalLight.shadowStrength = dayShadowStrength;
            directionalLight.transform.rotation = dayLightRotation;
        }

        Destroy(runtimeSkybox);
        runtimeSkybox = null;
        currentProgress = -1f;
    }

    #endregion


    #region Transition

    private float GetRouteProgress(TransitionRoute route = null)
    {
        var waypoints = (route != null ? route : transitionRoute).Waypoints;
        Vector3 position = pathFollower.PathPosition;
        float closestDistance = float.PositiveInfinity;
        float distanceBeforeSegment = 0f;
        float distanceAlongRoute = 0f;

        for (int i = 1; i < waypoints.Count; i++)
        {
            Vector3 start = waypoints[i - 1].position;
            Vector3 segment = waypoints[i].position - start;
            float length = segment.magnitude;

            if (length <= Mathf.Epsilon)
            {
                continue;
            }

            float fraction = Mathf.Clamp01(Vector3.Dot(position - start, segment) / segment.sqrMagnitude);
            float distance = (position - (start + segment * fraction)).sqrMagnitude;

            if (distance < closestDistance)
            {
                closestDistance = distance;
                distanceAlongRoute = distanceBeforeSegment + length * fraction;
            }

            distanceBeforeSegment += length;
        }

        float totalRouteLength = 0f;
        for (int i = 1; i < waypoints.Count; i++)
            totalRouteLength += Vector3.Distance(waypoints[i - 1].position, waypoints[i].position);
        return totalRouteLength > 0f ? Mathf.Clamp01(distanceAlongRoute / totalRouteLength) : 0f;
    }

    private void ApplyProgress(float progress)
    {
        if (!initialized || Mathf.Approximately(currentProgress, progress))
        {
            return;
        }

        // Keep shared skybox assets and the first two levels unchanged.
        if (runtimeSkybox == null)
        {
            runtimeSkybox = new Material(daySkybox)
            {
                name = "Day to Night (Runtime)",
                hideFlags = HideFlags.DontSave,
                shader = skyboxBlendShader
            };

            runtimeSkybox.shaderKeywords = daySkybox.shaderKeywords;
            runtimeSkybox.SetTexture("_Tex_Blend", nightSkybox.GetTexture("_Tex"));
            runtimeSkybox.SetVector("_Tex_Blend_HDR", nightSkybox.GetVector("_Tex_HDR"));
            RenderSettings.skybox = runtimeSkybox;
        }

        currentProgress = progress;
        float blend = Mathf.SmoothStep(0f, 1f, progress);
        float dusk = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(progress / 0.4f));
        float night = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((progress - 0.4f) / 0.6f));

        runtimeSkybox.SetFloat("_CubemapTransition", blend);
        runtimeSkybox.SetFloat("_Exposure", Mathf.Lerp(daySkybox.GetFloat("_Exposure"), nightSkybox.GetFloat("_Exposure"), blend));
        runtimeSkybox.SetColor("_TintColor", Color.Lerp(daySkybox.GetColor("_TintColor"), nightSkybox.GetColor("_TintColor"), blend));

        directionalLight.color = Color.Lerp(Color.Lerp(dayLightColor, sunsetLightColor, dusk), moonlightColor, night);
        directionalLight.intensity = Mathf.Lerp(Mathf.Lerp(dayLightIntensity, dayLightIntensity * 0.55f, dusk), moonlightIntensity, night);
        directionalLight.colorTemperature = Mathf.Lerp(Mathf.Lerp(dayColorTemperature, 3800f, dusk), 8500f, night);
        directionalLight.shadowStrength = Mathf.Lerp(dayShadowStrength, 0.65f, blend);
        directionalLight.transform.rotation = Quaternion.Slerp(dayLightRotation, Quaternion.Euler(moonlightAngles), blend);

        // Blend the existing ambient probe directly, avoiding asynchronous GI updates and visible jumps.
        var ambientProbe = dayAmbientProbe;
        Color multiplier = Color.Lerp(Color.white, nightAmbientMultiplier, blend);

        for (int channel = 0; channel < 3; channel++)
        {
            for (int coefficient = 0; coefficient < 9; coefficient++)
            {
                ambientProbe[channel, coefficient] = dayAmbientProbe[channel, coefficient] * multiplier[channel];
            }
        }

        RenderSettings.ambientProbe = ambientProbe;
        RenderSettings.fogColor = Color.Lerp(dayFogColor, nightFogColor, blend);
        RenderSettings.reflectionIntensity = dayReflectionIntensity * Mathf.Lerp(1f, nightReflectionMultiplier, blend);
        SetNightAmount(blend);
    }

    private void SetNightAmount(float amount)
    {
        amount = Mathf.Clamp01(amount);

        if (Mathf.Approximately(NightAmount, amount))
        {
            return;
        }

        NightAmount = amount;
        NightAmountChanged?.Invoke(amount);
    }

    #endregion
}
