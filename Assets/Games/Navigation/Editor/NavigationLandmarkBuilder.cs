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

    /// <summary>The name that makes a stone block (a plinth for a statue) instead of a model. Its size is in <see cref="Item.size"/>.</summary>
    const string Plinth = "plinth";

    /// <summary>One prop in a scene. x is the middle of the prop, z how far its back is from the wall, y the height of its bottom.</summary>
    struct Item
    {
        public string prop;
        public float x, y, z, yaw, scale;
        public Vector3 size;

        public Item(string prop, float x, float y, float z, float yaw = 0f, float scale = 1f)
        {
            this.prop = prop;
            this.x = x;
            this.y = y;
            this.z = z;
            this.yaw = yaw;
            this.scale = scale;
            size = Vector3.one;
        }

        public static Item Block(float x, float z, float width, float height, float depth)
        {
            var item = new Item(Plinth, x, 0f, z);
            item.size = new Vector3(width, height, depth);
            return item;
        }
    }

    // z = WallGap puts the back of a prop against the wall. Heights are in metres. A scene stays within 1.5 m to each
    // side and about 1.2 m from the wall, and below 2.6 m, so the corridors stay open and nothing shows over the hedge walls.
    static readonly Dictionary<string, Item[]> Scenes = new Dictionary<string, Item[]>
    {
        ["Bench"] = new[]
        {
            new Item("painted_wooden_bench", 0f, 0f, WallGap, 0f, 1.3f),
            new Item("planter_box_01", -1.2f, 0f, 0.1f),
            new Item("fern_02", -1.2f, 0.2f, 0.25f, 0f, 0.3f),
            new Item("potted_plant_04", 1.1f, 0f, 0.2f, 0f, 2f),
        },
        ["StatueOnPlinth"] = new[]
        {
            Item.Block(0f, 0.2f, 0.8f, 0.55f, 0.8f),
            new Item("gothic_statue", 0f, 0.55f, 0.15f, 0f, 0.8f),
            new Item("fern_02", -1f, 0f, 0.2f, 0f, 0.6f),
            new Item("fern_02", 1f, 0f, 0.3f, 140f, 0.6f),
        },
        ["BustOnPlinth"] = new[]
        {
            Item.Block(0f, 0.15f, 0.5f, 1.0f, 0.5f),
            new Item("marble_bust_01", 0f, 1.0f, 0.15f, 0f, 1.6f),
            new Item("shrub_03", -1.05f, 0f, 0.2f, 0f, 1.3f),
            new Item("shrub_03", 1.05f, 0f, 0.2f, 90f, 1.3f),
        },
        ["Gnome"] = new[]
        {
            new Item("garden_gnome", 0f, 0f, 0.4f, 15f, 1.8f),
            new Item("rock_09", -0.9f, 0f, 0.15f, 0f, 8f),
            new Item("fern_02", 0.9f, 0f, 0.2f, 0f, 0.6f),
            new Item("shrub_03", 1.15f, 0f, 0.6f, 60f, 1.3f),
        },
        ["CatStatue"] = new[]
        {
            Item.Block(0f, 0.2f, 0.6f, 0.45f, 0.6f),
            new Item("concrete_cat_statue", 0f, 0.45f, 0.2f, 0f, 2.4f),
            new Item("shrub_03", -1.05f, 0f, 0.3f, 30f, 1.3f),
        },
        ["Campfire"] = new[]
        {
            new Item("painted_wooden_bench", 0f, 0f, WallGap, 0f, 1.3f),
            new Item("stone_fire_pit", 0f, 0f, 1.0f, 0f, 0.8f),
            new Item("wooden_bucket_01", 1.2f, 0f, 0.3f, 15f),
        },
        ["GardenersCorner"] = new[]
        {
            new Item("wooden_ladder", -0.4f, 0f, WallGap, 0f, 1.2f),
            new Item("rusted_spade_01", 0.5f, 0.5f, WallGap),
            new Item("watering_can_metal_01", 0.9f, 0f, 0.25f, -30f, 1.6f),
            new Item("wooden_bucket_01", 1.3f, 0f, 0.2f, 10f),
        },
        ["Barrels"] = new[]
        {
            new Item("wine_barrel_01", -0.5f, 0f, WallGap, 10f),
            new Item("wine_barrel_01", 0.4f, 0f, WallGap, 80f),
            new Item("wooden_crate_02", 1.0f, 0f, 0.5f, 20f),
            new Item("fern_02", -1.2f, 0f, 0.3f, 0f, 0.6f),
        },
        ["WildRocks"] = new[]
        {
            new Item("rock_07", -0.2f, 0f, 0.1f, 25f, 4.5f),
            new Item("rock_09", 0.9f, 0f, 0.5f, 0f, 9f),
            new Item("fern_02", -1.05f, 0f, 0.5f, 50f, 0.6f),
            new Item("shrub_03", 1.3f, 0f, 0.15f, 0f, 1.3f),
        },
        ["IronGate"] = new[]
        {
            new Item("large_iron_gate", 0f, 0f, WallGap, 0f, 0.7f),
            new Item("shrub_03", -1.3f, 0f, 0.3f, 0f, 1.3f),
            new Item("shrub_03", 1.3f, 0f, 0.3f, 100f, 1.3f),
        },
        ["Planters"] = new[]
        {
            new Item("planter_box_01", -0.6f, 0f, WallGap),
            new Item("fern_02", -0.6f, 0.2f, 0.15f, 0f, 0.3f),
            new Item("planter_box_01", 0.6f, 0f, WallGap),
            new Item("fern_02", 0.6f, 0.2f, 0.15f, 90f, 0.3f),
            new Item("potted_plant_04", 1.3f, 0f, 0.3f, 0f, 2f),
            new Item("wooden_stool_01", -1.3f, 0f, 0.35f, 10f),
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
        // A wrapper takes the turn and the size, because the model keeps its own scale and rotation (from the FBX)
        var instance = new GameObject(item.prop);
        instance.transform.SetParent(parent, false);
        instance.transform.localRotation = Quaternion.Euler(0f, item.yaw, 0f);
        instance.transform.localScale = Vector3.one * item.scale;

        Material material;
        if (item.prop == Plinth)
        {
            material = PlinthMaterial();
            var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.transform.SetParent(instance.transform, false);
            block.transform.localScale = item.size;
            block.transform.localPosition = Vector3.up * item.size.y / 2f;
            Object.DestroyImmediate(block.GetComponent<Collider>());
            block.GetComponent<Renderer>().sharedMaterial = material;
        }
        else
        {
            string folder = NavigationPropSetup.PropsFolder + "/" + item.prop;
            material = AssetDatabase.LoadAssetAtPath<Material>(folder + "/" + item.prop + ".mat");
            PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(folder + "/" + item.prop + ".fbx"), instance.transform);
        }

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

        if (!NeedsCollider(item))
            return;

        // The box is a separate object that is not rotated, so it fits the prop whatever way the prop is turned
        bounds = WorldBounds(instance);
        var collider = new GameObject(item.prop + " collider");
        collider.transform.SetParent(parent, false);
        collider.transform.position = bounds.center;
        collider.AddComponent<BoxCollider>().size = bounds.size;
    }

    /// <summary>Plants and things that hang on the wall do not stop anyone: you walk through the leaves, and a box round them would be an invisible wall.</summary>
    static bool NeedsCollider(Item item)
    {
        bool plant = item.prop.StartsWith("fern") || item.prop.StartsWith("shrub");
        return !plant && item.y < 0.3f;
    }

    static Material PlinthMaterial()
    {
        const string path = OutputFolder + "/Plinth.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            // The stone of the walls, with the texture repeated more often, because a block is small
            material = new Material(AssetDatabase.LoadAssetAtPath<Material>(NavigationPropSetup.EnvironmentFolder + "/mossy_stone_wall/mossy_stone_wall.mat"));
            material.SetTextureScale("_BaseMap", new Vector2(0.35f, 0.35f));
            AssetDatabase.CreateAsset(material, path);
        }
        return material;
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
