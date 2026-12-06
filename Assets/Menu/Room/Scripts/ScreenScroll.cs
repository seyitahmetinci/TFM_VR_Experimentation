using UnityEngine;

/// <summary>
/// Scrolls the picture of a screen (a console or a wall display), so the station looks switched on.
/// The material is copied for this renderer, so the screens that use the same material can run at their own speed
/// and the material asset itself is never changed.
/// </summary>
[RequireComponent(typeof(Renderer))]
public class ScreenScroll : MonoBehaviour
{
    private static readonly int BaseMap = Shader.PropertyToID("_BaseMap");

    [Tooltip("Which material of the renderer is the screen (0 is the first one).")]
    [SerializeField] private int materialIndex;

    [Tooltip("How far the picture moves in one second, in texture widths and heights.")]
    [SerializeField] private Vector2 speed = new Vector2(0f, 0.12f);

    private Material screenMaterial;
    private Vector2 offset;

    private void Awake()
    {
        var materials = GetComponent<Renderer>().materials;
        screenMaterial = materials[materialIndex];

        // Every screen starts at another place, so they do not all show the same picture
        offset = new Vector2(Random.value, Random.value);
    }

    private void Update()
    {
        offset += speed * Time.deltaTime;
        screenMaterial.SetTextureOffset(BaseMap, offset);
    }

    private void OnDestroy()
    {
        if (screenMaterial != null) Destroy(screenMaterial);
    }
}
