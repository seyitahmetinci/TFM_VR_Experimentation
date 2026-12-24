using UnityEngine;

// The look of one portal: its colour, and how bright it glows while the player stands on the pad
public class PortalGlow : MonoBehaviour
{
    [SerializeField] private Color color = new Color(0f, 0.83f, 1f);
    [Tooltip("Beam, swirl disc and sparks: everything that is tinted.")]
    [SerializeField] private Renderer[] renderers;
    [SerializeField] private ParticleSystem sparks;

    [Header("Brightness")]
    [SerializeField] private float idleIntensity = 0.8f;
    [SerializeField] private float activeIntensity = 1.8f;
    [Tooltip("How fast the brightness changes, in intensity per second.")]
    [SerializeField] private float changeSpeed = 3f;

    [Header("Sparks per second")]
    [SerializeField] private float idleSparkRate = 10f;
    [SerializeField] private float activeSparkRate = 30f;

    private static readonly int ColorId = Shader.PropertyToID("_Color");
    private static readonly int IntensityId = Shader.PropertyToID("_Intensity");

    private MaterialPropertyBlock block;
    private float intensity;
    private float targetIntensity;

    // Called by the pad when the player steps on it or leaves it
    public void SetPlayerOnPad(bool onPad)
    {
        targetIntensity = onPad ? activeIntensity : idleIntensity;
    }

    void Awake()
    {
        intensity = idleIntensity;
        targetIntensity = idleIntensity;
        Apply();
    }

    // Also shows the colour in the editor, without changing the material asset
    void OnValidate()
    {
        intensity = idleIntensity;
        Apply();
    }

    void Update()
    {
        if (Mathf.Approximately(intensity, targetIntensity)) return;

        intensity = Mathf.MoveTowards(intensity, targetIntensity, changeSpeed * Time.deltaTime);
        Apply();
    }

    private void Apply()
    {
        if (block == null) block = new MaterialPropertyBlock();
        block.SetColor(ColorId, color);
        block.SetFloat(IntensityId, intensity);

        foreach (var renderer in renderers)
            if (renderer != null) renderer.SetPropertyBlock(block);

        if (Application.isPlaying && sparks != null)
        {
            var emission = sparks.emission;
            emission.rateOverTime = Mathf.Lerp(idleSparkRate, activeSparkRate, Mathf.InverseLerp(idleIntensity, activeIntensity, intensity));
        }
    }
}
