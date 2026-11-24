using UnityEngine;

[CreateAssetMenu(fileName = "NightLightSettings", menuName = "Lighting/Night Light Settings")]
public class NightLightSettings : ScriptableObject
{
    [Header("Gradual Switch On")]
    [SerializeField, Range(0f, 1f)]
    private float switchOnStart = 0.15f;

    [SerializeField, Range(0f, 1f)]
    private float fullyOnAt = 0.7f;

    [Header("Bulb Glow")]
    [SerializeField]
    private Color glowColor = new Color(1f, 0.94f, 0.75f);

    [SerializeField, Min(0f)]
    private float emissionIntensity = 3f;

    public float SwitchOnStart => switchOnStart;
    public float FullyOnAt => fullyOnAt;
    public Color GlowColor => glowColor;
    public float EmissionIntensity => emissionIntensity;

    private void OnValidate()
    {
        switchOnStart = Mathf.Clamp(switchOnStart, 0f, 0.99f);
        fullyOnAt = Mathf.Clamp(fullyOnAt, switchOnStart + 0.01f, 1f);
    }
}
