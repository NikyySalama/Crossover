using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// One shared half-resolution mirror for all puddles on the same road plane.
[DefaultExecutionOrder(10000)]
public class PuddlePlanarReflection : MonoBehaviour
{
    private Renderer[] surfaces;
    private Camera mirror;
    private RenderTexture reflection;
    private MaterialPropertyBlock properties;
    private float planeY;
    private float nextCapture;
    public bool IsReady { get; private set; }

    public void Initialize(Renderer[] renderers)
    {
        surfaces = renderers;
        planeY = surfaces[0].transform.position.y;
        properties = new MaterialPropertyBlock();
        foreach (Renderer surface in surfaces)
        {
            surface.gameObject.layer = 4; // Built-in Water layer.
        }

        var cameraObject = new GameObject("PuddleMirrorCamera");
        cameraObject.transform.SetParent(transform, false);
        mirror = cameraObject.AddComponent<Camera>();
        mirror.enabled = false;
        var data = cameraObject.AddComponent<UniversalAdditionalCameraData>();
        data.renderShadows = false;
        data.requiresColorOption = CameraOverrideOption.Off;
        data.requiresDepthOption = CameraOverrideOption.Off;
    }

    private void LateUpdate()
    {
        Camera view = Camera.main;
        if (mirror == null || view == null || surfaces.Length == 0 || !surfaces[0].gameObject.activeInHierarchy)
        {
            return;
        }

        if (Time.unscaledTime < nextCapture && IsReady)
        {
            return;
        }

        nextCapture = Time.unscaledTime + 1f / 15f;
        int width = Mathf.Min(768, Mathf.Max(128, view.pixelWidth / 2));
        int height = Mathf.Max(64, Mathf.RoundToInt(width / view.aspect));
        if (reflection == null || reflection.width != width || reflection.height != height)
        {
            ReleaseTexture();
            reflection = new RenderTexture(width, height, 24, RenderTextureFormat.ARGBHalf)
            {
                name = "Puddle planar reflection",
                filterMode = FilterMode.Bilinear
            };
            reflection.Create();
        }

        mirror.CopyFrom(view);
        mirror.enabled = false;
        mirror.targetTexture = reflection;
        mirror.cullingMask = view.cullingMask & ~(1 << 1) & ~(1 << 4) & ~(1 << 5);
        var reflect = Matrix4x4.identity;
        reflect.m11 = -1f;
        reflect.m13 = 2f * planeY;
        mirror.transform.position = reflect.MultiplyPoint(view.transform.position);
        mirror.transform.rotation = Quaternion.LookRotation(reflect.MultiplyVector(view.transform.forward), reflect.MultiplyVector(view.transform.up));
        mirror.worldToCameraMatrix = view.worldToCameraMatrix * reflect;
        Vector3 point = mirror.worldToCameraMatrix.MultiplyPoint(new Vector3(0, planeY + 0.01f, 0));
        Vector3 normal = mirror.worldToCameraMatrix.MultiplyVector(Vector3.up).normalized;
        mirror.projectionMatrix = view.CalculateObliqueMatrix(new Vector4(normal.x, normal.y, normal.z, -Vector3.Dot(point, normal)));
        bool previousCulling = GL.invertCulling;
        try
        {
            GL.invertCulling = true;
            RenderPipeline.SubmitRenderRequest(mirror, new UniversalRenderPipeline.SingleCameraRequest { destination = reflection });
        }
        finally
        {
            GL.invertCulling = previousCulling;
        }

        foreach (Renderer surface in surfaces)
        {
            properties.Clear();
            properties.SetTexture("_PlanarReflection", reflection);
            properties.SetFloat("_ReflectionReady", 1f);
            surface.SetPropertyBlock(properties);
        }

        IsReady = true;
    }

    private void ReleaseTexture()
    {
        if (reflection == null)
        {
            return;
        }

        reflection.Release();
        Destroy(reflection);
        reflection = null;
    }

    private void OnDisable()
    {
        ReleaseTexture();
        IsReady = false;
    }

    private void OnDestroy()
    {
        ReleaseTexture();
    }
}
