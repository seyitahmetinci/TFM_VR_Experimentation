using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The city seen far below the course. Only what rises out of the mist can be seen, so there are no
/// streets: just buildings, with the detail on their upper parts. It is built from code, so no big model
/// files are stored. The same seed always gives the same city, so every participant sees the same one.
/// </summary>
[ExecuteAlways]
public class CityBelow : GeneratedScenery
{
    [System.Serializable]
    private struct Facade
    {
        public Material material;
        [Tooltip("Height and width in metres covered by one repeat of the texture.")]
        public float tileMeters;
    }

    [SerializeField] private Facade[] facades;
    [Tooltip("The flat roofs.")]
    [SerializeField] private Material roofMaterial;
    [Tooltip("Roof edges, lift rooms and water tanks.")]
    [SerializeField] private Material stoneMaterial;
    [Tooltip("Air units, tank legs and antennas.")]
    [SerializeField] private Material metalMaterial;

    [Header("Layout")]
    [SerializeField] private int seed = 7;
    [Tooltip("How far below the start of the course the city stands, in metres.")]
    [SerializeField] private float depth = 80f;
    [SerializeField] private float radius = 600f;
    [SerializeField] private float blockSize = 40f;
    [SerializeField] private float streetWidth = 12f;
    [Tooltip("Roofs further from the course than this are left plain: their detail cannot be seen.")]
    [SerializeField] private float detailDistance = 380f;

    [Header("Space kept free for the course and the crane")]
    [SerializeField] private Vector2 siteCentre = new Vector2(-27f, 3f);
    [SerializeField] private Vector2 siteSize = new Vector2(70f, 40f);

    private const float FloorHeight = 3.2f;
    private const float EdgeHeight = 1f;
    private const float EdgeWidth = 0.5f;

    // The crane and the columns stand on the same level as the city
    public float Depth => depth;

    // Sub-meshes after the ones for the facades
    private int Roof => facades.Length;
    private int Stone => facades.Length + 1;
    private int Metal => facades.Length + 2;

    protected override void Build()
    {
        if (facades == null || facades.Length == 0 || roofMaterial == null || stoneMaterial == null ||
            metalMaterial == null) return;

        var random = new System.Random(seed);
        var mesh = new BoxMeshBuilder(facades.Length + 3);

        var site = new Rect(siteCentre - siteSize / 2f, siteSize);
        float lotArea = blockSize - streetWidth;
        int blocks = Mathf.CeilToInt(radius / blockSize);

        for (int ix = -blocks; ix <= blocks; ix++)
        for (int iz = -blocks; iz <= blocks; iz++)
        {
            var centre = new Vector2(ix * blockSize, iz * blockSize);
            if (centre.magnitude > radius) continue;
            if (site.Overlaps(new Rect(centre - Vector2.one * lotArea / 2f, Vector2.one * lotArea))) continue;

            // A block holds one large building or four small ones
            int perSide = random.NextDouble() < 0.5 ? 1 : 2;
            float lot = lotArea / perSide;

            for (int a = 0; a < perSide; a++)
            for (int b = 0; b < perSide; b++)
            {
                var position = centre + new Vector2((a - (perSide - 1) / 2f) * lot, (b - (perSide - 1) / 2f) * lot);
                var footprint = new Vector2(lot * Range(random, 0.7f, 0.92f), lot * Range(random, 0.7f, 0.92f));
                AddBuilding(mesh, random, position, footprint);
            }
        }

        var materials = new List<Material>();
        foreach (var f in facades) materials.Add(f.material);
        materials.Add(roofMaterial);
        materials.Add(stoneMaterial);
        materials.Add(metalMaterial);
        AddPart("Buildings", mesh.ToMesh(), materials.ToArray());
    }

    // Tall buildings often step in towards the top, which breaks up the box shape
    private void AddBuilding(BoxMeshBuilder mesh, System.Random random, Vector2 position, Vector2 footprint)
    {
        float distance = Vector2.Distance(position, siteCentre);
        int floors = Floors(random, distance);
        int facade = random.Next(facades.Length);
        float shift = (float)random.NextDouble();
        bool detailed = distance < detailDistance;

        bool steps = floors >= 14 && random.NextDouble() < 0.7;
        float[] shares = steps ? new[] { 0.62f, 0.25f, 0.13f } : new[] { 1f };

        float bottom = -depth;
        foreach (float share in shares)
        {
            float top = bottom + floors * FloorHeight * share;
            var min = new Vector3(position.x - footprint.x / 2f, bottom, position.y - footprint.y / 2f);
            var max = new Vector3(position.x + footprint.x / 2f, top, position.y + footprint.y / 2f);
            mesh.AddBox(min, max, facade, Roof, facades[facade].tileMeters, shift);
            if (detailed) AddRoofEdge(mesh, min, max);

            bottom = top;
            footprint *= 0.72f;
        }

        if (!detailed) return;

        footprint /= 0.72f; // the size of the highest part
        AddRoofItems(mesh, random, new Vector3(position.x, bottom, position.y), footprint, floors);
    }

    // A low wall around the roof, so every roof has an edge and a shadow line
    private void AddRoofEdge(BoxMeshBuilder mesh, Vector3 min, Vector3 max)
    {
        float y = max.y;
        float top = y + EdgeHeight;
        AddStone(mesh, new Vector3(min.x, y, min.z), new Vector3(max.x, top, min.z + EdgeWidth));
        AddStone(mesh, new Vector3(min.x, y, max.z - EdgeWidth), new Vector3(max.x, top, max.z));
        AddStone(mesh, new Vector3(min.x, y, min.z + EdgeWidth), new Vector3(min.x + EdgeWidth, top, max.z - EdgeWidth));
        AddStone(mesh, new Vector3(max.x - EdgeWidth, y, min.z + EdgeWidth), new Vector3(max.x, top, max.z - EdgeWidth));
    }

    private void AddRoofItems(BoxMeshBuilder mesh, System.Random random, Vector3 roof, Vector2 size, int floors)
    {
        // The lift room, off to one side
        var lift = new Vector3(size.x * 0.3f, Range(random, 2.5f, 4f), size.y * 0.3f);
        var corner = roof + new Vector3(-size.x * 0.3f, 0f, -size.y * 0.1f);
        AddStone(mesh, corner, corner + lift);

        int units = random.Next(2, 6);
        for (int i = 0; i < units; i++)
        {
            var unit = new Vector3(Range(random, 1.2f, 2.8f), Range(random, 0.8f, 1.6f), Range(random, 1.2f, 2.8f));
            var at = roof + new Vector3(Range(random, 0.05f, 0.4f) * size.x - unit.x / 2f, 0f,
                Range(random, -0.4f, 0.4f) * size.y - unit.z / 2f);
            mesh.AddBox(at, at + unit, Metal, Metal, 4f);
        }

        if (floors >= 16 && random.NextDouble() < 0.6) AddAntenna(mesh, random, roof);
        else if (floors < 14 && random.NextDouble() < 0.4) AddWaterTank(mesh, roof + new Vector3(0f, 0f, size.y * 0.25f));
    }

    private void AddAntenna(BoxMeshBuilder mesh, System.Random random, Vector3 foot)
    {
        float height = Range(random, 8f, 18f);
        mesh.AddBeam(foot, foot + Vector3.up * height, 0.45f, Metal, 4f);
        for (float at = 0.55f; at < 1f; at += 0.2f)
        {
            Vector3 level = foot + Vector3.up * (height * at);
            mesh.AddBeam(level + Vector3.left * 1.2f, level + Vector3.right * 1.2f, 0.2f, Metal, 4f);
        }
    }

    private void AddWaterTank(BoxMeshBuilder mesh, Vector3 foot)
    {
        const float radiusOfTank = 1.7f;
        const float legs = 1.8f;
        for (int x = -1; x <= 1; x += 2)
        for (int z = -1; z <= 1; z += 2)
        {
            var leg = foot + new Vector3(x, 0f, z);
            mesh.AddBeam(leg, leg + Vector3.up * legs, 0.25f, Metal, 4f);
        }

        mesh.AddDrum(foot + Vector3.up * legs, radiusOfTank, 2.6f, 0.9f, Stone, 4f);
    }

    private void AddStone(BoxMeshBuilder mesh, Vector3 min, Vector3 max) => mesh.AddBox(min, max, Stone, Stone, 4f);

    // Mostly medium blocks, some towers; the tallest stand far from the course and all stay below it
    private static int Floors(System.Random random, float distanceFromCourse)
    {
        double chance = random.NextDouble();
        if (distanceFromCourse > 220f && chance < 0.08) return random.Next(26, 44);
        if (chance < 0.2) return random.Next(14, 23);
        return random.Next(5, 14);
    }
}
