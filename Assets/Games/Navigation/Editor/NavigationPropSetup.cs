using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Sets up the models and textures of the Navigation garden (from Poly Haven, CC0): import settings, the texture maps
/// in the form the URP Lit shader reads, and one URP Lit material per model or surface. Safe to run again.
/// A folder holds [name].fbx (optional) and the maps [name]_diff, [name]_nor, [name]_arm (red = occlusion, green = roughness,
/// blue = metal) and [name]_alpha (optional, for leaves). Menu: Tools / Navigation / Set up props.
/// </summary>
public static class NavigationPropSetup
{
    public const string PropsFolder = "Assets/Games/Navigation/Props";
    public const string EnvironmentFolder = "Assets/Games/Navigation/Environment";

    [MenuItem("Tools/Navigation/Set up props")]
    public static void SetUp()
    {
        Shader lit = Shader.Find("Universal Render Pipeline/Lit");
        int count = 0;
        foreach (string root in new[] { PropsFolder, EnvironmentFolder })
        {
            foreach (string folder in AssetDatabase.GetSubFolders(root))
            {
                if (Path.GetFileName(folder) == "Landmarks")
                    continue;

                SetUpFolder(folder, Path.GetFileName(folder), lit);
                count++;
            }
        }

        AssetDatabase.SaveAssets();
        Debug.Log("Navigation props set up: " + count);
    }

    static void SetUpFolder(string folder, string id, Shader lit)
    {
        string diff = FindFile(folder, id, "_diff");
        string nor = FindFile(folder, id, "_nor");
        string arm = FindFile(folder, id, "_arm");
        string alpha = FindFile(folder, id, "_alpha");
        if (diff == null)
            return;

        // The maps the Lit shader wants: metal in red and smoothness in alpha, occlusion in green, and colour with the leaf cut-out in alpha
        string metalSmooth = arm == null ? null : MakeMetalSmoothnessMap(arm, folder + "/" + id + "_mas.png");
        string occlusion = arm == null ? null : MakeOcclusionMap(arm, folder + "/" + id + "_occ.png");
        string baseMap = alpha == null ? diff : MakeColorWithAlpha(diff, alpha, folder + "/" + id + "_base.png");

        ConfigureTexture(baseMap, true, TextureImporterType.Default);
        ConfigureTexture(nor, false, TextureImporterType.NormalMap);
        ConfigureTexture(metalSmooth, false, TextureImporterType.Default);
        ConfigureTexture(occlusion, false, TextureImporterType.Default);

        string model = folder + "/" + id + ".fbx";
        if (File.Exists(model))
            SetUpModel(model);

        SetUpMaterial(folder + "/" + id + ".mat", lit, baseMap, nor, metalSmooth, occlusion, alpha != null);
    }

    static string FindFile(string folder, string id, string suffix)
    {
        foreach (string extension in new[] { ".jpg", ".png" })
        {
            string path = folder + "/" + id + suffix + extension;
            if (File.Exists(path))
                return path;
        }
        return null;
    }

    static Texture2D Load(string path)
    {
        var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false, true);
        texture.LoadImage(File.ReadAllBytes(path));
        return texture;
    }

    static string MakeMetalSmoothnessMap(string armPath, string outputPath)
    {
        Texture2D arm = Load(armPath);
        Color[] pixels = arm.GetPixels();
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = new Color(pixels[i].b, pixels[i].b, pixels[i].b, 1f - pixels[i].g);
        return Save(pixels, arm.width, arm.height, outputPath);
    }

    static string MakeOcclusionMap(string armPath, string outputPath)
    {
        Texture2D arm = Load(armPath);
        Color[] pixels = arm.GetPixels();
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = new Color(pixels[i].r, pixels[i].r, pixels[i].r, 1f);
        return Save(pixels, arm.width, arm.height, outputPath);
    }

    static string MakeColorWithAlpha(string diffPath, string alphaPath, string outputPath)
    {
        Texture2D diff = Load(diffPath);
        Texture2D alpha = Load(alphaPath);
        Color[] pixels = diff.GetPixels();
        for (int i = 0; i < pixels.Length; i++)
        {
            float u = (i % diff.width + 0.5f) / diff.width;
            float v = (i / diff.width + 0.5f) / diff.height;
            pixels[i].a = alpha.GetPixelBilinear(u, v).r;
        }
        return Save(pixels, diff.width, diff.height, outputPath);
    }

    static string Save(Color[] pixels, int width, int height, string path)
    {
        var texture = new Texture2D(width, height, TextureFormat.RGBA32, false, true);
        texture.SetPixels(pixels);
        File.WriteAllBytes(path, texture.EncodeToPNG());
        AssetDatabase.ImportAsset(path);
        return path;
    }

    static void ConfigureTexture(string path, bool color, TextureImporterType type)
    {
        if (path == null)
            return;

        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = type;
        if (type == TextureImporterType.Default)
            importer.sRGBTexture = color;
        importer.alphaSource = TextureImporterAlphaSource.FromInput;
        importer.alphaIsTransparency = color;
        importer.mipmapEnabled = true;
        importer.anisoLevel = 4;
        importer.maxTextureSize = 1024;
        importer.SaveAndReimport();
    }

    static void SetUpModel(string path)
    {
        var importer = (ModelImporter)AssetImporter.GetAtPath(path);
        importer.materialImportMode = ModelImporterMaterialImportMode.None;
        importer.importTangents = ModelImporterTangents.CalculateMikk;
        importer.importNormals = ModelImporterNormals.Import;
        importer.isReadable = false;
        importer.importCameras = false;
        importer.importLights = false;
        importer.SaveAndReimport();
    }

    static void SetUpMaterial(string path, Shader lit, string baseMap, string nor, string metalSmooth, string occlusion, bool cutOut)
    {
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(lit);
            AssetDatabase.CreateAsset(material, path);
        }

        material.shader = lit;
        material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(baseMap));
        if (nor != null)
        {
            material.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(nor));
            material.EnableKeyword("_NORMALMAP");
        }
        if (metalSmooth != null)
        {
            material.SetTexture("_MetallicGlossMap", AssetDatabase.LoadAssetAtPath<Texture2D>(metalSmooth));
            material.SetFloat("_Metallic", 1f);
            material.SetFloat("_Smoothness", 0.6f);
            material.EnableKeyword("_METALLICSPECGLOSSMAP");
        }
        if (occlusion != null)
        {
            material.SetTexture("_OcclusionMap", AssetDatabase.LoadAssetAtPath<Texture2D>(occlusion));
            material.EnableKeyword("_OCCLUSIONMAP");
        }
        if (cutOut)
        {
            // Leaves: the transparent parts are cut away and both sides are drawn
            material.SetFloat("_AlphaClip", 1f);
            material.SetFloat("_Cutoff", 0.5f);
            material.SetFloat("_Cull", 0f);
            material.EnableKeyword("_ALPHATEST_ON");
            material.renderQueue = 2450;
            material.SetOverrideTag("RenderType", "TransparentCutout");
        }

        EditorUtility.SetDirty(material);
    }
}
