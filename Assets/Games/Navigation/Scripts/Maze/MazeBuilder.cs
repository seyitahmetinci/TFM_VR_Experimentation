using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.Rendering;
using VRLogger.Components;

/// <summary>
/// Builds the objects of one maze from a <see cref="MazeLayout"/>: the lit walls, floor and ceiling, the landmarks, the
/// invisible colliders, the wall lamps, the two plaques (instructions and goal message), start, exit, the logging zones at the decision points and the NavMesh.
/// Call <see cref="Build"/> once per maze. Cell (0, 0) is at the origin of this object and the maze grows towards +x and +z.
/// </summary>
public class MazeBuilder : MonoBehaviour
{
    [Header("Size in metres")]
    [SerializeField, Min(1f)] float cellSize = 3.5f;
    [SerializeField, Min(1f)] float wallHeight = 4.5f;
    [SerializeField, Min(0.05f)] float wallThickness = 0.3f;

    [Tooltip("Leaves the top of the maze open. The sky is not set up for this yet.")]
    [SerializeField] bool openCeiling;

    [Header("Look")]
    [SerializeField] Material wallMaterial;
    [SerializeField] Material floorMaterial;
    [SerializeField] Material ceilingMaterial;
    [SerializeField] MazeLightingSettings lighting = new MazeLightingSettings();

    [Header("Wall lamps")]
    [Tooltip("The plate of a wall lamp.")]
    [SerializeField] Material lampPlateMaterial;
    [Tooltip("The glowing globe of a wall lamp. It takes its colour from the lamp.")]
    [SerializeField] Material lampGlobeMaterial;

    [Header("Exit marker")]
    [Tooltip("The solid gold ring on the floor.")]
    [SerializeField] Material exitRingMaterial;
    [Tooltip("The see-through light of the glow and the column. Its texture fades out upwards.")]
    [SerializeField] Material exitGlowMaterial;

    [Header("Landmarks")]
    [Tooltip("Hangs paintings and puts sculptures and benches in the maze, each at most once per maze, so the places can be told apart.")]
    [SerializeField] bool landmarks = true;
    [Tooltip("The pictures. Each scene is built with the wall at z = 0 and the room in front of it (towards +z). They hang at junctions first.")]
    [SerializeField] GameObject[] landmarkScenes = new GameObject[0];
    [Tooltip("Furniture and other things that stand on their own. Same layout as the pictures. They stand at dead ends and corners first.")]
    [SerializeField] GameObject[] furnitureScenes = new GameObject[0];
    [Tooltip("How much of the baked light a landmark gets, compared with the walls.")]
    [SerializeField, Range(0.2f, 1.5f)] float propLightScale = 1f;

    [Header("Plaques")]
    [Tooltip("The museum plaque that hangs on a wall. One is made at the start and one at the exit.")]
    [SerializeField] WallPlaque plaquePrefab;
    [Tooltip("Width and height in metres of the plaque with the instructions at the start.")]
    [SerializeField] Vector2 instructionsPlaqueSize = new Vector2(1.4f, 0.64f);
    [Tooltip("Width and height in metres of the plaque with the message at the exit.")]
    [SerializeField] Vector2 messagePlaqueSize = new Vector2(1.5f, 0.56f);
    [Tooltip("Height of the letters in metres.")]
    [SerializeField, Min(0.02f)] float instructionsTextHeight = 0.07f;
    [SerializeField, Min(0.02f)] float messageTextHeight = 0.075f;
    [Tooltip("The player starts every round looking at the instructions plaque. Switch off to start looking along the path.")]
    [SerializeField] bool lookAtInstructions = true;

    const string MazeExitTag = "MazeExit";
    const float FloorThickness = 0.2f;
    const float StartHeight = 0.2f;


    Transform root;
    MazeGeometry geometry;

    /// <summary>Where the player starts, in the middle of the first cell and looking along the path.</summary>
    public Transform StartPoint { get; private set; }

    /// <summary>The goal trigger in the middle of the last cell. It is tagged MazeExit.</summary>
    public Transform ExitPoint { get; private set; }

    /// <summary>The middle of every cell on the solution path, from the start to the exit, in world space on the floor.</summary>
    public IReadOnlyList<Vector3> RouteCentres => routeCentres;

    /// <summary>The direction the player looks in at the start of a round (world space, flat): at the instructions plaque, or along the path.</summary>
    public Vector3 StartFacing { get; private set; }

    /// <summary>The plaque with the instructions, on a wall of the first cell. Null if the maze has no plaque prefab.</summary>
    public WallPlaque StartPlaque { get; private set; }

    /// <summary>The plaque for the message at the goal, on a wall of the last cell. It is hidden until the controller shows it.</summary>
    public WallPlaque ExitPlaque { get; private set; }

    readonly List<Vector3> routeCentres = new List<Vector3>();

    public void Build(MazeLayout layout)
    {
        root = new GameObject("Maze (seed " + layout.Seed + ")").transform;
        root.SetParent(transform, false);
        geometry = new MazeGeometry(layout, cellSize, wallHeight, wallThickness, !openCeiling);
        List<MazeLandmark> scenes = landmarks ? MazeLandmarkPlacer.Place(layout, landmarkScenes.Length, furnitureScenes.Length) : new List<MazeLandmark>();
        List<MazeLamp> lamps = MazeLampPlacer.Place(layout, geometry, lighting, scenes);
        var bakedLight = new MazeLighting(geometry, lamps, lighting);

        // The plaques are placed now, because the player at the start may look at the first one
        MazePlaqueSpot? startPlaque = null;
        MazePlaqueSpot? exitPlaque = null;
        if (plaquePrefab != null)
        {
            startPlaque = MazePlaquePlacer.PlaceAtStart(layout, geometry, lamps, scenes, instructionsPlaqueSize.x);
            exitPlaque = MazePlaquePlacer.PlaceAtExit(layout, geometry, lamps, scenes, messagePlaqueSize.x);
        }

        BuildSurfaces(bakedLight);
        BuildLandmarks(scenes, bakedLight);
        BuildColliders();
        BuildStart(layout, startPlaque);
        BuildExit(layout);
        BuildRoute(layout);
        BuildDecisionZones(layout);
        BuildBoundsMarkers();
        BakeNavMesh();
        BuildLamps(lamps);
        BuildExitMarker(layout);
        BuildPlaques(startPlaque, exitPlaque);
    }

    /// <summary>The walls, floor and ceiling you see: one mesh with the light of the lamps baked into it. It has no collider.</summary>
    void BuildSurfaces(MazeLighting bakedLight)
    {
        var mesh = MazeSurfaceMesh.Build(geometry, bakedLight);

        var surfaces = new GameObject("Surfaces");
        surfaces.transform.SetParent(root, false);
        surfaces.AddComponent<MeshFilter>().sharedMesh = mesh;

        var meshRenderer = surfaces.AddComponent<MeshRenderer>();
        meshRenderer.sharedMaterials = new[] { wallMaterial, floorMaterial, ceilingMaterial };
        DisableLightEffects(meshRenderer);
    }

    /// <summary>
    /// The hand-made scenes. They are made before the NavMesh, so the guide walks round them. Each scene gets the baked
    /// light of the place where it stands.
    /// </summary>
    void BuildLandmarks(List<MazeLandmark> scenes, MazeLighting bakedLight)
    {
        var parent = new GameObject("Landmarks").transform;
        parent.SetParent(root, false);

        foreach (MazeLandmark landmark in scenes)
        {
            Vector3 towardsWall = geometry.SideOffset(landmark.wall).normalized;
            float reach = cellSize / 2f - wallThickness / 2f;
            Vector3 position = geometry.CellCenter(landmark.cell) + towardsWall * reach;

            GameObject prefab = landmark.design < landmarkScenes.Length ? landmarkScenes[landmark.design] : furnitureScenes[landmark.design - landmarkScenes.Length];
            GameObject scene = Instantiate(prefab, parent);
            scene.name = prefab.name + " " + landmark.cell.x + "," + landmark.cell.y;
            scene.transform.localPosition = position;
            scene.transform.localRotation = Quaternion.LookRotation(-towardsWall);

            // The light is measured a little in front of the wall, not inside it
            Vector3 lightPoint = position - towardsWall * 0.5f + Vector3.up * 1.2f;
            Color light = bakedLight.SampleLight(lightPoint, out Vector3 direction);
            ApplyLight(scene, light, root.TransformDirection(direction));
        }
    }

    void ApplyLight(GameObject scene, Color light, Vector3 direction)
    {
        // A model is lit by one colour, so keep it from burning out next to the walls
        light = new Color(Mathf.Min(light.r, 1.5f), Mathf.Min(light.g, 1.5f), Mathf.Min(light.b, 1.5f)) * propLightScale;

        var block = new MaterialPropertyBlock();
        block.SetColor("_LightColor", light);
        block.SetVector("_LightDirection", direction);
        block.SetColor("_AmbientColor", lighting.ambient);

        foreach (Renderer sceneRenderer in scene.GetComponentsInChildren<Renderer>())
        {
            DisableLightEffects(sceneRenderer);
            sceneRenderer.SetPropertyBlock(block);
        }
    }

    /// <summary>The light is already baked, so nothing needs shadows, light probes or reflections.</summary>
    static void DisableLightEffects(Renderer meshRenderer)
    {
        meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
        meshRenderer.receiveShadows = false;
        meshRenderer.lightProbeUsage = LightProbeUsage.Off;
        meshRenderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
    }

    /// <summary>Invisible boxes for the walls, the floor and the ceiling: they stop the player and make the NavMesh.</summary>
    void BuildColliders()
    {
        var colliders = new GameObject("Colliders").transform;
        colliders.SetParent(root, false);

        foreach (WallBox wall in geometry.Walls)
            CreateCollider("Wall", colliders, new Vector3(wall.Center.x, wallHeight / 2f, wall.Center.y), new Vector3(wall.Size.x, wallHeight, wall.Size.y));

        // The floor and the ceiling run a little under the outer walls
        float width = geometry.AreaWidth + wallThickness;
        float depth = geometry.AreaDepth + wallThickness;
        float middleX = geometry.AreaWidth / 2f;
        float middleZ = geometry.AreaDepth / 2f;
        CreateCollider("Floor", colliders, new Vector3(middleX, -FloorThickness / 2f, middleZ), new Vector3(width, FloorThickness, depth));
        if (geometry.HasCeiling)
            CreateCollider("Ceiling", colliders, new Vector3(middleX, wallHeight + FloorThickness / 2f, middleZ), new Vector3(width, FloorThickness, depth));
    }

    static void CreateCollider(string name, Transform parent, Vector3 center, Vector3 size)
    {
        var box = new GameObject(name);
        box.transform.SetParent(parent, false);
        box.transform.localPosition = center;
        box.AddComponent<BoxCollider>().size = size;
    }

    void BuildStart(MazeLayout layout, MazePlaqueSpot? startPlaque)
    {
        StartPoint = new GameObject("StartPoint").transform;
        StartPoint.SetParent(root, false);
        StartPoint.localPosition = geometry.CellCenter(layout.Start) + Vector3.up * StartHeight;

        Vector3 towardsFirstStep = geometry.CellCenter(layout.SolutionPath[1]) - geometry.CellCenter(layout.Start);
        StartPoint.localRotation = Quaternion.LookRotation(towardsFirstStep);

        // The player looks at the instructions first, so nobody misses them. The start point itself keeps facing the
        // path: the guide agent is placed one step ahead of it.
        Vector3 look = towardsFirstStep;
        if (lookAtInstructions && startPlaque.HasValue)
        {
            Vector3 towardsPlaque = startPlaque.Value.position - geometry.CellCenter(layout.Start);
            towardsPlaque.y = 0f;
            if (towardsPlaque.sqrMagnitude > 0.01f)
                look = towardsPlaque;
        }

        StartFacing = root.TransformDirection(look.normalized);
    }

    void BuildExit(MazeLayout layout)
    {
        GameObject exit = new GameObject("MazeExit");
        exit.tag = MazeExitTag;
        exit.transform.SetParent(root, false);
        exit.transform.localPosition = geometry.CellCenter(layout.Exit);

        var trigger = exit.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(cellSize * 0.6f, 2f, cellSize * 0.6f);
        trigger.center = Vector3.up;
        exit.AddComponent<GoalTrigger>();
        ExitPoint = exit.transform;
    }

    void BuildRoute(MazeLayout layout)
    {
        routeCentres.Clear();
        foreach (Vector2Int cell in layout.SolutionPath)
            routeCentres.Add(root.TransformPoint(geometry.CellCenter(cell)));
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
            zone.transform.localPosition = geometry.CellCenter(point.cell) + Vector3.up;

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
        beacon.position = logger.transform.position + geometry.SideOffset(side);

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
    void BuildBoundsMarkers()
    {
        float margin = 1f;

        var markers = new GameObject("Bounds markers").transform;
        markers.SetParent(root, false);
        foreach (float x in new[] { -margin, geometry.AreaWidth + margin })
        {
            foreach (float z in new[] { -margin, geometry.AreaDepth + margin })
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

    /// <summary>
    /// The lamps you see: a plate on the wall and a glowing globe on it. They have no colliders, and they are made after
    /// the NavMesh, so they cannot get in the way. The light itself is already baked into the surfaces.
    /// </summary>
    void BuildLamps(List<MazeLamp> lamps)
    {
        var parent = new GameObject("Lamps").transform;
        parent.SetParent(root, false);

        Mesh cube = GetPrimitiveMesh(PrimitiveType.Cube);
        Mesh sphere = GetPrimitiveMesh(PrimitiveType.Sphere);

        for (int i = 0; i < lamps.Count; i++)
        {
            MazeLamp lamp = lamps[i];
            var lampObject = new GameObject("Lamp " + (i + 1)).transform;
            lampObject.SetParent(parent, false);
            lampObject.localPosition = lamp.position;
            lampObject.localRotation = Quaternion.LookRotation(lamp.facing);

            // The lamp position is a little in front of the wall: the plate sits on the wall behind it
            CreateVisual("Plate", lampObject, cube, lampPlateMaterial, new Vector3(0f, 0f, -0.11f), new Vector3(0.1f, 0.2f, 0.03f));
            Transform globe = CreateVisual("Globe", lampObject, sphere, lampGlobeMaterial, new Vector3(0f, 0f, -0.06f), new Vector3(0.14f, 0.2f, 0.14f));
            Tint(globe.GetComponent<MeshRenderer>(), lamp.color);
        }
    }

    /// <summary>The marker of the exit cell: a gold ring on the floor and a column of light.</summary>
    void BuildExitMarker(MazeLayout layout)
    {
        ExitMarker.Build(root, geometry.CellCenter(layout.Exit), cellSize * 0.24f, wallHeight, exitRingMaterial, exitGlowMaterial);
    }

    /// <summary>The two plaques: the instructions at the start and the message at the exit. They are made after the lamps, so they can keep clear of them.</summary>
    void BuildPlaques(MazePlaqueSpot? start, MazePlaqueSpot? exit)
    {
        if (start.HasValue)
            StartPlaque = CreatePlaque("Start plaque", start.Value, instructionsPlaqueSize, instructionsTextHeight);

        if (exit.HasValue)
        {
            ExitPlaque = CreatePlaque("Exit plaque", exit.Value, messagePlaqueSize, messageTextHeight);
            ExitPlaque.Hide();
        }
    }

    WallPlaque CreatePlaque(string name, MazePlaqueSpot spot, Vector2 size, float textHeight)
    {
        WallPlaque plaque = Instantiate(plaquePrefab);
        plaque.name = name;
        plaque.Mount(root, spot.position, spot.facing, size, textHeight);
        return plaque;
    }

    static Transform CreateVisual(string name, Transform parent, Mesh mesh, Material material, Vector3 localPosition, Vector3 localScale)
    {
        var visual = new GameObject(name);
        visual.transform.SetParent(parent, false);
        visual.transform.localPosition = localPosition;
        visual.transform.localScale = localScale;
        visual.AddComponent<MeshFilter>().sharedMesh = mesh;

        var meshRenderer = visual.AddComponent<MeshRenderer>();
        meshRenderer.sharedMaterial = material;
        DisableLightEffects(meshRenderer);
        return visual.transform;
    }

    /// <summary>Gives one object its own colour without making a copy of the material.</summary>
    static void Tint(MeshRenderer meshRenderer, Color color)
    {
        var block = new MaterialPropertyBlock();
        block.SetColor("_BaseColor", color);
        meshRenderer.SetPropertyBlock(block);
    }

    /// <summary>The mesh of a Unity primitive, without the collider that a primitive object comes with.</summary>
    static Mesh GetPrimitiveMesh(PrimitiveType type)
    {
        GameObject primitive = GameObject.CreatePrimitive(type);
        Mesh mesh = primitive.GetComponent<MeshFilter>().sharedMesh;
        Destroy(primitive);
        return mesh;
    }
}
