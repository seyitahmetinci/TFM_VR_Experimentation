using Unity.AI.Navigation;
using UnityEngine;
using VRLogger.Components;

/// <summary>
/// Builds the objects of one maze from a <see cref="MazeLayout"/>: floor, walls, start, exit,
/// the logging zones at the decision points and the NavMesh. Call <see cref="Build"/> once per maze.
/// Cell (0, 0) is at the origin of this object and the maze grows towards +x and +z.
/// </summary>
public class MazeBuilder : MonoBehaviour
{
    [Header("Size in metres")]
    [SerializeField, Min(1f)] float cellSize = 3f;
    [SerializeField, Min(1f)] float wallHeight = 2.5f;
    [SerializeField, Min(0.05f)] float wallThickness = 0.3f;

    [Header("Look")]
    [SerializeField] Material wallMaterial;
    [SerializeField] Material floorMaterial;

    const string MazeExitTag = "MazeExit";
    const float FloorThickness = 0.2f;
    const float StartHeight = 0.2f;

    Transform root;

    /// <summary>Where the player starts, in the middle of the first cell and looking along the path.</summary>
    public Transform StartPoint { get; private set; }

    /// <summary>The goal trigger in the middle of the last cell. It is tagged MazeExit.</summary>
    public Transform ExitPoint { get; private set; }

    public void Build(MazeLayout layout)
    {
        root = new GameObject("Maze (seed " + layout.Seed + ")").transform;
        root.SetParent(transform, false);

        BuildFloor(layout);
        BuildWalls(layout);
        BuildStart(layout);
        BuildExit(layout);
        BuildDecisionZones(layout);
        BuildBoundsMarkers(layout);
        BakeNavMesh();
    }

    Vector3 CellCenter(Vector2Int cell)
    {
        return new Vector3((cell.x + 0.5f) * cellSize, 0f, (cell.y + 0.5f) * cellSize);
    }

    GameObject CreateBox(string name, Transform parent, Vector3 center, Vector3 size, Material material)
    {
        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = name;
        box.transform.SetParent(parent, false);
        box.transform.localPosition = center;
        box.transform.localScale = size;
        if (material != null)
            box.GetComponent<Renderer>().sharedMaterial = material;
        return box;
    }

    void BuildFloor(MazeLayout layout)
    {
        float width = layout.Width * cellSize + wallThickness;
        float depth = layout.Height * cellSize + wallThickness;
        Vector3 center = new Vector3(width / 2f - wallThickness / 2f, -FloorThickness / 2f, depth / 2f - wallThickness / 2f);
        CreateBox("Floor", root, center, new Vector3(width, FloorThickness, depth), floorMaterial);
    }

    void BuildWalls(MazeLayout layout)
    {
        var walls = new GameObject("Walls").transform;
        walls.SetParent(root, false);

        for (int y = 0; y < layout.Height; y++)
        {
            for (int x = 0; x < layout.Width; x++)
            {
                var cell = new Vector2Int(x, y);
                // Every wall belongs to exactly one cell: its north or east side. Only the outer
                // west and south walls need their own check.
                if (!layout.IsOpen(cell, MazeSide.North)) BuildWall(walls, cell, MazeSide.North);
                if (!layout.IsOpen(cell, MazeSide.East)) BuildWall(walls, cell, MazeSide.East);
                if (x == 0 && !layout.IsOpen(cell, MazeSide.West)) BuildWall(walls, cell, MazeSide.West);
                if (y == 0 && !layout.IsOpen(cell, MazeSide.South)) BuildWall(walls, cell, MazeSide.South);
            }
        }
    }

    void BuildWall(Transform parent, Vector2Int cell, MazeSide side)
    {
        // The wall is a little longer than the cell, so neighbouring walls overlap at the corners
        bool alongX = side == MazeSide.North || side == MazeSide.South;
        Vector3 center = CellCenter(cell) + SideOffset(side) + Vector3.up * wallHeight / 2f;
        Vector3 size = alongX
            ? new Vector3(cellSize + wallThickness, wallHeight, wallThickness)
            : new Vector3(wallThickness, wallHeight, cellSize + wallThickness);
        CreateBox("Wall " + cell.x + "," + cell.y + " " + side, parent, center, size, wallMaterial);
    }

    /// <summary>The middle of the given side of a cell, relative to the middle of the cell.</summary>
    Vector3 SideOffset(MazeSide side)
    {
        Vector2Int step = side.ToOffset();
        return new Vector3(step.x, 0f, step.y) * (cellSize / 2f);
    }

    void BuildStart(MazeLayout layout)
    {
        StartPoint = new GameObject("StartPoint").transform;
        StartPoint.SetParent(root, false);
        StartPoint.localPosition = CellCenter(layout.Start) + Vector3.up * StartHeight;

        Vector3 towardsFirstStep = CellCenter(layout.SolutionPath[1]) - CellCenter(layout.Start);
        StartPoint.localRotation = Quaternion.LookRotation(towardsFirstStep);
    }

    void BuildExit(MazeLayout layout)
    {
        GameObject exit = new GameObject("MazeExit");
        exit.tag = MazeExitTag;
        exit.transform.SetParent(root, false);
        exit.transform.localPosition = CellCenter(layout.Exit);

        var trigger = exit.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(cellSize * 0.6f, 2f, cellSize * 0.6f);
        trigger.center = Vector3.up;
        exit.AddComponent<GoalTrigger>();
        ExitPoint = exit.transform;
    }

    /// <summary>A logging zone on every junction of the solution path: leaving it towards the exit is a success.</summary>
    void BuildDecisionZones(MazeLayout layout)
    {
        var zones = new GameObject("Decision zones").transform;
        zones.SetParent(root, false);

        for (int i = 0; i < layout.DecisionPoints.Count; i++)
        {
            DecisionPoint point = layout.DecisionPoints[i];
            GameObject zone = new GameObject("Cruce_" + (i + 1).ToString("00"));
            zone.transform.SetParent(zones, false);
            zone.transform.localPosition = CellCenter(point.cell) + Vector3.up;

            var box = zone.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(cellSize - 0.4f, 2f, cellSize - 0.4f);

            var logger = zone.AddComponent<DirectionalSemanticZoneLogger>();
            logger.zoneId = zone.name;
            logger.validTriggerMask = -1;
            foreach (MazeSide side in MazeSideExtensions.All)
            {
                if (layout.IsOpen(point.cell, side))
                    AddExitBeacon(logger, side, point);
            }
        }
    }

    void AddExitBeacon(DirectionalSemanticZoneLogger logger, MazeSide side, DecisionPoint point)
    {
        var beacon = new GameObject("Exit " + side).transform;
        beacon.SetParent(logger.transform, false);
        beacon.position = logger.transform.position + SideOffset(side);

        SemanticZoneType result = side == point.correctExit ? SemanticZoneType.Success
            : side == point.arrivedFrom ? SemanticZoneType.Backtrack
            : SemanticZoneType.Fail;

        logger.customExits.Add(new DirectionalSemanticZoneLogger.CustomDirectionalExit
        {
            faceName = side.ToString(),
            beaconTransform = beacon,
            resultType = result
        });
    }

    /// <summary>The four corners of the play area, for the plots of the analysis.</summary>
    void BuildBoundsMarkers(MazeLayout layout)
    {
        float width = layout.Width * cellSize;
        float depth = layout.Height * cellSize;
        float margin = 1f;

        var markers = new GameObject("Bounds markers").transform;
        markers.SetParent(root, false);
        foreach (float x in new[] { -margin, width + margin })
        {
            foreach (float z in new[] { -margin, depth + margin })
            {
                var marker = new GameObject("Bound");
                marker.transform.SetParent(markers, false);
                marker.transform.localPosition = new Vector3(x, 0.5f, z);
                marker.AddComponent<EnvironmentBoundsMarker>();
            }
        }
    }

    void BakeNavMesh()
    {
        var surface = root.gameObject.AddComponent<NavMeshSurface>();
        surface.collectObjects = CollectObjects.Children;
        surface.useGeometry = UnityEngine.AI.NavMeshCollectGeometry.PhysicsColliders;
        surface.BuildNavMesh();
    }
}
