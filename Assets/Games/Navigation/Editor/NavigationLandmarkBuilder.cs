using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Builds the landmark scenes of the Navigation dungeon (a statue, a door, a cellar corner...) as prefabs, from the
/// props set up by NavigationPropSetup. Every scene is made with the wall at z = 0 and the room in front of it (+z).
/// The data below is the design of each scene. Menu: Tools / Navigation / Build landmark scenes.
/// </summary>
public static class NavigationLandmarkBuilder
{
    const string OutputFolder = NavigationPropSetup.PropsFolder + "/Landmarks";
    const float WallGap = 0.03f;

    /// <summary>One prop in a scene. x is the middle of the prop, z how far its back is from the wall, y the height of its bottom.</summary>
    struct Item
    {
        public string prop;
        public float x, y, z, yaw, scale;
        public bool collider;

        public Item(string prop, float x, float y, float z, float yaw = 0f, float scale = 1f, bool collider = true)
        {
            this.prop = prop;
            this.x = x;
            this.y = y;
            this.z = z;
            this.yaw = yaw;
            this.scale = scale;
            this.collider = collider;
        }
    }

    // z = WallGap puts the back of a prop against the wall. Heights are in metres.
    static readonly Dictionary<string, Item[]> Scenes = new Dictionary<string, Item[]>
    {
        ["Cabinet"] = new[]
        {
            new Item("GothicCabinet_01", 0f, 0f, WallGap),
            new Item("wooden_bucket_01", 1.35f, 0f, 0.15f),
            new Item("wooden_stool_01", -1.2f, 0f, 0.25f, 25f),
        },
        ["MirrorCommode"] = new[]
        {
            new Item("GothicCommode_01", 0f, 0f, WallGap),
            new Item("ornate_mirror_01", 0f, 1.35f, WallGap, 0f, 1.3f, false),
            new Item("wooden_lantern_01", -0.35f, 1.21f, 0.15f, 20f, 1f, false),
        },
        ["CastleDoor"] = new[]
        {
            new Item("large_castle_door", -0.45f, 0f, WallGap, 0f, 0.85f, false),
            new Item("wine_barrel_01", 1.12f, 0f, 0.1f, 40f),
        },
        ["IronGate"] = new[]
        {
            new Item("large_iron_gate", 0f, 0f, WallGap, 0f, 0.7f, false),
            new Item("wooden_bucket_01", -1.2f, 0f, 0.2f, 30f),
            new Item("wooden_crate_01", 1.1f, 0f, 0.2f, -12f),
        },
        ["Statue"] = new[]
        {
            new Item("gothic_statue", 0f, 0f, 0.15f, 0f, 0.85f),
        },
        ["BustTable"] = new[]
        {
            new Item("WoodenTable_03", 0f, 0f, WallGap),
            new Item("marble_bust_01", -0.25f, 0.83f, 0.12f, 12f, 1.4f, false),
            new Item("wooden_lantern_01", 0.4f, 0.83f, 0.15f, -25f, 1f, false),
        },
        ["Cannon"] = new[]
        {
            new Item("cannon_01", 0f, 0f, 0.2f, 90f, 0.85f),
        },
        ["Bookshelf"] = new[]
        {
            new Item("wooden_bookshelf_worn", -0.45f, 0f, WallGap),
            new Item("wooden_crate_02", 0.95f, 0f, 0.1f, -6f),
            new Item("wooden_crate_01", 0.9f, 0.46f, 0.12f, 10f, 1f, false),
        },
        ["Cellar"] = new[]
        {
            new Item("wine_barrel_01", -0.55f, 0f, WallGap, 10f),
            new Item("wine_barrel_01", 0.4f, 0f, WallGap, 80f),
            new Item("wine_barrel_01", -0.05f, 0.87f, 0.1f, 0f, 1f, false),
            new Item("wooden_bucket_01", 1.2f, 0f, 0.3f, 20f),
        },
        ["Armoury"] = new[]
        {
            new Item("antique_estoc", -0.3f, 1.0f, WallGap, 0f, 1f, false),
            new Item("ornate_medieval_mace", 0.2f, 1.35f, WallGap, 0f, 1.4f, false),
            new Item("wooden_axe", 0.6f, 1.15f, WallGap, 0f, 1.3f, false),
            new Item("wine_barrel_01", 1.15f, 0f, 0.1f, 15f),
            new Item("wooden_crate_01", -1.1f, 0f, 0.1f, -10f),
        },
        ["Trophy"] = new[]
        {
            new Item("wooden_crate_02", 0f, 0f, 0.1f),
            new Item("wooden_crate_01", 0.05f, 0.46f, 0.18f, 14f, 1f, false),
            new Item("bull_head", 0.1f, 0.81f, 0.18f, 10f, 1.6f, false),
        },
        ["LadderAndTools"] = new[]
        {
            new Item("wooden_ladder", 0f, 0f, WallGap, 0f, 1.3f),
            new Item("rusted_spade_01", 1.15f, 0.55f, WallGap, 0f, 1f, false),
            new Item("wooden_bucket_01", -1.2f, 0f, 0.2f, 10f),
        },
    };

    [MenuItem("Tools/Navigation/Build landmark scenes")]
    public static void BuildAll()
    {
        Directory.CreateDirectory(OutputFolder);
        foreach (KeyValuePair<string, Item[]> scene in Scenes)
            BuildScene(scene.Key, scene.Value);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Landmark scenes built: " + Scenes.Count);
    }

    /// <summary>The scene prefabs in a fixed order, for the MazeBuilder.</summary>
    public static GameObject[] LoadAll()
    {
        var prefabs = new List<GameObject>();
        foreach (string name in new List<string>(Scenes.Keys))
            prefabs.Add(AssetDatabase.LoadAssetAtPath<GameObject>(OutputFolder + "/" + name + ".prefab"));
        return prefabs.ToArray();
    }

    static void BuildScene(string name, Item[] items)
    {
        var root = new GameObject(name);
        foreach (Item item in items)
            AddItem(root.transform, item);

        PrefabUtility.SaveAsPrefabAsset(root, OutputFolder + "/" + name + ".prefab");
        Object.DestroyImmediate(root);
    }

    static void AddItem(Transform parent, Item item)
    {
        string folder = NavigationPropSetup.PropsFolder + "/" + item.prop;
        var model = AssetDatabase.LoadAssetAtPath<GameObject>(folder + "/" + item.prop + ".fbx");
        var material = AssetDatabase.LoadAssetAtPath<Material>(folder + "/" + item.prop + ".mat");

        // The model keeps its own scale and rotation (from the FBX), so the turn and the size go on a wrapper
        var instance = new GameObject(item.prop);
        instance.transform.SetParent(parent, false);
        instance.transform.localRotation = Quaternion.Euler(0f, item.yaw, 0f);
        instance.transform.localScale = Vector3.one * item.scale;
        PrefabUtility.InstantiatePrefab(model, instance.transform);

        foreach (Renderer modelRenderer in instance.GetComponentsInChildren<Renderer>())
        {
            var materials = new Material[modelRenderer.sharedMaterials.Length];
            for (int i = 0; i < materials.Length; i++)
                materials[i] = material;
            modelRenderer.sharedMaterials = materials;
        }

        // Move it so that its bottom, back and middle are where the design says
        instance.transform.localPosition = Vector3.zero;
        Bounds bounds = WorldBounds(instance);
        instance.transform.position += new Vector3(item.x - bounds.center.x, item.y - bounds.min.y, item.z - bounds.min.z);

        if (!item.collider)
            return;

        // The box is a separate object that is not rotated, so it fits the prop whatever way the prop is turned
        bounds = WorldBounds(instance);
        var collider = new GameObject(item.prop + " collider");
        collider.transform.SetParent(parent, false);
        collider.transform.position = bounds.center;
        collider.AddComponent<BoxCollider>().size = bounds.size;
    }

    static Bounds WorldBounds(GameObject instance)
    {
        Renderer[] renderers = instance.GetComponentsInChildren<Renderer>();
        Bounds bounds = renderers[0].bounds;
        foreach (Renderer modelRenderer in renderers)
            bounds.Encapsulate(modelRenderer.bounds);
        return bounds;
    }
}
