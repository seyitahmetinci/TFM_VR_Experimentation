using UnityEngine;

/// <summary>
/// A work platform beside the course: a concrete slab with a guard rail, on two columns down to the site.
/// The props standing on it are ordinary child objects. Scenery only (see GeneratedScenery): it has no
/// colliders, so it must stand farther from the course than a participant can jump.
/// </summary>
[ExecuteAlways]
public class WorkLanding : GeneratedScenery
{
    private const int Concrete = 0;
    private const int Paint = 1;
    private const int Steel = 2;
    private const int Timber = 3;

    // The course materials expect two texture units per metre, like the course model
    private const float Tile = 0.5f;

    [Tooltip("Gives the depth of the ground.")]
    [SerializeField] private CityBelow city;

    [Tooltip("Width and depth of the slab. Its top is at the height of this object.")]
    [SerializeField] private Vector2 size = new Vector2(5f, 3.5f);

    [Tooltip("Middle of each wooden pallet lying on the slab.")]
    [SerializeField] private Vector2[] pallets;

    [SerializeField] private Material concreteMaterial;
    [SerializeField] private Material paintMaterial;
    [SerializeField] private Material steelMaterial;
    [SerializeField] private Material timberMaterial;

    protected override void Build()
    {
        if (city == null || concreteMaterial == null) return;

        var mesh = new BoxMeshBuilder(4);
        Vector2 half = size / 2f;

        mesh.AddBlock(new Vector3(-half.x, -0.25f, -half.y), new Vector3(half.x, 0f, half.y), Concrete, Tile);
        AddRail(mesh, half);
        AddColumns(mesh, half);

        if (pallets != null)
            foreach (var pallet in pallets) AddPallet(mesh, pallet);

        AddPart("Platform", mesh.ToMesh(),
            new[] { concreteMaterial, paintMaterial, steelMaterial, timberMaterial }, true, true);
    }

    private static void AddRail(BoxMeshBuilder mesh, Vector2 half)
    {
        const float inset = 0.08f;
        const float height = 1.05f;

        var corners = new[]
        {
            new Vector3(-half.x + inset, 0f, -half.y + inset), new Vector3(half.x - inset, 0f, -half.y + inset),
            new Vector3(half.x - inset, 0f, half.y - inset), new Vector3(-half.x + inset, 0f, half.y - inset)
        };

        for (int side = 0; side < 4; side++)
        {
            Vector3 from = corners[side];
            Vector3 to = corners[(side + 1) % 4];

            int spans = Mathf.Max(1, Mathf.RoundToInt(Vector3.Distance(from, to) / 1.2f));
            for (int i = 0; i < spans; i++)
            {
                Vector3 post = Vector3.Lerp(from, to, (float)i / spans);
                mesh.AddBeam(post, post + Vector3.up * (height + 0.04f), 0.08f, Paint, Tile); // thicker than the rails, to cover the joints
            }

            mesh.AddBeam(from + Vector3.up * height, to + Vector3.up * height, 0.07f, Paint, Tile);
            mesh.AddBeam(from + Vector3.up * 0.55f, to + Vector3.up * 0.55f, 0.05f, Paint, Tile);
            // A board along the floor, so tools cannot roll off
            mesh.AddBeam(from + Vector3.up * 0.07f, to + Vector3.up * 0.07f, 0.075f, Timber, Tile);
        }
    }

    private void AddColumns(BoxMeshBuilder mesh, Vector2 half)
    {
        float ground = -city.Depth - transform.position.y;

        foreach (float x in new[] { -half.x * 0.6f, half.x * 0.6f })
        {
            mesh.AddBox(new Vector3(x - 0.2f, ground, -0.2f), new Vector3(x + 0.2f, -0.25f, -0.12f), Steel, Steel, Tile);
            mesh.AddBox(new Vector3(x - 0.2f, ground, 0.12f), new Vector3(x + 0.2f, -0.25f, 0.2f), Steel, Steel, Tile);
            mesh.AddBox(new Vector3(x - 0.04f, ground, -0.12f), new Vector3(x + 0.04f, -0.25f, 0.12f), Steel, Steel, Tile);
        }
    }

    // 1.2 x 0.8 m, top 0.144 m above the slab
    private static void AddPallet(BoxMeshBuilder mesh, Vector2 middle)
    {
        var centre = new Vector3(middle.x, 0f, middle.y);

        for (int i = -1; i <= 1; i++)
            mesh.AddBlock(centre + new Vector3(i * 0.55f - 0.05f, 0f, -0.4f),
                centre + new Vector3(i * 0.55f + 0.05f, 0.122f, 0.4f), Timber, Tile);

        for (int i = 0; i < 5; i++)
        {
            float z = -0.4f + i * 0.17f;
            mesh.AddBlock(centre + new Vector3(-0.6f, 0.122f, z), centre + new Vector3(0.6f, 0.144f, z + 0.12f),
                Timber, Tile);
        }
    }
}
