using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Sets up the props of the Navigation dungeon (models from Poly Haven, CC0): import settings for the models and
/// textures, and one material per prop that uses the Navigation/BakedProp shader. Safe to run again.
/// Menu: Tools / Navigation / Set up props.
/// </summary>
public static class NavigationPropSetup
{
    public const string PropsFolder = "Assets/Games/Navigation/Props";

    [MenuItem("Tools/Navigation/Set up props")]
    public static void SetUp()
    {
        Shader shader = Shader.Find("Navigation/BakedProp");
        if (shader == null)
        {
            Debug.LogError("Shader Navigation/BakedProp not found.");
            return;
        }

        int count = 0;
        foreach (string folder in AssetDatabase.GetSubFolders(PropsFolder))
        {
            string id = Path.GetFileName(folder);
            SetUpTextures(folder, id);
            SetUpModel(folder, id);
            SetUpMaterial(folder, id, shader);
            count++;
        }

        AssetDatabase.SaveAssets();
        Debug.Log("Navigation props set up: " + count);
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

    static void SetUpTextures(string folder, string id)
    {
        ConfigureTexture(FindFile(folder, id, "_diff"), true, TextureImporterType.Default);
        ConfigureTexture(FindFile(folder, id, "_nor"), false, TextureImporterType.NormalMap);
        ConfigureTexture(FindFile(folder, id, "_arm"), false, TextureImporterType.Default);
    }

    static void ConfigureTexture(string path, bool color, TextureImporterType type)
    {
        if (path == null)
            return;

        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = type;
        if (type == TextureImporterType.Default)
            importer.sRGBTexture = color;
        importer.mipmapEnabled = true;
        importer.anisoLevel = 4;
        importer.maxTextureSize = 1024;
        importer.SaveAndReimport();
    }

    static void SetUpModel(string folder, string id)
    {
        string path = folder + "/" + id + ".fbx";
        var importer = (ModelImporter)AssetImporter.GetAtPath(path);
        importer.materialImportMode = ModelImporterMaterialImportMode.None;
        importer.importTangents = ModelImporterTangents.CalculateMikk;
        importer.importNormals = ModelImporterNormals.Import;
        importer.isReadable = false;
        importer.importCameras = false;
        importer.importLights = false;
        importer.SaveAndReimport();
    }

    static void SetUpMaterial(string folder, string id, Shader shader)
    {
        string path = folder + "/" + id + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(shader) { name = id };
            AssetDatabase.CreateAsset(material, path);
        }

        material.shader = shader;
        material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(FindFile(folder, id, "_diff")));
        material.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(FindFile(folder, id, "_nor")));
        material.SetTexture("_ArmMap", AssetDatabase.LoadAssetAtPath<Texture2D>(FindFile(folder, id, "_arm")));
        EditorUtility.SetDirty(material);
    }
}
