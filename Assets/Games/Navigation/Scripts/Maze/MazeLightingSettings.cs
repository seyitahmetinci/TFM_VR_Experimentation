using UnityEngine;

/// <summary>How the dungeon is lit. The light is worked out once, when the maze is built.</summary>
[System.Serializable]
public class MazeLightingSettings
{
    [Tooltip("The faint light everywhere, so no corner is pitch black.")]
    public Color ambient = new Color(0.06f, 0.07f, 0.11f);

    public Color torchColor = new Color(1f, 0.58f, 0.25f);

    [Min(0f)] public float torchIntensity = 2.6f;

    [Tooltip("How far a torch lights, in metres.")]
    [Min(1f)] public float torchRange = 5.5f;

    [Tooltip("How dark the corners get, from 0 (black) to 1 (no darkening).")]
    [Range(0f, 1f)] public float cornerDarkness = 0.5f;

    [Tooltip("How far from a corner the darkening reaches, in metres.")]
    [Min(0.1f)] public float cornerReach = 0.6f;
}
