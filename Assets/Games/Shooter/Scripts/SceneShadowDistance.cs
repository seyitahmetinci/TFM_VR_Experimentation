using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Uses a longer shadow distance while this scene runs, then restores the shared value.
/// </summary>
public class SceneShadowDistance : MonoBehaviour
{
    [SerializeField] private float shadowDistance = 60f;

    private float previousDistance;

    private static UniversalRenderPipelineAsset Pipeline =>
        GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;

    private void OnEnable()
    {
        if (Pipeline == null) return;
        previousDistance = Pipeline.shadowDistance;
        Pipeline.shadowDistance = shadowDistance;
    }

    private void OnDisable()
    {
        if (Pipeline == null) return;
        Pipeline.shadowDistance = previousDistance;
    }
}