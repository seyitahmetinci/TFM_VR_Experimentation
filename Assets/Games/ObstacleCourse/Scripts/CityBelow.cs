using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The city seen far below the course. It is built from code, so no big model files are stored.
/// The same seed always gives the same city, so every participant sees the same one.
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
    [SerializeField] private Material roofMaterial;
    [SerializeField] private Material streetMaterial;
    [SerializeField] private Material[] carMaterials;

    [Header("Layout")]
    [SerializeField] private int seed = 7;
    [Tooltip("How far below the start of the course the streets are, in metres.")]
    [SerializeField] private float depth = 80f;
    [SerializeField] private float radius = 600f;
    [SerializeField] private float blockSize = 40f;
    [SerializeField] private float streetWidth = 12f;

    [Header("Empty ground under the course (the construction site)")]
    [SerializeField] private Vector2 siteCentre = new Vector2(-27f, -2f);
    [SerializeField] private Vector2 siteSize = new Vector2(130f, 70f);

    private const float FloorHeight = 3.2f;
    private const float Pavement = 2f;

    // The construction site is built on the same ground as the city
    public float Depth => depth;
    public Vector2 SiteCentre => siteCentre;
    public Vector2 SiteSize => siteSize;

    protected override void Build()
    {
        if (facades == null || facades.Length == 0 || roofMaterial == null || streetMaterial == null) return;

        var random = new System.Random(seed);
        BuildStreets();
        BuildBuildings(random);
        BuildCars(random);
    }

    // ---------- Buildings ----------

    private void BuildBuildings(System.Random random)
    {
        // One sub-mesh per facade material, and the last one for the roofs
        var mesh = new BoxMeshBuilder(facades.Length + 1);
        int roof = facades.Length;

        var site = new Rect(siteCentre - siteSize / 2f, siteSize);
        float lotArea = blockSize - streetWidth - 2f * Pavement;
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
                float width = lot * Range(random, 0.7f, 0.92f);
                float length = lot * Range(random, 0.7f, 0.92f);
                float height = Floors(random, Vector2.Distance(position, siteCentre)) * FloorHeight;
                int facade = random.Next(facades.Length);

                var min = new Vector3(position.x - width / 2f, -depth, position.y - length / 2f);
                var max = new Vector3(position.x + width / 2f, -depth + height, position.y + length / 2f);
                mesh.AddBox(min, max, facade, roof, facades[facade].tileMeters, (float)random.NextDouble());

                // Machines on the roof, which help the eye to judge the distance
                int units = random.Next(0, 3);
                for (int u = 0; u < units; u++)
                {
                    var size = new Vector3(Range(random, 1.5f, 3f), Range(random, 1f, 2.5f), Range(random, 1.5f, 3f));
                    var corner = new Vector3(Range(random, min.x, max.x - size.x), max.y, Range(random, min.z, max.z - size.z));
                    mesh.AddBox(corner, corner + size, roof, roof, 8f);
                }
            }
        }

        var materials = new List<Material>();
        foreach (var f in facades) materials.Add(f.material);
        materials.Add(roofMaterial);
        AddPart("Buildings", mesh.ToMesh(), materials.ToArray());
    }

    // Mostly low blocks, a few towers; only far from the course may a tower rise above it
    private static int Floors(System.Random random, float distanceFromCourse)
    {
        double chance = random.NextDouble();
        if (distanceFromCourse > 220f && chance < 0.08) return random.Next(24, 37);
        if (chance < 0.14) return random.Next(15, 21);
        return random.Next(3, 13);
    }

    // ---------- Streets and cars ----------

    private void BuildStreets()
    {
        float half = radius * 2f;
        var mesh = new Mesh { name = "Streets", hideFlags = HideFlags.DontSave };
        var corners = new[]
        {
            new Vector3(-half, -depth, -half), new Vector3(-half, -depth, half),
            new Vector3(half, -depth, half), new Vector3(half, -depth, -half)
        };
        // The texture is one city block; its edges are the middle of the streets
        var uv = new Vector2[4];
        for (int i = 0; i < 4; i++)
            uv[i] = new Vector2(corners[i].x, corners[i].z) / blockSize + Vector2.one * 0.5f;
        mesh.vertices = corners;
        mesh.uv = uv;
        mesh.triangles = new[] { 0, 1, 2, 0, 2, 3 };
        mesh.RecalculateNormals();

        var material = new Material(streetMaterial) { hideFlags = HideFlags.DontSave };
        material.mainTexture = DrawBlockTexture(256);
        Keep(material);

        AddPart("Streets", mesh, new[] { material });
    }

    private Texture2D DrawBlockTexture(int pixels)
    {
        var texture = new Texture2D(pixels, pixels, TextureFormat.RGB24, true)
        {
            wrapMode = TextureWrapMode.Repeat,
            anisoLevel = 8,
            hideFlags = HideFlags.DontSave
        };

        var asphalt = new Color(0.20f, 0.21f, 0.23f);
        var paint = new Color(0.78f, 0.77f, 0.70f);
        var pavement = new Color(0.55f, 0.54f, 0.52f);
        var yard = new Color(0.40f, 0.40f, 0.37f);
        var random = new System.Random(seed);

        for (int x = 0; x < pixels; x++)
        for (int z = 0; z < pixels; z++)
        {
            float mx = (x + 0.5f) / pixels * blockSize;
            float mz = (z + 0.5f) / pixels * blockSize;
            float dx = Mathf.Min(mx, blockSize - mx); // metres to the nearest street middle
            float dz = Mathf.Min(mz, blockSize - mz);
            float nearest = Mathf.Min(dx, dz);

            Color colour;
            if (nearest < streetWidth / 2f)
            {
                bool dashAlongZ = dx < 0.2f && dz > streetWidth / 2f && Mathf.Repeat(mz, 6f) < 3f;
                bool dashAlongX = dz < 0.2f && dx > streetWidth / 2f && Mathf.Repeat(mx, 6f) < 3f;
                colour = dashAlongZ || dashAlongX ? paint : asphalt;
            }
            else
            {
                colour = nearest < streetWidth / 2f + Pavement ? pavement : yard;
            }

            texture.SetPixel(x, z, colour * Range(random, 0.94f, 1.06f));
        }

        texture.Apply();
        Keep(texture);
        return texture;
    }

    private void BuildCars(System.Random random)
    {
        if (carMaterials == null || carMaterials.Length == 0) return;

        var mesh = new BoxMeshBuilder(carMaterials.Length);
        int streets = Mathf.CeilToInt(radius / blockSize);
        float lane = streetWidth / 4f;

        for (int s = -streets; s < streets; s++)
        {
            float line = (s + 0.5f) * blockSize;
            for (float along = -radius; along < radius; along += 14f)
            {
                if (random.NextDouble() > 0.18) continue;

                bool alongX = random.Next(2) == 0;
                float side = random.Next(2) == 0 ? -lane : lane;
                int colour = random.Next(carMaterials.Length);

                var size = alongX ? new Vector3(4.5f, 1.5f, 2f) : new Vector3(2f, 1.5f, 4.5f);
                var centre = alongX
                    ? new Vector3(along, -depth + 0.75f, line + side)
                    : new Vector3(line + side, -depth + 0.75f, along);
                mesh.AddBox(centre - size / 2f, centre + size / 2f, colour, colour, 4f);
            }
        }

        AddPart("Cars", mesh.ToMesh(), carMaterials);
    }
}
