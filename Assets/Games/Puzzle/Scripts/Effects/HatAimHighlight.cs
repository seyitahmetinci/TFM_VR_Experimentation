using System.Collections.Generic;
using UnityEngine;

// Makes the hat the Desktop player is aiming at (and could pick up) a little brighter, with a soft pulse,
// so it is clear it can be taken. Only the look changes: it decides nothing and writes nothing to the log.
// Both Desktop grabbers use it: call Update every frame with the hat in front (or null), and Clear when switched off.
//
// Each material of the hat keeps its own colour: its base colour is brightened and slightly whitened through a
// MaterialPropertyBlock, so no material asset is touched and removing the block gives the original look back.
public class HatAimHighlight
{
    private const float FadeInSeconds = 0.12f;
    private const float Brighten = 0.7f;
    private const float Whiten = 0.18f;
    private const float PulseSpeed = 6f;

    // one material of one renderer of the hat, and its own colour
    private struct Part
    {
        public Renderer renderer;
        public int materialIndex;
        public Color original;
    }

    private static readonly int baseColorId = Shader.PropertyToID("_BaseColor");

    private readonly List<Part> parts = new List<Part>();
    // made on first use: this class is created in a field of a MonoBehaviour, where Unity does not allow creating one yet
    private MaterialPropertyBlock block;
    private GameObject current;
    private float amount;

    public void Update(GameObject aimedHat, float time, float deltaTime)
    {
        if (aimedHat != current)
        {
            Clear();
            current = aimedHat;
            if (current != null) CollectParts(current);
        }

        if (current == null) return;

        if (block == null) block = new MaterialPropertyBlock();

        amount = Mathf.MoveTowards(amount, 1f, deltaTime / FadeInSeconds);
        float strength = amount * (0.8f + 0.2f * Mathf.Sin(time * PulseSpeed));

        foreach (var part in parts)
        {
            if (part.renderer == null) continue;

            Color brighter = part.original * (1f + Brighten * strength) + Color.white * (Whiten * strength);
            brighter.a = part.original.a;

            part.renderer.GetPropertyBlock(block, part.materialIndex);
            block.SetColor(baseColorId, brighter);
            part.renderer.SetPropertyBlock(block, part.materialIndex);
        }
    }

    // Back to the original look (the hat is no longer aimed at)
    public void Clear()
    {
        foreach (var part in parts)
        {
            if (part.renderer != null)
                part.renderer.SetPropertyBlock(null, part.materialIndex);
        }

        parts.Clear();
        current = null;
        amount = 0f;
    }

    private void CollectParts(GameObject hat)
    {
        foreach (var hatRenderer in hat.GetComponentsInChildren<Renderer>())
        {
            var materials = hatRenderer.sharedMaterials;
            for (int i = 0; i < materials.Length; i++)
            {
                if (materials[i] == null || !materials[i].HasProperty(baseColorId)) continue;

                parts.Add(new Part
                {
                    renderer = hatRenderer,
                    materialIndex = i,
                    original = materials[i].GetColor(baseColorId)
                });
            }
        }
    }
}
