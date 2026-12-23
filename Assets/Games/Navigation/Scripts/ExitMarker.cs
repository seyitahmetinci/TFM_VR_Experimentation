using UnityEngine;

/// <summary>
/// The marker of the exit: a gold ring on the floor, a soft glow inside it and a column of light that fades out upwards.
/// Everything is flat-lit (no real light), so it shines the same in every corner of the gallery.
/// </summary>
public static class ExitMarker
{
    const int Segments = 48;

    /// <param name="floorCentre">The middle of the exit cell on the floor, in the local space of <paramref name="parent"/>.</param>
    /// <param name="height">How tall the column of light is.</param>
    /// <param name="ringMaterial">The solid gold of the ring.</param>
    /// <param name="glowMaterial">The see-through light of the floor glow and the column. Its texture fades out with the height.</param>
    public static Transform Build(Transform parent, Vector3 floorCentre, float radius, float height, Material ringMaterial, Material glowMaterial)
    {
        var marker = new GameObject("Exit marker").transform;
        marker.SetParent(parent, false);
        marker.localPosition = floorCentre;

        AddPart(marker, "Ring", RingMesh(radius * 0.86f, radius, 0.02f), ringMaterial);
        AddPart(marker, "Glow", DiscMesh(radius * 0.86f, 0.015f), glowMaterial);
        AddPart(marker, "Column", ColumnMesh(radius, height), glowMaterial);
        return marker;
    }

    static void AddPart(Transform parent, string name, Mesh mesh, Material material)
    {
        var part = new GameObject(name);
        part.transform.SetParent(parent, false);
        part.AddComponent<MeshFilter>().sharedMesh = mesh;

        var meshRenderer = part.AddComponent<MeshRenderer>();
        meshRenderer.sharedMaterial = material;
        meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        meshRenderer.receiveShadows = false;
    }

    /// <summary>A flat ring on the floor.</summary>
    static Mesh RingMesh(float innerRadius, float outerRadius, float lift)
    {
        var vertices = new Vector3[Segments * 2];
        var uvs = new Vector2[Segments * 2];
        var triangles = new int[Segments * 6];

        for (int i = 0; i < Segments; i++)
        {
            float angle = i * Mathf.PI * 2f / Segments;
            var direction = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
            vertices[i * 2] = direction * innerRadius + Vector3.up * lift;
            vertices[i * 2 + 1] = direction * outerRadius + Vector3.up * lift;
            uvs[i * 2] = new Vector2(0f, 0f);
            uvs[i * 2 + 1] = new Vector2(1f, 0f);

            int next = (i + 1) % Segments;
            int t = i * 6;
            triangles[t] = i * 2; triangles[t + 1] = next * 2; triangles[t + 2] = i * 2 + 1;
            triangles[t + 3] = i * 2 + 1; triangles[t + 4] = next * 2; triangles[t + 5] = next * 2 + 1;
        }

        return MakeMesh("ExitRing", vertices, uvs, triangles);
    }

    /// <summary>A flat disc on the floor. Its texture coordinates sit at the bright foot of the column.</summary>
    static Mesh DiscMesh(float radius, float lift)
    {
        var vertices = new Vector3[Segments + 1];
        var uvs = new Vector2[Segments + 1];
        var triangles = new int[Segments * 3];

        vertices[Segments] = Vector3.up * lift;
        uvs[Segments] = new Vector2(0.5f, 0.05f);
        for (int i = 0; i < Segments; i++)
        {
            float angle = i * Mathf.PI * 2f / Segments;
            vertices[i] = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius + Vector3.up * lift;
            uvs[i] = new Vector2(0.5f, 0.05f);

            int t = i * 3;
            triangles[t] = Segments; triangles[t + 1] = (i + 1) % Segments; triangles[t + 2] = i;
        }

        return MakeMesh("ExitGlow", vertices, uvs, triangles);
    }

    /// <summary>A tube without a lid. The texture runs from the bottom (0) to the top (1).</summary>
    static Mesh ColumnMesh(float radius, float height)
    {
        var vertices = new Vector3[(Segments + 1) * 2];
        var uvs = new Vector2[(Segments + 1) * 2];
        var triangles = new int[Segments * 6];

        for (int i = 0; i <= Segments; i++)
        {
            float angle = i * Mathf.PI * 2f / Segments;
            var side = new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
            vertices[i * 2] = side;
            vertices[i * 2 + 1] = side + Vector3.up * height;
            uvs[i * 2] = new Vector2(0.5f, 0f);
            uvs[i * 2 + 1] = new Vector2(0.5f, 1f);
        }

        for (int i = 0; i < Segments; i++)
        {
            int t = i * 6;
            triangles[t] = i * 2; triangles[t + 1] = i * 2 + 1; triangles[t + 2] = i * 2 + 2;
            triangles[t + 3] = i * 2 + 2; triangles[t + 4] = i * 2 + 1; triangles[t + 5] = i * 2 + 3;
        }

        return MakeMesh("ExitColumn", vertices, uvs, triangles);
    }

    static Mesh MakeMesh(string name, Vector3[] vertices, Vector2[] uvs, int[] triangles)
    {
        var mesh = new Mesh { name = name, vertices = vertices, uv = uvs, triangles = triangles };
        mesh.RecalculateBounds();
        return mesh;
    }
}
