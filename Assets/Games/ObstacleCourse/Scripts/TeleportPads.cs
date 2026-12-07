using UnityEngine;

/// <summary>
/// Draws each teleport anchor as a building-site landing pad: a steel plate on a post, a warning edge and
/// an arrow showing which way the player will face after teleporting there. The anchors keep their own
/// positions and colliders; only their plain disc is not drawn.
/// </summary>
[ExecuteAlways]
public class TeleportPads : GeneratedScenery
{
    [SerializeField] private Transform[] anchors;
    [Tooltip("Gives the depth the posts reach down to.")]
    [SerializeField] private CityBelow city;

    [Header("Materials")]
    [SerializeField] private Material steelMaterial;
    [SerializeField] private Material plateMaterial;
    [SerializeField] private Material stripeMaterial;
    [SerializeField] private Material arrowMaterial;

    private const int Steel = 0;
    private const int Plate = 1;
    private const int Stripes = 2;
    private const int Arrow = 3;

    private const int Sides = 24;
    private const float Radius = 0.5f;          // the size of the anchor's own disc
    private const float SurfaceHeight = 0.05f;  // top of that disc above the anchor
    private const float Thickness = 0.12f;
    private const float EdgeWidth = 0.1f;
    private const float SteelTile = 0.5f;
    private const float StripeTile = 0.4f;
    private const float JointSpacing = 6f;

    protected override void Build()
    {
        if (city == null || steelMaterial == null || plateMaterial == null || stripeMaterial == null ||
            arrowMaterial == null) return;

        var mesh = new BoxMeshBuilder(4);
        foreach (var anchor in anchors)
        {
            if (anchor == null) continue;
            Vector3 top = transform.InverseTransformPoint(anchor.position) + Vector3.up * SurfaceHeight;
            AddPlate(mesh, top);
            AddArrow(mesh, top, transform.InverseTransformDirection(anchor.forward));
            AddPost(mesh, top + Vector3.down * Thickness);
        }

        AddPart("Pads", mesh.ToMesh(), new[] { steelMaterial, plateMaterial, stripeMaterial, arrowMaterial },
            true, true);
        ShowOriginals(false);
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        ShowOriginals(true);
    }

    // Not saved with the scene, so removing this component brings the plain discs back
    private void ShowOriginals(bool show)
    {
        if (anchors == null) return;

        foreach (var anchor in anchors)
        {
            if (anchor == null) continue;
            foreach (var original in anchor.GetComponentsInChildren<MeshRenderer>(true))
                original.forceRenderingOff = !show;
        }
    }

    private static void AddPlate(BoxMeshBuilder mesh, Vector3 top)
    {
        mesh.AddRing(top, 0f, Radius - EdgeWidth, Sides, Plate, SteelTile);
        mesh.AddRing(top, Radius - EdgeWidth, Radius, Sides, Stripes, StripeTile);
        mesh.AddRoundSide(top + Vector3.down * Thickness, Radius, Thickness, Sides, Stripes, Steel, StripeTile);
    }

    // Two chevrons painted on the plate, pointing the way the player will look
    private static void AddArrow(BoxMeshBuilder mesh, Vector3 top, Vector3 forward)
    {
        const float halfWidth = 0.2f;
        const float length = 0.17f;
        const float paint = 0.008f;

        forward = Vector3.ProjectOnPlane(forward, Vector3.up).normalized;
        Vector3 right = Vector3.Cross(Vector3.up, forward);

        foreach (float tip in new[] { 0.28f, 0.04f })
        {
            for (int side = -1; side <= 1; side += 2)
            {
                // The two strokes cross at the tip, so one is painted a little thicker than the other
                float thickness = side < 0 ? paint : paint * 1.3f;
                Vector3 surface = top + Vector3.up * (thickness / 2f);
                Vector3 from = surface + forward * tip;
                Vector3 to = surface + forward * (tip - length) + right * (side * halfWidth);
                mesh.AddTurnedBlock((from + to) / 2f, Quaternion.LookRotation(to - from),
                    new Vector3(0.085f, thickness, Vector3.Distance(from, to) + 0.04f), Arrow, SteelTile);
            }
        }
    }

    // A small I-shaped post down into the mist, so the pad does not hang in the air
    private void AddPost(BoxMeshBuilder mesh, Vector3 head)
    {
        float bottom = -city.Depth;

        for (int side = -1; side <= 1; side += 2)
            AddUpright(mesh, head, new Vector2(0f, side * 0.07f), new Vector2(0.18f, 0.035f), bottom, head.y);
        AddUpright(mesh, head, Vector2.zero, new Vector2(0.035f, 0.105f), bottom, head.y);

        for (float y = head.y; y > bottom; y -= JointSpacing)
            AddUpright(mesh, head, Vector2.zero, new Vector2(0.26f, 0.26f), y - 0.05f, y);
    }

    private static void AddUpright(BoxMeshBuilder mesh, Vector3 post, Vector2 offset, Vector2 size,
        float bottom, float top)
    {
        var middle = new Vector3(post.x + offset.x, (bottom + top) / 2f, post.z + offset.y);
        mesh.AddTurnedBlock(middle, Quaternion.identity, new Vector3(size.x, top - bottom, size.y), Steel, SteelTile);
    }
}
