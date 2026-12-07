using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Collects many boxes and beams into one mesh, so a lot of scenery costs only a few draw calls.
/// There is one sub-mesh per material.
/// </summary>
public class BoxMeshBuilder
{
    private readonly List<Vector3> vertices = new List<Vector3>();
    private readonly List<Vector3> normals = new List<Vector3>();
    private readonly List<Vector2> uvs = new List<Vector2>();
    private readonly List<int>[] triangles;

    public BoxMeshBuilder(int subMeshes)
    {
        triangles = new List<int>[subMeshes];
        for (int i = 0; i < subMeshes; i++) triangles[i] = new List<int>();
    }

    /// <summary>An upright box: the four walls and the top. The bottom is never seen.</summary>
    public void AddBox(Vector3 min, Vector3 max, int walls, int top, float tileMeters, float shift = 0f,
        float topTileMeters = 8f)
    {
        float width = (max.x - min.x) / tileMeters;
        float length = (max.z - min.z) / tileMeters;
        float height = (max.y - min.y) / tileMeters;

        AddWall(walls, new Vector3(min.x, min.y, min.z), new Vector3(max.x, min.y, min.z), max.y, Vector3.back, shift, width, height);
        AddWall(walls, new Vector3(max.x, min.y, max.z), new Vector3(min.x, min.y, max.z), max.y, Vector3.forward, shift, width, height);
        AddWall(walls, new Vector3(min.x, min.y, max.z), new Vector3(min.x, min.y, min.z), max.y, Vector3.left, shift, length, height);
        AddWall(walls, new Vector3(max.x, min.y, min.z), new Vector3(max.x, min.y, max.z), max.y, Vector3.right, shift, length, height);

        var topSize = new Vector2(max.x - min.x, max.z - min.z) / topTileMeters;
        AddQuad(top,
            new Vector3(min.x, max.y, min.z), new Vector3(min.x, max.y, max.z),
            new Vector3(max.x, max.y, max.z), new Vector3(max.x, max.y, min.z),
            Vector3.up, Vector2.zero, topSize);
    }

    /// <summary>
    /// A closed box with all six sides, for things seen from below too. Shifting the texture keeps
    /// neighbouring boxes from looking like copies.
    /// </summary>
    public void AddBlock(Vector3 min, Vector3 max, int subMesh, float tileMeters, Vector2 shift = default) =>
        AddTurnedBlock((min + max) / 2f, Quaternion.identity, max - min, subMesh, tileMeters, shift);

    /// <summary>The same box turned any way, for sloping pieces.</summary>
    public void AddTurnedBlock(Vector3 centre, Quaternion turn, Vector3 size, int subMesh, float tileMeters,
        Vector2 shift = default)
    {
        Vector3 half = size / 2f;
        Vector3 right = turn * Vector3.right;
        Vector3 up = turn * Vector3.up;
        Vector3 forward = turn * Vector3.forward;

        AddFace(subMesh, centre + right * half.x, right, up, half.z, half.y, tileMeters, shift);
        AddFace(subMesh, centre - right * half.x, -right, up, half.z, half.y, tileMeters, shift);
        AddFace(subMesh, centre + forward * half.z, forward, up, half.x, half.y, tileMeters, shift);
        AddFace(subMesh, centre - forward * half.z, -forward, up, half.x, half.y, tileMeters, shift);
        AddFace(subMesh, centre + up * half.y, up, forward, half.x, half.z, tileMeters, shift);
        AddFace(subMesh, centre - up * half.y, -up, forward, half.x, half.z, tileMeters, shift);
    }

    /// <summary>A square bar between two points, in any direction.</summary>
    public void AddBeam(Vector3 from, Vector3 to, float thickness, int subMesh, float tileMeters)
    {
        Vector3 along = (to - from).normalized;
        Vector3 reference = Mathf.Abs(along.y) > 0.99f ? Vector3.right : Vector3.up;
        Vector3 side = Vector3.Cross(along, reference).normalized;
        Vector3 other = Vector3.Cross(along, side);

        Vector3 middle = (from + to) / 2f;
        float half = thickness / 2f;
        float halfLength = Vector3.Distance(from, to) / 2f;

        foreach (var normal in new[] { side, -side, other, -other })
            AddFace(subMesh, middle + normal * half, normal, along, half, halfLength, tileMeters);

        AddFace(subMesh, to, along, side, half, half, tileMeters);
        AddFace(subMesh, from, -along, side, half, half, tileMeters);
    }

    /// <summary>A ten-sided drum with a pointed lid, such as a water tank.</summary>
    public void AddDrum(Vector3 foot, float radius, float height, float lid, int subMesh, float tileMeters)
    {
        const int sides = 10;
        Vector3 apex = foot + Vector3.up * (height + lid);

        for (int i = 0; i < sides; i++)
        {
            Vector3 from = Around(i * 2f * Mathf.PI / sides) * radius;
            Vector3 to = Around((i + 1) * 2f * Mathf.PI / sides) * radius;
            Vector3 outwards = (from + to).normalized;
            Vector3 lift = Vector3.up * height;

            AddQuad(subMesh, foot + from, foot + from + lift, foot + to + lift, foot + to, outwards,
                Vector2.zero, new Vector2(Vector3.Distance(from, to), height) / tileMeters);
            AddQuad(subMesh, foot + from + lift, apex, apex, foot + to + lift, (outwards + Vector3.up).normalized,
                Vector2.zero, Vector2.one);
        }
    }

    /// <summary>A flat ring facing up, or a whole disc when the inner radius is 0.</summary>
    public void AddRing(Vector3 centre, float inner, float outer, int sides, int subMesh, float tileMeters)
    {
        float step = 2f * Mathf.PI / sides;
        for (int i = 0; i < sides; i++)
        {
            Vector3 from = Around(i * step);
            Vector3 to = Around((i + 1) * step);
            AddQuad(subMesh, centre + from * inner, centre + to * inner, centre + to * outer, centre + from * outer,
                Vector3.up, new Vector2(0f, i * step * outer) / tileMeters,
                new Vector2(outer - inner, (i + 1) * step * outer) / tileMeters);
        }
    }

    /// <summary>The side and underside of a round plate; its top is added with AddRing.</summary>
    public void AddRoundSide(Vector3 foot, float radius, float height, int sides, int side, int under,
        float tileMeters)
    {
        float step = 2f * Mathf.PI / sides;
        Vector3 lift = Vector3.up * height;
        for (int i = 0; i < sides; i++)
        {
            Vector3 from = Around(i * step) * radius;
            Vector3 to = Around((i + 1) * step) * radius;
            AddQuad(side, foot + from, foot + from + lift, foot + to + lift, foot + to, (from + to).normalized,
                new Vector2(i * step * radius, 0f) / tileMeters,
                new Vector2((i + 1) * step * radius, height) / tileMeters);
            AddQuad(under, foot, foot + from, foot + to, foot, Vector3.down, Vector2.zero, Vector2.one);
        }
    }

    private static Vector3 Around(float angle) => new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));

    private void AddFace(int subMesh, Vector3 centre, Vector3 normal, Vector3 up, float halfWidth,
        float halfHeight, float tileMeters, Vector2 shift = default)
    {
        // "right" as seen by someone looking at the face from outside
        Vector3 right = Vector3.Cross(up, -normal);
        Vector3 x = right * halfWidth;
        Vector3 y = up * halfHeight;

        AddQuad(subMesh, centre - x - y, centre - x + y, centre + x + y, centre + x - y, normal,
            shift, shift + new Vector2(halfWidth, halfHeight) * 2f / tileMeters);
    }

    private void AddWall(int subMesh, Vector3 left, Vector3 right, float topY, Vector3 normal,
        float shift, float uvWidth, float uvHeight)
    {
        AddQuad(subMesh,
            left, new Vector3(left.x, topY, left.z), new Vector3(right.x, topY, right.z), right,
            normal, new Vector2(shift, 0f), new Vector2(shift + uvWidth, uvHeight));
    }

    // Corners clockwise as seen from outside: bottom left, top left, top right, bottom right
    private void AddQuad(int subMesh, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normal,
        Vector2 uvMin, Vector2 uvMax)
    {
        int first = vertices.Count;
        vertices.Add(a);
        vertices.Add(b);
        vertices.Add(c);
        vertices.Add(d);
        for (int i = 0; i < 4; i++) normals.Add(normal);
        uvs.Add(uvMin);
        uvs.Add(new Vector2(uvMin.x, uvMax.y));
        uvs.Add(uvMax);
        uvs.Add(new Vector2(uvMax.x, uvMin.y));

        triangles[subMesh].AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
    }

    public Mesh ToMesh()
    {
        var mesh = new Mesh { indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
        mesh.SetVertices(vertices);
        mesh.SetNormals(normals);
        mesh.SetUVs(0, uvs);
        mesh.subMeshCount = triangles.Length;
        for (int i = 0; i < triangles.Length; i++) mesh.SetTriangles(triangles[i], i);
        mesh.RecalculateTangents(); // needed by materials with a normal map
        mesh.RecalculateBounds();
        return mesh;
    }
}
