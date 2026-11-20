using UnityEngine;

public abstract class NightLight : MonoBehaviour
{
    [Header("Lights")]
    [SerializeField]
    private Light[] lightSources;

    [SerializeField]
    private Renderer[] emissiveRenderers;

    [Header("Gradual Switch On")]
    [Range(0f, 1f)]
    [SerializeField]
    private float switchOnStart = 0.15f;

    [Range(0f, 1f)]
    [SerializeField]
    private float fullyOnAt = 0.7f;

    [Header("Bulb Glow")]
    [SerializeField]
    private Color glowColor = new Color(1f, 0.94f, 0.75f);

    [Min(0f)]
    [SerializeField]
    private float emissionIntensity = 3f;

    private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

    private DayNightController controller;
    private float[] maximumIntensities;
    private MaterialPropertyBlock propertyBlock;

    public float LightLevel { get; private set; }

    protected virtual void OnEnable()
    {
        if (maximumIntensities == null)
        {
            int count = lightSources != null ? lightSources.Length : 0;
            maximumIntensities = new float[count];

            for (int i = 0; i < count; i++)
            {
                maximumIntensities[i] = lightSources[i] != null ? lightSources[i].intensity : 0f;
            }

            propertyBlock = new MaterialPropertyBlock();
        }

        DayNightController.InstanceChanged += BindController;
        BindController(DayNightController.Instance);
    }

    protected virtual void OnDisable()
    {
        DayNightController.InstanceChanged -= BindController;
        BindController(null);
    }

    private void BindController(DayNightController nextController)
    {
        if (controller != null)
        {
            controller.NightAmountChanged -= ApplyNightAmount;
        }

        controller = nextController;

        if (controller != null)
        {
            controller.NightAmountChanged += ApplyNightAmount;
        }

        ApplyNightAmount(controller != null ? controller.NightAmount : 0f);
    }

    private void ApplyNightAmount(float nightAmount)
    {
        LightLevel = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(switchOnStart, fullyOnAt, nightAmount));

        if (lightSources != null && maximumIntensities != null)
        {
            for (int i = 0; i < lightSources.Length; i++)
            {
                Light source = lightSources[i];

                if (source == null)
                {
                    continue;
                }

                source.intensity = maximumIntensities[i] * LightLevel;
                source.enabled = LightLevel > 0.001f;
            }
        }

        if (emissiveRenderers == null || propertyBlock == null)
        {
            return;
        }

        foreach (Renderer bulb in emissiveRenderers)
        {
            if (bulb == null)
            {
                continue;
            }

            bulb.GetPropertyBlock(propertyBlock);
            propertyBlock.SetColor(EmissionColor, glowColor * (emissionIntensity * LightLevel));
            bulb.SetPropertyBlock(propertyBlock);
        }
    }

    protected virtual void OnValidate()
    {
        switchOnStart = Mathf.Clamp(switchOnStart, 0f, 0.99f);
        fullyOnAt = Mathf.Clamp(fullyOnAt, switchOnStart + 0.01f, 1f);
    }
}
