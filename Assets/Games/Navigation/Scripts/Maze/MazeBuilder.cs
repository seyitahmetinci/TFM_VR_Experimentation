using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.Rendering;
using VRLogger.Components;

/// <summary>
/// Builds the objects of one maze from a <see cref="MazeLayout"/>: the lit stone surfaces, the invisible colliders,
/// the torches, start, exit, the logging zones at the decision points and the NavMesh.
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

    [Header("Torches")]
    [SerializeField] Material torchHolderMaterial;
    [SerializeField] Material flameMaterial;

    [Header("Landmarks")]
    [Tooltip("Hangs a banner with its own symbol and colour in every junction and dead end, so the cells can be told apart.")]
    [SerializeField] bool landmarks = true;
    [Tooltip("Corners get a banner too (many more banners).")]
    [SerializeField] bool landmarksAtCorners = true;
    [SerializeField] Material bannerMaterial;

    const string MazeExitTag = "MazeExit";
    const float FloorThickness = 0.2f;
    const float StartHeight = 0.2f;

    Transform root;
    MazeGeometry geometry;

    /// <summary>Where the player starts, in the middle of the first cell and looking along the path.</summary>
    public Transform StartPoint { get; private set; }

    /// <summary>The goal trigger in the middle of the last cell. It is tagged MazeExit.</summary>
    public Transform ExitPoint { get; private set; }

    public void Build(MazeLayout layout)
    {
        root = new GameObject("Maze (seed " + layout.Seed + ")").transform;
        root.SetParent(transform, false);
        geometry = new MazeGeometry(layout, cellSize, wallHeight, wallThickness, !openCeiling);
        List<MazeLandmark> banners = landmarks ? MazeLandmarkPlacer.Place(layout, landmarksAtCorners) : new List<MazeLandmark>();
        List<MazeTorch> torches = MazeTorchPlacer.Place(layout, geometry, lighting, banners);
        var bakedLight = new MazeLighting(geometry, torches, lighting);

        BuildSurfaces(bakedLight);
        BuildBanners(banners, bakedLight);
        BuildColliders();
        BuildStart(layout);
        BuildExit(layout);
        BuildDecisionZones(layout);
        BuildBoundsMarkers();
        BakeNavMesh();
        BuildTorches(torches);
        BuildExitMarker(layout);
    }

    /// <summary>The stone you see: one mesh with the light of the torches baked into it. It has no collider.</summary>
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

    /// <summary>All the banners as one mesh with one texture, drawn with code, that holds every design.</summary>
    void BuildBanners(List<MazeLandmark> banners, MazeLighting bakedLight)
    {
        if (banners.Count == 0)
            return;

        var surface = new GameObject("Banners");
        surface.transform.SetParent(root, false);
        surface.AddComponent<MeshFilter>().sharedMesh = BannerMesh.Build(banners, geometry, bakedLight);

        var material = new Material(bannerMaterial);
        material.SetTexture("_BaseMap", BannerAtlas.Create(banners));
        var meshRenderer = surface.AddComponent<MeshRenderer>();
        meshRenderer.sharedMaterial = material;
        DisableLightEffects(meshRenderer);
    }

    /// <summary>The light is already baked, so nothing needs shadows, light probes or reflections.</summary>
    static void DisableLightEffects(MeshRenderer meshRenderer)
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

    void BuildStart(MazeLayout layout)
    {
        StartPoint = new GameObject("StartPoint").transform;
        StartPoint.SetParent(root, false);
        StartPoint.localPosition = geometry.CellCenter(layout.Start) + Vector3.up * StartHeight;

        Vector3 towardsFirstStep = geometry.CellCenter(layout.SolutionPath[1]) - geometry.CellCenter(layout.Start);
        StartPoint.localRotation = Quaternion.LookRotation(towardsFirstStep);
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
    /// The torches you see: a plate, a stick and a flame that moves a little. They have no colliders, and they are
    /// made after the NavMesh, so they cannot get in the way. The light itself is already baked into the surfaces.
    /// </summary>
    void BuildTorches(List<MazeTorch> torches)
    {
        var parent = new GameObject("Torches").transform;
        parent.SetParent(root, false);

        Mesh cube = GetPrimitiveMesh(PrimitiveType.Cube);
        Mesh sphere = GetPrimitiveMesh(PrimitiveType.Sphere);

        for (int i = 0; i < torches.Count; i++)
        {
            MazeTorch torch = torches[i];
            Quaternion facing = Quaternion.LookRotation(torch.facing);

            var torchObject = new GameObject("Torch " + (i + 1)).transform;
            torchObject.SetParent(parent, false);
            torchObject.localPosition = torch.position;
            torchObject.localRotation = facing;

            // The torch position is a little in front of the wall: the plate sits on the wall behind it
            CreateVisual("Plate", torchObject, cube, torchHolderMaterial, new Vector3(0f, 0f, -0.11f), new Vector3(0.14f, 0.14f, 0.03f));
            CreateVisual("Stick", torchObject, cube, torchHolderMaterial, new Vector3(0f, -0.1f, -0.03f), new Vector3(0.05f, 0.34f, 0.05f));

            Transform flame = CreateVisual("Flame", torchObject, sphere, flameMaterial, new Vector3(0f, 0.14f, -0.03f), new Vector3(0.13f, 0.24f, 0.13f));
            flame.gameObject.AddComponent<TorchFlicker>();
            Tint(flame.GetComponent<MeshRenderer>(), torch.color);
        }
    }

    /// <summary>A glowing disc on the floor of the exit cell.</summary>
    void BuildExitMarker(MazeLayout layout)
    {
        Transform disc = CreateVisual("Exit marker", root, GetPrimitiveMesh(PrimitiveType.Cylinder), flameMaterial,
            geometry.CellCenter(layout.Exit) + Vector3.up * 0.02f, new Vector3(1.8f, 0.01f, 1.8f));
        Tint(disc.GetComponent<MeshRenderer>(), lighting.exitColor);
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
