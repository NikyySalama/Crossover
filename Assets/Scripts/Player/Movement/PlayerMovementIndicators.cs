using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Four reusable ground markers pointing along the actual grid movement paths.</summary>
[DefaultExecutionOrder(1000)]
[RequireComponent(typeof(GridMovement), typeof(PlayerMovementContext), typeof(PlayerInputManager))]
public sealed class PlayerMovementIndicators : MonoBehaviour
{
    [Header("Ground Rendering")]
    [SerializeField] private Material arrowMaterial;
    [Tooltip("Small clearance between the solid marker's base and the asphalt.")]
    [SerializeField, Min(0.001f)] private float surfaceOffset = 0.005f;

    [Header("Layout (world units)")]
    // Deliberately a new serialized name: legacy arrowSize overrides were in pixels.
    // FormerlySerializedAs would incorrectly migrate values such as 24 into world units.
    [SerializeField, Min(0.05f)] private float arrowSizeInWorldUnits = 0.504f;
    [Tooltip("Physical thickness of the solid arrow, independent of its width or ground clearance.")]
    [SerializeField, Min(0.01f)] private float arrowThicknessInWorldUnits = 0.126f;
    [Tooltip("Distance from the cell center along its movement path.")]
    [SerializeField, Min(0f)] private float horizontalSeparation = 0.68f;
    [SerializeField, Min(0f)] private float upperSeparation = 0.76f;
    [SerializeField, Min(0f)] private float lowerSeparation = 0.68f;

    [Header("Appearance")]
    [SerializeField] private Color arrowColor = new Color(0f, 0.76f, 1f, 1f);
    [Tooltip("Outline tint. Alpha 0 uses the arrow fill color; alpha 1 applies this color fully.")]
    [SerializeField] private Color outlineColor = new Color(0.012f, 0.035f, 0.10f, 0f);
    [Tooltip("Border thickness as a fraction of the arrow's world size.")]
    [SerializeField, Range(0.005f, 0.05f)] private float outlineWidth = 0.022f;
    [Tooltip("Small corner rounding as a fraction of the arrow's world size.")]
    [SerializeField, Range(0f, 0.1f)] private float cornerRounding = 0.055f;
    [Tooltip("Strength of real shadows received from the scene's lights.")]
    [SerializeField, Range(0f, 1f)] private float shadowIntensity = 0.95f;
    [SerializeField, Range(0f, 1f)] private float opacity = 1f;

    [Header("Animation")]
    [Tooltip("Complete cycles per second.")]
    [SerializeField, Min(0f)] private float animationSpeed = 1f;
    [Tooltip("Outward travel as a fraction of arrow size.")]
    [SerializeField, Range(0f, 0.3f)] private float displacementAmplitude = 0.1f;
    [SerializeField, Range(0f, 0.2f)] private float pulseIntensity = 0.06f;
    [SerializeField, Range(0f, 1f)] private float minimumIdleOpacity = 0.95f;
    [SerializeField, Min(0f)] private float appearanceDuration = 0.15f;
    [SerializeField, Min(0f)] private float disappearanceDuration = 0.1f;

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int OutlineColorId = Shader.PropertyToID("_OutlineColor");
    private static readonly int OpacityId = Shader.PropertyToID("_Opacity");
    private static readonly int ShadowIntensityId = Shader.PropertyToID("_ShadowIntensity");
    private static readonly GridDirection[] Directions =
        { GridDirection.Up, GridDirection.Down, GridDirection.Left, GridDirection.Right };

    private GridMovement grid;
    private PlayerMovementContext movement;
    private PlayerInputManager input;
    private GameObject markerRoot;
    private Mesh arrowMesh;
    private float builtOutlineWidth;
    private float builtCornerRounding;
    private MaterialPropertyBlock properties;
    private readonly Indicator[] indicators = new Indicator[4];
    private float phase;

    private sealed class Indicator
    {
        public Transform Transform;
        public MeshRenderer Renderer;
        public Vector3 Anchor;
        public Vector3 Direction;
        public float Visibility;
    }

    private void Awake()
    {
        grid = GetComponent<GridMovement>();
        movement = GetComponent<PlayerMovementContext>();
        input = GetComponent<PlayerInputManager>();
        if (arrowMaterial == null)
        {
            Debug.LogError("PlayerMovementIndicators: Ground arrow material is not assigned.", this);
            enabled = false;
            return;
        }

        properties = new MaterialPropertyBlock();
        arrowMesh = new Mesh { name = "Solid Rounded Chevron" };
        GroundArrowMesh.Build(arrowMesh, outlineWidth, cornerRounding);
        builtOutlineWidth = outlineWidth;
        builtCornerRounding = cornerRounding;

        // Independent from model rotation/scale and invulnerability blinking.
        // No colliders, canvases, lights or raycasters are created.
        markerRoot = new GameObject("Ground Movement Indicators");
        UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(markerRoot, gameObject.scene);
        for (int i = 0; i < indicators.Length; i++)
        {
            var child = new GameObject(Directions[i].ToString(), typeof(MeshFilter), typeof(MeshRenderer));
            child.transform.SetParent(markerRoot.transform, false);
            child.GetComponent<MeshFilter>().sharedMesh = arrowMesh;
            var renderer = child.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = arrowMaterial;
            renderer.shadowCastingMode = ShadowCastingMode.On;
            renderer.receiveShadows = true;
            renderer.lightProbeUsage = LightProbeUsage.BlendProbes;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            renderer.enabled = false;
            indicators[i] = new Indicator { Transform = child.transform, Renderer = renderer };
        }
    }

    private void LateUpdate()
    {
        if (markerRoot == null) return;
        if (!Mathf.Approximately(builtOutlineWidth, outlineWidth) ||
            !Mathf.Approximately(builtCornerRounding, cornerRounding))
        {
            GroundArrowMesh.Build(arrowMesh, outlineWidth, cornerRounding);
            builtOutlineWidth = outlineWidth;
            builtCornerRounding = cornerRounding;
        }
        bool idle = CanShowIndicators() && !grid.IsBusy;
        phase = Mathf.Repeat(phase + Time.unscaledDeltaTime * animationSpeed, 1f);
        float wave = 0.5f - 0.5f * Mathf.Cos(phase * Mathf.PI * 2f);
        for (int i = 0; i < indicators.Length; i++)
        {
            Indicator indicator = indicators[i];
            bool visible = idle && grid.TryGetMoveTarget(Directions[i], out _);
            if (visible) UpdateAnchor(indicator, i);

            // Move updates indices at takeoff. Hold the last pose through the fade,
            // so old markers cannot jump to the next cell while disappearing.
            float duration = visible ? appearanceDuration : disappearanceDuration;
            indicator.Visibility = Mathf.MoveTowards(indicator.Visibility, visible ? 1f : 0f,
                duration > 0f ? Time.unscaledDeltaTime / duration : 1f);
            float fade = Mathf.SmoothStep(0f, 1f, indicator.Visibility);
            bool render = fade > 0f && opacity > 0f && arrowColor.a > 0f;
            indicator.Renderer.enabled = render;
            if (!render) continue;

            indicator.Transform.position = indicator.Anchor +
                indicator.Direction * (arrowSizeInWorldUnits * displacementAmplitude * wave);
            float scale = Mathf.Lerp(0.8f, 1f, fade) * (1f + pulseIntensity * wave);
            indicator.Transform.localScale = new Vector3(arrowSizeInWorldUnits,
                arrowThicknessInWorldUnits, arrowSizeInWorldUnits) * scale;
            Color tint = arrowColor * Mathf.Lerp(0.96f, 1.04f, wave);
            tint.a = arrowColor.a;
            properties.SetColor(BaseColorId, tint);
            properties.SetColor(OutlineColorId, outlineColor);
            properties.SetFloat(OpacityId, fade * opacity * Mathf.Lerp(minimumIdleOpacity, 1f, wave));
            properties.SetFloat(ShadowIntensityId, shadowIntensity);
            indicator.Renderer.SetPropertyBlock(properties);
        }
    }

    private void UpdateAnchor(Indicator indicator, int index)
    {
        if (!grid.TryGetMoveTarget(Directions[index], out Vector3 destination)) return;
        Vector3 origin = grid.CurrentCellPosition;
        Vector3 path = destination - origin;
        path.y = 0f;
        float length = path.magnitude;
        if (length < 0.0001f) return;
        indicator.Direction = path / length;
        float separation = index == 0 ? upperSeparation : index == 1 ? lowerSeparation : horizontalSeparation;
        // Reserve outward animation space so the marker never passes its destination.
        float travel = arrowSizeInWorldUnits * displacementAmplitude;
        float distance = Mathf.Min(separation, Mathf.Max(0f, length - travel));
        indicator.Anchor = origin + indicator.Direction * distance + Vector3.up * surfaceOffset;
        indicator.Transform.rotation = Quaternion.LookRotation(indicator.Direction, Vector3.up);
    }

    private bool CanShowIndicators()
    {
        GameManager game = GameManager.Instance;
        return input.isActiveAndEnabled && grid.isActiveAndEnabled &&
               movement.isActiveAndEnabled && movement.IsUsingGridMovement &&
               (game == null || (!game.IsGamePaused && !game.IsGameOver && !game.IsGameWon));
    }

    private void OnEnable() { if (markerRoot != null) markerRoot.SetActive(true); }
    private void OnDisable()
    {
        foreach (Indicator indicator in indicators)
        {
            if (indicator == null) continue;
            indicator.Visibility = 0f;
            if (indicator.Renderer != null) indicator.Renderer.enabled = false;
        }
        if (markerRoot != null) markerRoot.SetActive(false);
    }

    private void OnDestroy()
    {
        if (markerRoot != null) Destroy(markerRoot);
        if (arrowMesh != null) Destroy(arrowMesh);
    }
}
