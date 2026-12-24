using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Lays mist over the city, so that looking down means looking through a lot of air.
/// The mist needs to know how far away everything is. It asks only this scene's cameras for that,
/// while the game runs, so the shared graphics settings stay as they are.
/// </summary>
[ExecuteAlways]
public class GroundMist : GeneratedScenery
{
    [SerializeField] private Material material;

    private MeshRenderer sheet;

    protected override void Build()
    {
        if (material == null) return;

        // Three corners that the shader stretches over the whole view; huge bounds so it is never skipped
        var mesh = new Mesh { hideFlags = HideFlags.DontSave, vertices = new Vector3[3], triangles = new[] { 0, 1, 2 } };
        mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 100000f);

        sheet = AddPart("Mist", mesh, new[] { material });
        RenderPipelineManager.beginCameraRendering += PrepareCamera;
    }

    protected override void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= PrepareCamera;
        base.OnDisable();
    }

    private void PrepareCamera(ScriptableRenderContext context, Camera view)
    {
        if (sheet == null) return;

        bool draw = false;
        if (view.cameraType == CameraType.Game && view.TryGetComponent(out UniversalAdditionalCameraData data))
        {
            if (Application.isPlaying) data.requiresDepthTexture = true;
            draw = data.renderType == CameraRenderType.Base && data.requiresDepthTexture;
        }

        sheet.forceRenderingOff = !draw;
    }
}
