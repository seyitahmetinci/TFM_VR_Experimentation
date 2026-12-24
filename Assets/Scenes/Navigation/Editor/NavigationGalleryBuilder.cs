using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Builds the landmark scenes of the Navigation gallery. Pictures: a framed painting (public domain, Met Open Access)
/// with a picture light, alone on the wall. Furniture: things you find in a gallery, real size: sculptures and vases on plinths,
/// benches, a grandfather clock. Every scene is made with the wall at z = 0 and the room in front of it (+z).
/// Menu: Tools / Navigation / Build gallery landmarks.
/// </summary>
public static class NavigationGalleryBuilder
{
    const string Folder = "Assets/Scenes/Navigation/Environment/Gallery";
    const string PropsFolder = "Assets/Scenes/Navigation/Props/";
    const string OutputFolder = Folder + "/Landmarks";
    const float MaxPaintingWidth = 1.5f;
    const float MaxPaintingHeight = 1.3f;
    const float FrameWidth = 0.07f;
    const float FrameDepth = 0.05f;

    /// <summary>
    /// A piece of furniture or a sculpture. y is the height of its bottom, z how far its back is from the wall (or its
    /// middle, with centerZ), x its middle. A plinth is made from code, with the size given in plinthSize.
    /// </summary>
    struct Item
    {
        public string model;
        public float x, y, z, yaw, scale;
        public bool solid, centerZ;
        public Vector3 plinthSize;

        public Item(string model, float x, float y, float z, float yaw = 0f, bool solid = true, float scale = 1f, bool centerZ = false)
        {
            this.model = model;
            this.x = x;
            this.y = y;
            this.z = z;
            this.yaw = yaw;
            this.solid = solid;
            this.scale = scale;
            this.centerZ = centerZ;
            plinthSize = Vector3.zero;
        }

        /// <summary>A stone plinth: its middle at x, its back z from the wall, the size given as width, depth and height.</summary>
        public static Item MakePlinth(float x, float z, float width, float depth, float height)
        {
            var plinth = new Item(Plinth, x, 0f, z);
            plinth.plinthSize = new Vector3(width, height, depth);
            return plinth;
        }

        /// <summary>A sculpture that stands in the middle of a plinth, on its top.</summary>
        public static Item OnPlinth(string model, float plinthX, float plinthZ, float plinthDepth, float plinthHeight, float yaw, float scale)
        {
            return new Item(model, plinthX, plinthHeight, plinthZ + plinthDepth / 2f, yaw, false, scale, true);
        }
    }

    /// <summary>The paintings, each on the wall at this height (the middle of the picture), in a fixed order.</summary>
    static readonly string[] Paintings =
    {
        "WheatField", "WaterPitcher", "GreatWave", "Delaware", "DanceClass", "LaBerceuse",
        "Irises", "MadameX", "Harvesters", "Toledo", "Aristotle", "MoonWatchers", "Charpentier", "SpanishSinger",
        "HorseFair", "PiazzaSanMarco", "CardPlayers", "SoapBubbles", "WomanWithParrot", "ThirdClass", "DeathOfSocrates",
        "StrawHat", "Manrique", "Merrymakers", "Primavesi", "FortuneTeller", "Boating", "Haystacks", "BySeashore",
        "RuisdaelWheat", "CircusSideshow", "MerryCompany", "Whalers", "JuanDePareja",
        "JoanOfArc", "YoungMan", "LoveSong", "Musicians", "MadameCezanne", "StillLifeApples", "Hagar", "JudgmentOfParis",
        "Lavoisier", "DegasVase", "VanUffel", "Coignet", "BrokenEggs", "Wedigh", "Farren", "VenusCupid", "YoungLady",
        "Merienda", "OedipusSphinx", "Sabine", "RembrandtSelf", "Coussmaker", "Rubens", "VenusAdonis", "Englishman", "VermeerStudy",
    };

    const float PaintingHeight = 1.6f;

    /// <summary>The name that makes a plinth instead of a model.</summary>
    const string Plinth = "plinth";

    static readonly Dictionary<string, Item[]> Furniture = new Dictionary<string, Item[]>
    {
        ["Bust"] = new[]
        {
            Item.MakePlinth(0f, 0.2f, 0.46f, 0.46f, 1.0f),
            Item.OnPlinth("marble_bust_01", 0f, 0.2f, 0.46f, 1.0f, 0f, 1f),
        },
        ["Horse"] = new[]
        {
            Item.MakePlinth(0f, 0.2f, 0.6f, 0.6f, 0.85f),
            Item.OnPlinth("horse_statue_01", 0f, 0.2f, 0.6f, 0.85f, -50f, 3.6f),
        },
        // A big figure on a low platform
        ["Queen"] = new[]
        {
            Item.MakePlinth(0f, 0.15f, 1.3f, 1.2f, 0.2f),
            Item.OnPlinth("gothic_statue", 0f, 0.15f, 1.2f, 0.2f, 0f, 0.8f),
        },
        ["Whale"] = new[]
        {
            Item.MakePlinth(0f, 0.2f, 1.1f, 0.9f, 0.55f),
            Item.OnPlinth("bronze_whale_statue", 0f, 0.2f, 0.9f, 0.55f, 90f, 1f),
        },
        ["Shark"] = new[]
        {
            Item.MakePlinth(0f, 0.2f, 1.3f, 0.5f, 0.7f),
            Item.OnPlinth("bronze_shark_statue", 0f, 0.2f, 0.5f, 0.7f, 90f, 1.6f),
        },
        ["Ray"] = new[]
        {
            Item.MakePlinth(0f, 0.2f, 1.2f, 0.9f, 0.7f),
            Item.OnPlinth("bronze_ray_statue", 0f, 0.2f, 0.9f, 0.7f, 0f, 1.6f),
        },
        ["BlueVase"] = new[]
        {
            Item.MakePlinth(0f, 0.2f, 0.42f, 0.42f, 0.9f),
            Item.OnPlinth("antique_ceramic_vase_01", 0f, 0.2f, 0.42f, 0.9f, 0f, 1.5f),
        },
        ["WhiteVase"] = new[]
        {
            Item.MakePlinth(0f, 0.2f, 0.42f, 0.42f, 0.9f),
            Item.OnPlinth("ceramic_vase_01", 0f, 0.2f, 0.42f, 0.9f, 0f, 1.6f),
        },
        // Two benches, as in any museum
        ["Benches"] = new[]
        {
            new Item("Ottoman_01", -0.6f, 0f, 0.35f, 4f),
            new Item("Ottoman_01", 0.6f, 0f, 0.35f, -4f),
        },
        ["Clock"] = new[]
        {
            new Item("vintage_grandfather_clock_01", 0f, 0f, 0.06f),
        },
    };

    [MenuItem("Tools/Navigation/Build gallery landmarks")]
    public static void BuildAll()
    {
        Directory.CreateDirectory(OutputFolder);
        foreach (string painting in Paintings)
            BuildPicture(painting);
        foreach (KeyValuePair<string, Item[]> piece in Furniture)
            BuildFurniture(piece.Key, piece.Value);

        AssetDatabase.SaveAssets();
        Debug.Log("Gallery landmarks built: " + Paintings.Length + " pictures, " + Furniture.Count + " furniture scenes");
    }

    /// <summary>The picture scenes in a fixed order, for the MazeBuilder.</summary>
    public static GameObject[] LoadPictures()
    {
        var prefabs = new List<GameObject>();
        foreach (string painting in Paintings)
            prefabs.Add(AssetDatabase.LoadAssetAtPath<GameObject>(OutputFolder + "/Painting_" + painting + ".prefab"));
        return prefabs.ToArray();
    }

    /// <summary>A small warm plate for the wall lamps. It is not lit by the maze: the lamp is always its own colour.</summary>
    public static Material LoadLampPlate()
    {
        string path = Folder + "/Materials/LampPlate.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            material.SetColor("_BaseColor", new Color(0.52f, 0.40f, 0.20f));
            AssetDatabase.CreateAsset(material, path);
        }

        return material;
    }

    /// <summary>The furniture scenes in a fixed order, for the MazeBuilder.</summary>
    public static GameObject[] LoadFurniture()
    {
        var prefabs = new List<GameObject>();
        foreach (string name in Furniture.Keys)
            prefabs.Add(AssetDatabase.LoadAssetAtPath<GameObject>(OutputFolder + "/Furniture_" + name + ".prefab"));
        return prefabs.ToArray();
    }

    static void BuildPicture(string painting)
    {
        EnsurePaintingMaterial(painting);
        var root = new GameObject("Painting_" + painting);
        AddPainting(root.transform, painting, PaintingHeight);
        PrefabUtility.SaveAsPrefabAsset(root, OutputFolder + "/Painting_" + painting + ".prefab");
        Object.DestroyImmediate(root);
    }

    static void BuildFurniture(string name, Item[] items)
    {
        var root = new GameObject("Furniture_" + name);
        foreach (Item item in items)
            AddItem(root.transform, item);
        PrefabUtility.SaveAsPrefabAsset(root, OutputFolder + "/Furniture_" + name + ".prefab");
        Object.DestroyImmediate(root);
    }

    /// <summary>The picture must keep its shape (no power-of-two stretching) and has its own material.</summary>
    static void EnsurePaintingMaterial(string painting)
    {
        string texturePath = Folder + "/Paintings/" + painting + ".jpg";
        var importer = (TextureImporter)AssetImporter.GetAtPath(texturePath);
        if (importer.npotScale != TextureImporterNPOTScale.None || importer.maxTextureSize != 2048)
        {
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = 2048;
            importer.SaveAndReimport();
        }

        string path = Folder + "/Materials/Painting_" + painting + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Navigation/BakedProp"));
            AssetDatabase.CreateAsset(material, path);
        }

        material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath));
        material.SetTexture("_ArmMap", AssetDatabase.LoadAssetAtPath<Texture2D>(Folder + "/Flat_arm.png"));
        EditorUtility.SetDirty(material);
    }

    static void AddPainting(Transform parent, string painting, float centerHeight)
    {
        var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(Folder + "/Paintings/" + painting + ".jpg");
        float aspect = (float)texture.width / texture.height;
        float width = MaxPaintingWidth;
        float height = width / aspect;
        if (height > MaxPaintingHeight)
        {
            height = MaxPaintingHeight;
            width = height * aspect;
        }

        Material frame = PartMaterial(FrameMaterialName, new Color(0.20f, 0.11f, 0.05f), 0.55f);
        float middleY = centerHeight;
        float halfW = width / 2f + FrameWidth / 2f;
        float halfH = height / 2f + FrameWidth / 2f;

        // Four bars round the picture
        Box(parent, "Frame top", frame, new Vector3(0f, middleY + halfH, FrameDepth / 2f), new Vector3(width + 2f * FrameWidth, FrameWidth, FrameDepth));
        Box(parent, "Frame bottom", frame, new Vector3(0f, middleY - halfH, FrameDepth / 2f), new Vector3(width + 2f * FrameWidth, FrameWidth, FrameDepth));
        Box(parent, "Frame left", frame, new Vector3(-halfW, middleY, FrameDepth / 2f), new Vector3(FrameWidth, height, FrameDepth));
        Box(parent, "Frame right", frame, new Vector3(halfW, middleY, FrameDepth / 2f), new Vector3(FrameWidth, height, FrameDepth));

        // The picture sits a little behind the frame; the quad faces +z (the room)
        var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name = "Picture";
        quad.transform.SetParent(parent, false);
        quad.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        quad.transform.localScale = new Vector3(width, height, 1f);
        quad.transform.localPosition = new Vector3(0f, middleY, FrameDepth * 0.6f);
        Object.DestroyImmediate(quad.GetComponent<Collider>());
        quad.GetComponent<Renderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(Folder + "/Materials/Painting_" + painting + ".mat");

        AddPictureLight(parent, middleY + height / 2f + FrameWidth, width);
    }

    /// <summary>A brass bar over the frame on a short arm, with a warm strip under it: it is what lights the painting.</summary>
    static void AddPictureLight(Transform parent, float frameTop, float paintingWidth)
    {
        Material brass = PartMaterial("Brass", new Color(0.55f, 0.40f, 0.17f), 0.35f);
        Material glow = PartMaterial("PictureLightGlow", new Color(1f, 0.93f, 0.78f), 0.8f);
        glow.SetColor("_EmissionColor", new Color(1.3f, 1.05f, 0.7f));

        float barWidth = Mathf.Min(0.6f, paintingWidth * 0.5f);
        float y = frameTop + 0.14f;
        Box(parent, "Light arm", brass, new Vector3(0f, y, 0.055f), new Vector3(0.025f, 0.025f, 0.11f));
        Box(parent, "Light bar", brass, new Vector3(0f, y, 0.115f), new Vector3(barWidth, 0.035f, 0.05f));
        Box(parent, "Light glow", glow, new Vector3(0f, y - 0.022f, 0.115f), new Vector3(barWidth - 0.04f, 0.008f, 0.035f));
    }

    static void AddItem(Transform parent, Item item)
    {
        // A wrapper takes the turn, because the model keeps its own rotation (from the FBX)
        var instance = new GameObject(item.model);
        instance.transform.SetParent(parent, false);
        instance.transform.localRotation = Quaternion.Euler(0f, item.yaw, 0f);

        if (item.model == Plinth)
        {
            // A stone plinth: a base, a shaft and a cap
            Material stone = PartMaterial("Plinth", new Color(0.72f, 0.68f, 0.62f), 0.7f);
            float width = item.plinthSize.x, height = item.plinthSize.y, depth = item.plinthSize.z;
            Box(instance.transform, "Base", stone, new Vector3(0f, 0.05f, 0f), new Vector3(width, 0.1f, depth));
            Box(instance.transform, "Shaft", stone, new Vector3(0f, 0.1f + (height - 0.16f) / 2f, 0f), new Vector3(width * 0.84f, height - 0.16f, depth * 0.84f));
            Box(instance.transform, "Cap", stone, new Vector3(0f, height - 0.03f, 0f), new Vector3(width, 0.06f, depth));
        }
        else
        {
            string folder = PropsFolder + item.model;
            var model = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(folder + "/" + item.model + ".fbx"), instance.transform);
            // The model file brings its own scale (units), so the size is multiplied, not replaced
            model.transform.localScale *= item.scale;
            Material material = ModelMaterial(item.model);
            foreach (Renderer modelRenderer in model.GetComponentsInChildren<Renderer>())
            {
                var materials = new Material[modelRenderer.sharedMaterials.Length];
                for (int i = 0; i < materials.Length; i++)
                    materials[i] = material;
                modelRenderer.sharedMaterials = materials;
            }
        }

        // Move it so that its bottom, back and middle are where the design says
        instance.transform.localPosition = Vector3.zero;
        Bounds bounds = WorldBounds(instance);
        float back = item.centerZ ? bounds.center.z : bounds.min.z;
        instance.transform.position += new Vector3(item.x - bounds.center.x, item.y - bounds.min.y, item.z - back);

        if (!item.solid)
            return;

        // The box is a separate object that is not rotated, so it fits whatever way the piece is turned
        bounds = WorldBounds(instance);
        var collider = new GameObject(item.model + " collider");
        collider.transform.SetParent(parent, false);
        collider.transform.position = bounds.center;
        collider.AddComponent<BoxCollider>().size = bounds.size;
    }

    const string FrameMaterialName = "Frame";

    /// <summary>
    /// The material of a Poly Haven model: its own colour, normal and ARM maps with the baked-light shader. The model's own
    /// materials are not used, and the normal map is set up as one. Made once.
    /// </summary>
    static Material ModelMaterial(string model)
    {
        string folder = PropsFolder + model + "/" + model;
        SetTextureType(folder + "_nor.jpg", true);
        SetTextureType(folder + "_arm.jpg", false);

        var importer = (ModelImporter)AssetImporter.GetAtPath(folder + ".fbx");
        if (importer.materialImportMode != ModelImporterMaterialImportMode.None)
        {
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.SaveAndReimport();
        }

        string path = folder + "_baked.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Navigation/BakedProp"));
            AssetDatabase.CreateAsset(material, path);
        }

        material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(folder + "_diff.jpg"));
        material.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(folder + "_nor.jpg"));
        material.SetTexture("_ArmMap", AssetDatabase.LoadAssetAtPath<Texture2D>(folder + "_arm.jpg"));
        EditorUtility.SetDirty(material);
        return material;
    }

    static void SetTextureType(string path, bool normalMap)
    {
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        bool changed = false;
        if (normalMap && importer.textureType != TextureImporterType.NormalMap)
        {
            importer.textureType = TextureImporterType.NormalMap;
            changed = true;
        }
        else if (!normalMap && importer.sRGBTexture)
        {
            importer.sRGBTexture = false;
            changed = true;
        }

        if (changed)
            importer.SaveAndReimport();
    }

    /// <summary>A material for a part of a scene, made once. Colour and roughness come from here, the light from the maze.</summary>
    static Material PartMaterial(string name, Color color, float roughness)
    {
        string path = Folder + "/Materials/" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Navigation/BakedProp"));
            AssetDatabase.CreateAsset(material, path);
        }

        material.SetColor("_BaseColor", color);
        material.SetTexture("_ArmMap", AssetDatabase.LoadAssetAtPath<Texture2D>(Folder + "/Flat_arm.png"));
        EditorUtility.SetDirty(material);
        return material;
    }

    static Transform Box(Transform parent, string name, Material material, Vector3 position, Vector3 size)
    {
        var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = name;
        box.transform.SetParent(parent, false);
        box.transform.localPosition = position;
        box.transform.localScale = size;
        Object.DestroyImmediate(box.GetComponent<Collider>());
        box.GetComponent<Renderer>().sharedMaterial = material;
        return box.transform;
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
