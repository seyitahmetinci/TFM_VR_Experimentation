using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Builds the visible surfaces of a maze (walls, floor and ceiling) as one mesh. The surfaces are cut into small
/// squares, and every corner gets its baked light as a vertex colour. Submeshes: 0 walls, 1 floor, 2 ceiling.
/// </summary>
public static class MazeSurfaceMesh
{
    public const int WallsSubmesh = 0;
    public const int FloorSubmesh = 1;
    public const int CeilingSubmesh = 2;

    /// <summary>The longest side of a square, in metres, when light is baked into the vertices: smaller squares give smoother light and more vertices.</summary>
    const float BakedMaxEdge = 0.4f;

    /// <summary>Without baked light there is nothing to smooth, so the squares are large.</summary>
    const float PlainMaxEdge = 3.5f;

    /// <summary>How many metres of the maze one repeat of the textures covers.</summary>
    const float TextureTile = 2.5f;

    /// <param name="lighting">The baked light, or null for real-time light (then the vertex colours stay white).</param>
    public static Mesh Build(MazeGeometry geometry, MazeLighting lighting)
    {
        var data = new MeshData(lighting);

        AddWalls(data, geometry);
        AddFloorAndCeiling(data, geometry);

        return data.ToMesh();
    }

    static void AddWalls(MeshData data, MazeGeometry geometry)
    {
        float height = geometry.WallHeight;

        foreach (WallBox wall in geometry.Walls)
        {
            Vector2 min = wall.min;
            Vector2 max = wall.max;
            float lengthX = max.x - min.x;
            float lengthZ = max.y - min.y;

            // The four sides of the box. The top and the bottom are covered by the ceiling and the floor.
            AddWallSide(data, geometry, wall, new Vector3(max.x, 0f, min.y), Vector3.forward, lengthZ, Vector3.right, height);
            AddWallSide(data, geometry, wall, new Vector3(min.x, 0f, min.y), Vector3.forward, lengthZ, Vector3.left, height);
            AddWallSide(data, geometry, wall, new Vector3(min.x, 0f, max.y), Vector3.right, lengthX, Vector3.forward, height);
            AddWallSide(data, geometry, wall, new Vector3(min.x, 0f, min.y), Vector3.right, lengthX, Vector3.back, height);
        }
    }

    static void AddWallSide(MeshData data, MazeGeometry geometry, WallBox wall, Vector3 origin, Vector3 along, float length, Vector3 normal, float height)
    {
        // A side buried inside another wall can never be seen
        Vector3 middle = origin + along * (length / 2f) + normal * 0.02f;
        var middle2D = new Vector2(middle.x, middle.z);
        foreach (WallBox other in geometry.Walls)
            if (!other.Equals(wall) && other.Contains(middle2D))
                return;

        data.AddSurface(WallsSubmesh, origin, along, length, Vector3.up, height, normal);
    }

    static void AddFloorAndCeiling(MeshData data, MazeGeometry geometry)
    {
        // A little larger than the maze, so it runs under the outer walls
        float edge = geometry.WallThickness / 2f;
        var corner = new Vector3(-edge, 0f, -edge);
        float width = geometry.AreaWidth + geometry.WallThickness;
        float depth = geometry.AreaDepth + geometry.WallThickness;

        data.AddSurface(FloorSubmesh, corner, Vector3.right, width, Vector3.forward, depth, Vector3.up);

        if (geometry.HasCeiling)
            data.AddSurface(CeilingSubmesh, corner + Vector3.up * geometry.WallHeight, Vector3.right, width, Vector3.forward, depth, Vector3.down);
    }

    class MeshData
    {
        readonly MazeLighting lighting;
        readonly List<Vector3> vertices = new List<Vector3>();
        readonly List<Vector3> normals = new List<Vector3>();
        readonly List<Vector2> uvs = new List<Vector2>();
        readonly List<Color> colors = new List<Color>();
        readonly List<Vector4> tangents = new List<Vector4>();
        readonly List<Vector3> lightDirections = new List<Vector3>();
        readonly List<int>[] triangles = { new List<int>(), new List<int>(), new List<int>() };

        public MeshData(MazeLighting lighting)
        {
            this.lighting = lighting;
        }

        /// <summary>A flat rectangle that starts at <paramref name="origin"/>, cut into small squares.</summary>
        public void AddSurface(int submesh, Vector3 origin, Vector3 uAxis, float uLength, Vector3 vAxis, float vLength, Vector3 normal)
        {
            float maxEdge = lighting == null ? PlainMaxEdge : BakedMaxEdge;
            int uCount = Mathf.CeilToInt(uLength / maxEdge);
            int vCount = Mathf.CeilToInt(vLength / maxEdge);
            int first = vertices.Count;

            // The textures run along the u axis, so that is the direction the normal map needs (the v axis is the other one)
            float handedness = Vector3.Dot(Vector3.Cross(normal, uAxis), vAxis) > 0f ? 1f : -1f;
            var tangent = new Vector4(uAxis.x, uAxis.y, uAxis.z, handedness);

            for (int v = 0; v <= vCount; v++)
            {
                for (int u = 0; u <= uCount; u++)
                {
                    Vector3 point = origin + uAxis * (uLength * u / uCount) + vAxis * (vLength * v / vCount);
                    vertices.Add(point);
                    normals.Add(normal);
                    uvs.Add(TextureCoordinate(point, normal));
                    Vector3 lightDirection = Vector3.zero;
                    colors.Add(lighting == null ? Color.white : lighting.Bake(point, normal, out lightDirection));
                    lightDirections.Add(lightDirection);
                    tangents.Add(tangent);
                }
            }

            // Unity draws a triangle on the side where its corners run clockwise
            bool flip = Vector3.Dot(Vector3.Cross(vAxis, uAxis), normal) < 0f;
            for (int v = 0; v < vCount; v++)
            {
                for (int u = 0; u < uCount; u++)
                {
                    int p00 = first + v * (uCount + 1) + u;
                    int p10 = p00 + 1;
                    int p01 = p00 + uCount + 1;
                    int p11 = p01 + 1;
                    AddTriangle(submesh, p00, flip ? p11 : p01, flip ? p01 : p11);
                    AddTriangle(submesh, p00, flip ? p10 : p11, flip ? p11 : p10);
                }
            }
        }

        void AddTriangle(int submesh, int a, int b, int c)
        {
            triangles[submesh].Add(a);
            triangles[submesh].Add(b);
            triangles[submesh].Add(c);
        }

        /// <summary>Textures follow the world, so every wall, floor and ceiling shows its stones at the same size.</summary>
        static Vector2 TextureCoordinate(Vector3 point, Vector3 normal)
        {
            if (Mathf.Abs(normal.y) > 0.5f)
                return new Vector2(point.x, point.z) / TextureTile;
            if (Mathf.Abs(normal.x) > 0.5f)
                return new Vector2(point.z, point.y) / TextureTile;
            return new Vector2(point.x, point.y) / TextureTile;
        }

        public Mesh ToMesh()
        {
            var mesh = new Mesh { name = "Maze surfaces", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetColors(colors);
            mesh.SetTangents(tangents);
            mesh.SetUVs(1, lightDirections);
            mesh.subMeshCount = triangles.Length;
            for (int i = 0; i < triangles.Length; i++)
                mesh.SetTriangles(triangles[i], i);
            mesh.RecalculateBounds();
            mesh.UploadMeshData(true);
            return mesh;
        }
    }
}
