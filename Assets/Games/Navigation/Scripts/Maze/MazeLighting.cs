using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Works out how much light reaches a point of the maze: the torches (blocked by walls, so no light shines
/// through them) plus a little ambient light, darkened towards the corners. Done once per maze, on the CPU,
/// and stored in the colours of the vertices: this replaces Unity's lightmap baking, which cannot be used for a
/// maze that only exists at run time.
/// </summary>
public class MazeLighting
{
    /// <summary>The colours are stored divided by this, so that light brighter than 1 still fits (the shader multiplies it back).</summary>
    public const float StoredLightScale = 2f;

    readonly MazeGeometry geometry;
    readonly IReadOnlyList<MazeTorch> torches;
    readonly MazeLightingSettings settings;

    public MazeLighting(MazeGeometry geometry, IReadOnlyList<MazeTorch> torches, MazeLightingSettings settings)
    {
        this.geometry = geometry;
        this.torches = torches;
        this.settings = settings;
    }

    /// <summary>
    /// The colour to store for a point of a surface, with the surface turned towards <paramref name="normal"/>.
    /// <paramref name="lightDirection"/> is where the torch light mostly comes from; its length (0 to 1) says how much
    /// of the light has one clear direction. The shader uses it to show the relief of the stone.
    /// </summary>
    public Color Bake(Vector3 point, Vector3 normal, out Vector3 lightDirection)
    {
        // A tiny step off the surface, so a wall does not block the light that falls on itself
        Vector2 from = new Vector2(point.x, point.z) + new Vector2(normal.x, normal.z) * 0.03f;

        Vector3 light = new Vector3(settings.ambient.r, settings.ambient.g, settings.ambient.b);
        Vector3 directionSum = Vector3.zero;
        float strengthSum = 0f;
        foreach (MazeTorch torch in torches)
        {
            Vector3 fromTorch = TorchLight(torch, point, normal, from);
            if (fromTorch == Vector3.zero)
                continue;

            light += fromTorch;
            float strength = fromTorch.x + fromTorch.y + fromTorch.z;
            directionSum += (torch.position - point).normalized * strength;
            strengthSum += strength;
        }

        // The ambient light has no direction, so it makes the direction less clear
        float ambientStrength = settings.ambient.r + settings.ambient.g + settings.ambient.b;
        lightDirection = directionSum / (strengthSum + ambientStrength + 0.0001f);

        light *= CornerBrightness(point, normal, from);

        float max = StoredLightScale;
        return new Color(
            Mathf.Min(light.x, max) / StoredLightScale,
            Mathf.Min(light.y, max) / StoredLightScale,
            Mathf.Min(light.z, max) / StoredLightScale);
    }

    Vector3 TorchLight(MazeTorch torch, Vector3 point, Vector3 normal, Vector2 from)
    {
        Vector3 toTorch = torch.position - point;
        float distance = toTorch.magnitude;
        if (distance >= settings.torchRange)
            return Vector3.zero;

        float towardsTorch = Vector3.Dot(normal, toTorch / distance);
        if (towardsTorch <= 0f)
            return Vector3.zero;

        var torchFrom = new Vector2(torch.position.x, torch.position.z);
        foreach (WallBox wall in geometry.Walls)
            if (wall.Blocks(from, torchFrom))
                return Vector3.zero;

        float reach = 1f - (distance * distance) / (settings.torchRange * settings.torchRange);
        float strength = settings.torchIntensity * reach * reach * (0.2f + 0.8f * towardsTorch);
        return new Vector3(torch.color.r, torch.color.g, torch.color.b) * strength;
    }

    /// <summary>Corners where two surfaces meet get darker, as in real life. 1 means no darkening.</summary>
    float CornerBrightness(Vector3 point, Vector3 normal, Vector2 from)
    {
        float distanceToCorner;
        if (Mathf.Abs(normal.y) > 0.5f)
        {
            // Floor and ceiling: the distance to the nearest wall
            distanceToCorner = float.MaxValue;
            foreach (WallBox wall in geometry.Walls)
                distanceToCorner = Mathf.Min(distanceToCorner, wall.DistanceTo(from));
        }
        else
        {
            // Walls: the distance to the floor or the ceiling
            distanceToCorner = geometry.HasCeiling ? Mathf.Min(point.y, geometry.WallHeight - point.y) : point.y;
        }

        return Mathf.Lerp(settings.cornerDarkness, 1f, Mathf.Clamp01(distanceToCorner / settings.cornerReach));
    }
}
