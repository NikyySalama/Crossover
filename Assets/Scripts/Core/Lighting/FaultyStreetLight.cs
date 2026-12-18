using UnityEngine;

// A failed ignition: a few weak, uneven flashes followed by a long dark rest.
public sealed class FaultyStreetLight : MonoBehaviour
{
    [SerializeField] private Light[] lightSources;
    [SerializeField] private Renderer[] emissiveRenderers;
    [SerializeField] private NightLightSettings settings;
    private float[] maximumIntensities;
    private MaterialPropertyBlock properties;
    private System.Random random;
    private float remaining;
    private int flashesRemaining;
    private bool pulseOn;
    private int pulseIndex;
    private readonly Pulse[] pulses = new Pulse[6];
    private struct Pulse
    {
        public float Duration, Gap, Peak, DipAt, Phase;
    }
    private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
    public float PowerLevel { get; private set; }
    public bool IsAttempting => pulseOn || flashesRemaining > 0;

    private void Awake()
    {
        random = new System.Random(System.Environment.TickCount ^ GetInstanceID());
        maximumIntensities = new float[lightSources.Length];
        for (int i = 0; i < lightSources.Length; i++)
            if (lightSources[i] != null) maximumIntensities[i] = lightSources[i].intensity;
        properties = new MaterialPropertyBlock();
        ApplyPower(0f);
    }

    private void Update()
    {
        var game = GameManager.Instance;
        if (GameSession.CurrentState != GameplayState.Level8 ||
            (game != null && (game.IsGameOver || game.IsGameWon)))
        {
            CancelAttempt();
            return;
        }
        if (Time.timeScale == 0f || !IsAttempting) return;
        remaining -= Time.deltaTime;
        if (remaining > 0f)
        {
            if (pulseOn) ApplyPulsePower();
            return;
        }
        if (pulseOn)
        {
            pulseOn = false;
            ApplyPower(0f);
            remaining = flashesRemaining > 0 ? pulses[pulseIndex].Gap : 0f;
            return;
        }
        flashesRemaining--;
        pulseIndex++;
        pulseOn = true;
        remaining = pulses[pulseIndex].Duration;
        ApplyPulsePower();
    }

    public void BeginAttempt()
    {
        if (!isActiveAndEnabled || IsAttempting) return;
        flashesRemaining = random.Next(3,7);
        bool strong = random.Next(2) == 0;
        for (int i = 0; i < flashesRemaining; i++)
        {
            // Spread one extra second over the original flash lengths.
            pulses[i] = new Pulse
            {
                Duration = Range(.035f,.12f) + 1f / flashesRemaining,
                Gap = Range(.06f,.18f),
                Peak = strong ? Range(.55f,.85f) : Range(.1f,.28f),
                DipAt = Range(.3f,.7f),
                Phase = Range(0f,Mathf.PI * 2f)
            };
            strong = !strong;
        }
        pulseIndex = -1;
        remaining = 0f;
    }

    private void ApplyPulsePower()
    {
        Pulse pulse = pulses[pulseIndex];
        float progress = Mathf.Clamp01(1f - remaining / pulse.Duration);
        float envelope = Mathf.Min(Mathf.Clamp01(progress / .1f),Mathf.Clamp01((1f - progress) / .18f));
        float flutter = 1f - .12f * (.5f + .5f * Mathf.Sin(progress * 21f + pulse.Phase));
        float voltageDip = 1f - .55f * Mathf.Clamp01(1f - Mathf.Abs(progress - pulse.DipAt) / .06f);
        ApplyPower(pulse.Peak * envelope * flutter * voltageDip);
    }

    public void CancelAttempt()
    {
        flashesRemaining = 0;
        pulseOn = false;
        if (PowerLevel > 0f) ApplyPower(0f);
    }

    private float Range(float min, float max) => Mathf.Lerp(min,max,(float)random.NextDouble());

    private void ApplyPower(float power)
    {
        PowerLevel = power;
        if (maximumIntensities == null) return;
        for (int i = 0; i < lightSources.Length; i++)
        {
            if (lightSources[i] == null) continue;
            lightSources[i].intensity = maximumIntensities[i] * power;
            lightSources[i].enabled = power > .001f;
        }
        if (settings == null || emissiveRenderers == null) return;
        foreach (var lens in emissiveRenderers)
        {
            if (lens == null) continue;
            lens.GetPropertyBlock(properties);
            properties.SetColor(EmissionColor,settings.GlowColor * (settings.EmissionIntensity * power));
            lens.SetPropertyBlock(properties);
        }
    }

    private void OnDisable() => CancelAttempt();
}
