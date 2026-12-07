using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Base for scenery that is built from code when the scene loads (and shown in the editor too).
/// Nothing built here is saved into the scene, and nothing has a collider, so scenery cannot
/// change movement, falls or times.
/// </summary>
[ExecuteAlways]
public abstract class GeneratedScenery : MonoBehaviour
{
    private readonly List<Object> built = new List<Object>();

    private void OnEnable() => Build();

    private void OnDisable() => Clear();

    protected abstract void Build();

    /// <summary>Destroys this object together with the scenery.</summary>
    protected void Keep(Object item) => built.Add(item);

    protected void AddPart(string partName, Mesh mesh, Material[] materials, bool receiveShadows = false)
    {
        var part = new GameObject(partName) { hideFlags = HideFlags.DontSave };
        part.transform.SetParent(transform, false);
        part.AddComponent<MeshFilter>().sharedMesh = mesh;

        var meshRenderer = part.AddComponent<MeshRenderer>();
        meshRenderer.sharedMaterials = materials;
        // Casting shadows would cost frame time and darken the course the participant has to judge
        meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
        meshRenderer.receiveShadows = receiveShadows;

        Keep(part);
        Keep(mesh);
    }

    protected static float Range(System.Random random, float min, float max) =>
        min + (float)random.NextDouble() * (max - min);

    private void Clear()
    {
        foreach (var item in built)
        {
            if (item == null) continue;
            if (Application.isPlaying) Destroy(item);
            else DestroyImmediate(item);
        }

        built.Clear();
    }
}
