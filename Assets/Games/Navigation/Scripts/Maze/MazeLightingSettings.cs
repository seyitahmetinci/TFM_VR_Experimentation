using UnityEngine;

/// <summary>How the dungeon is lit. The light is worked out once, when the maze is built.</summary>
[System.Serializable]
public class MazeLightingSettings
{
    [Tooltip("The faint light everywhere, so no corner is pitch black.")]
    public Color ambient = new Color(0.06f, 0.07f, 0.11f);

    public Color torchColor = new Color(1f, 0.58f, 0.25f);

    [Tooltip("The torch next to the exit burns in this colour, so the goal is easy to recognise.")]
    public Color exitColor = new Color(0.25f, 0.9f, 0.7f);

    [Min(0f)] public float torchIntensity = 2.6f;

    [Tooltip("How far a torch lights, in metres.")]
    [Min(1f)] public float torchRange = 6.5f;

    [Tooltip("Every cell is lit at least this much: cells that are darker get a torch of their own.")]
    [Min(0f)] public float minCellLight = 0.8f;

    [Tooltip("How dark the corners get, from 0 (black) to 1 (no darkening).")]
    [Range(0f, 1f)] public float cornerDarkness = 0.5f;

    [Tooltip("How far from a corner the darkening reaches, in metres.")]
    [Min(0.1f)] public float cornerReach = 0.6f;
}
