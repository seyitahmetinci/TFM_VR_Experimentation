using UnityEngine;

/// <summary>
/// Makes the glow of a material breathe slowly, and optionally flicker a little (a monitor, a lamp that is not quite right).
/// Only the glow you see changes: the baked light of the room stays as it was baked.
/// The material is copied for this renderer, so the material asset itself is never changed.
/// </summary>
[RequireComponent(typeof(Renderer))]
public class EmissionPulse : MonoBehaviour
{
    private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

    [Tooltip("Which material of the renderer glows (0 is the first one).")]
    [SerializeField] private int materialIndex;

    [Tooltip("The glow when it is at its dimmest, as a part of the glow set on the material (1 = unchanged).")]
    [SerializeField] private float dimmest = 0.6f;

    [Tooltip("The glow when it is at its brightest, as a part of the glow set on the material.")]
    [SerializeField] private float brightest = 1.1f;

    [Tooltip("How many times a second it goes dim and bright again.")]
    [SerializeField] private float cyclesPerSecond = 0.25f;

    [Tooltip("0 = smooth. Higher adds quick random dips in the glow, like a monitor that is not quite steady.")]
    [Range(0f, 1f)]
    [SerializeField] private float flicker;

    private Material glowMaterial;
    private Color baseGlow;
    private float phase;

    private void Awake()
    {
        var materials = GetComponent<Renderer>().materials;
        glowMaterial = materials[materialIndex];
        baseGlow = glowMaterial.GetColor(EmissionColor);

        // Every object starts at another point of the cycle, so they do not all pulse together
        phase = Random.value;
    }

    private void Update()
    {
        float wave = 0.5f + 0.5f * Mathf.Sin((Time.time * cyclesPerSecond + phase) * Mathf.PI * 2f);
        float strength = Mathf.Lerp(dimmest, brightest, wave);

        if (flicker > 0f)
            strength *= 1f - flicker * Mathf.PerlinNoise(Time.time * 9f, phase * 100f);

        glowMaterial.SetColor(EmissionColor, baseGlow * strength);
    }

    private void OnDestroy()
    {
        if (glowMaterial != null) Destroy(glowMaterial);
    }
}
