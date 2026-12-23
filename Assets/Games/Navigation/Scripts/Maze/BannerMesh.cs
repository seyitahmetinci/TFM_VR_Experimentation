using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The banners of a maze as one mesh. Like the walls, every corner of the cloth carries its baked light as a colour.
/// </summary>
public static class BannerMesh
{
    const float Width = 1.2f;
    const float Height = 2.4f;
    const float Bottom = 1.2f;
    const float DistanceFromWall = 0.03f;

    /// <summary>Banners are never darker than this (the colour is stored divided by the light scale), so the symbol can always be read.</summary>
    const float DarkestLight = 0.1f;

    const int ColumnsOfSquares = 4;
    const int RowsOfSquares = 8;

    public static Mesh Build(IReadOnlyList<MazeLandmark> landmarks, MazeGeometry geometry, MazeLighting lighting)
    {
        int atlasRows = BannerAtlas.Rows(landmarks.Count);
        var vertices = new List<Vector3>();
        var normals = new List<Vector3>();
        var uvs = new List<Vector2>();
        var colors = new List<Color>();
        var triangles = new List<int>();

        for (int slot = 0; slot < landmarks.Count; slot++)
        {
            Vector4 rect = BannerAtlas.SlotRect(slot, atlasRows);
            foreach (MazeSide side in MazeSideExtensions.All)
            {
                if ((landmarks[slot].walls & side) != 0)
                    AddBanner(geometry, lighting, landmarks[slot].cell, side, rect, vertices, normals, uvs, colors, triangles);
            }
        }

        var mesh = new Mesh { name = "Banners" };
        mesh.SetVertices(vertices);
        mesh.SetNormals(normals);
        mesh.SetUVs(0, uvs);
        mesh.SetColors(colors);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateBounds();
        return mesh;
    }

    static void AddBanner(MazeGeometry geometry, MazeLighting lighting, Vector2Int cell, MazeSide side, Vector4 rect,
        List<Vector3> vertices, List<Vector3> normals, List<Vector2> uvs, List<Color> colors, List<int> triangles)
    {
        Vector3 towardsWall = geometry.SideOffset(side).normalized;
        Vector3 normal = -towardsWall;
        float reach = geometry.CellSize / 2f - geometry.WallThickness / 2f - DistanceFromWall;

        // The cloth is seen from inside the cell: its right side is the right side of someone who looks at the wall
        Vector3 across = Vector3.Cross(normal, Vector3.up);
        Vector3 origin = geometry.CellCenter(cell) + towardsWall * reach - across * (Width / 2f) + Vector3.up * Bottom;

        int first = vertices.Count;
        for (int v = 0; v <= RowsOfSquares; v++)
        {
            for (int u = 0; u <= ColumnsOfSquares; u++)
            {
                float fu = u / (float)ColumnsOfSquares;
                float fv = v / (float)RowsOfSquares;
                Vector3 point = origin + across * (Width * fu) + Vector3.up * (Height * fv);

                vertices.Add(point);
                normals.Add(normal);
                uvs.Add(new Vector2(rect.x + rect.z * fu, rect.y + rect.w * fv));
                colors.Add(Brighten(lighting.Bake(point, normal, out _)));
            }
        }

        bool flip = Vector3.Dot(Vector3.Cross(Vector3.up, across), normal) < 0f;
        for (int v = 0; v < RowsOfSquares; v++)
        {
            for (int u = 0; u < ColumnsOfSquares; u++)
            {
                int p00 = first + v * (ColumnsOfSquares + 1) + u;
                int p10 = p00 + 1;
                int p01 = p00 + ColumnsOfSquares + 1;
                int p11 = p01 + 1;
                AddTriangle(triangles, p00, flip ? p11 : p01, flip ? p01 : p11);
                AddTriangle(triangles, p00, flip ? p10 : p11, flip ? p11 : p10);
            }
        }
    }

    static Color Brighten(Color light)
    {
        return new Color(Mathf.Max(light.r, DarkestLight), Mathf.Max(light.g, DarkestLight), Mathf.Max(light.b, DarkestLight));
    }

    static void AddTriangle(List<int> triangles, int a, int b, int c)
    {
        triangles.Add(a);
        triangles.Add(b);
        triangles.Add(c);
    }
}
