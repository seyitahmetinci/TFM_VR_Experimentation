using System;
using UnityEngine;

/// <summary>
/// Scaffolding under the platforms, from just below the walking surface down to the site. The level
/// repeats every few metres and shrinks into the distance, which is what lets the eye judge the height.
/// Scenery only (see GeneratedScenery).
/// </summary>
[ExecuteAlways]
public class ScaffoldTowers : GeneratedScenery
{
    [Serializable]
    private struct Tower
    {
        [Tooltip("Middle of the platform. Y is where the tubes end, just below its surface.")]
        public Vector3 top;
        [Tooltip("Width (x) and depth (z) of the platform.")]
        public Vector2 size;

        public Tower(float x, float y, float z, float width, float depth)
        {
            top = new Vector3(x, y, z);
            size = new Vector2(width, depth);
        }
    }

    [Serializable]
    private struct Ladder
    {
        [Tooltip("Middle of the top rung. The ladder faces along z.")]
        public Vector3 top;
        public float length;

        public Ladder(float x, float y, float z, float length)
        {
            top = new Vector3(x, y, z);
            this.length = length;
        }
    }

    private const int Tube = 0;
    private const int Planks = 1;

    private const float PlankTile = 0.5f;
    private const float TubeThickness = 0.07f;
    private const float BraceThickness = 0.05f;
    private const float Outward = 0.12f;  // the tubes stand just outside the platform, to be seen from above
    private const float MaxBay = 2.6f;    // widest gap between two uprights

    [Tooltip("Gives the depth of the ground.")]
    [SerializeField] private CityBelow city;

    [SerializeField] private Material tubeMaterial;
    [SerializeField] private Material plankMaterial;

    [SerializeField] private float levelHeight = 2.5f;

    [SerializeField] private Tower[] towers =
    {
        new Tower(0.25f, -0.25f, -0.87f, 5f, 5f),
        // Narrower than its platform on one side, to clear the larger start floor of the teleport version
        new Tower(-6.5f, 1.75f, -2.37f, 2.5f, 3f),
        new Tower(-11.25f, 1.75f, -2.4f, 3f, 3f),
        new Tower(-11.25f, 1.75f, 2.63f, 3f, 3f),
        new Tower(-21.75f, 4.75f, 0.13f, 4f, 3f),
        new Tower(-20.75f, 4.75f, 4.63f, 2f, 2f),
        new Tower(-25.5f, 4.75f, -0.87f, 3.5f, 2f),
        new Tower(-24.75f, 4.75f, 4.13f, 5f, 2f),
        new Tower(-42.25f, 8.75f, -0.87f, 10f, 5f)
    };

    [SerializeField] private Ladder[] ladders =
    {
        new Ladder(-6.9f, 1.3f, -0.6f, 30f),
        new Ladder(-12.2f, 1.3f, -0.6f, 24f),
        new Ladder(-39f, 8.3f, 1.9f, 36f)
    };

    protected override void Build()
    {
        if (city == null || tubeMaterial == null || plankMaterial == null) return;

        var mesh = new BoxMeshBuilder(2);
        float ground = -city.Depth;

        for (int i = 0; i < towers.Length; i++) AddTower(mesh, towers[i], ground, i);
        foreach (var ladder in ladders) AddLadder(mesh, ladder);

        AddPart("Scaffolding", mesh.ToMesh(), new[] { tubeMaterial, plankMaterial }, true);
    }

    private void AddTower(BoxMeshBuilder mesh, Tower tower, float ground, int number)
    {
        float halfX = tower.size.x / 2f + Outward;
        float halfZ = tower.size.y / 2f + Outward;
        var corners = new[]
        {
            new Vector3(-halfX, 0f, -halfZ), new Vector3(halfX, 0f, -halfZ),
            new Vector3(halfX, 0f, halfZ), new Vector3(-halfX, 0f, halfZ)
        };
        var foot = new Vector3(tower.top.x, 0f, tower.top.z);

        for (int side = 0; side < 4; side++)
        {
            Vector3 from = foot + corners[side];
            Vector3 to = foot + corners[(side + 1) % 4];
            int bays = Mathf.Max(1, Mathf.CeilToInt(Vector3.Distance(from, to) / MaxBay));

            for (int bay = 0; bay < bays; bay++)
            {
                Vector3 a = Vector3.Lerp(from, to, (float)bay / bays);
                Vector3 b = Vector3.Lerp(from, to, (bay + 1f) / bays);

                mesh.AddBeam(At(a, ground), At(a, tower.top.y), TubeThickness, Tube, 1f);

                int level = 0;
                for (float y = tower.top.y - 0.1f; y > ground + 0.5f; y -= levelHeight, level++)
                {
                    mesh.AddBeam(At(a, y), At(b, y), TubeThickness, Tube, 1f);

                    // Diagonals in a chequered pattern, as on real scaffolding
                    if ((level + bay + side) % 2 != 0) continue;
                    float below = Mathf.Max(y - levelHeight, ground);
                    bool rising = level % 2 == 0;
                    mesh.AddBeam(At(rising ? a : b, y), At(rising ? b : a, below), BraceThickness, Tube, 1f);
                }
            }
        }

        AddWalkways(mesh, tower, ground, number);
    }

    // A few boards on every third level, along one side after the other
    private void AddWalkways(BoxMeshBuilder mesh, Tower tower, float ground, int number)
    {
        const float board = 0.22f;
        const float thickness = 0.05f;

        float halfX = tower.size.x / 2f;
        float halfZ = tower.size.y / 2f;
        int turn = number;

        for (float y = tower.top.y - 0.1f - levelHeight; y > ground + 2f; y -= levelHeight * 3f, turn++)
        {
            bool front = turn % 2 == 0;

            for (int i = 0; i < 3; i++)
            {
                float z = tower.top.z + (front ? -halfZ + i * (board + 0.02f) : halfZ - board - i * (board + 0.02f));
                mesh.AddBlock(new Vector3(tower.top.x - halfX, y + 0.035f, z),
                    new Vector3(tower.top.x + halfX, y + 0.035f + thickness, z + board), Planks, PlankTile,
                    new Vector2(i * 0.37f + turn * 0.13f, i * 0.21f));
            }
        }
    }

    private static void AddLadder(BoxMeshBuilder mesh, Ladder ladder)
    {
        const float halfWidth = 0.25f;
        const float rungSpacing = 0.3f;

        Vector3 side = Vector3.right * halfWidth;
        Vector3 bottom = ladder.top + Vector3.down * ladder.length;

        mesh.AddBeam(bottom - side, ladder.top - side, 0.06f, Tube, 1f);
        mesh.AddBeam(bottom + side, ladder.top + side, 0.06f, Tube, 1f);

        for (float depth = 0f; depth < ladder.length; depth += rungSpacing)
        {
            Vector3 rung = ladder.top + Vector3.down * depth;
            mesh.AddBeam(rung - side, rung + side, 0.035f, Tube, 1f);
        }
    }

    private static Vector3 At(Vector3 point, float height) => new Vector3(point.x, height, point.z);
}
