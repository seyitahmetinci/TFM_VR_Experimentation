using System.Collections.Generic;
using UnityEngine;

/// <summary>A lamp on a wall of the maze, in the local space of the maze.</summary>
public readonly struct MazeLamp
{
    public readonly Vector3 position;

    /// <summary>The direction the lamp shines in: away from its wall, into the corridor.</summary>
    public readonly Vector3 facing;

    public readonly Color color;

    public MazeLamp(Vector3 position, Vector3 facing, Color color)
    {
        this.position = position;
        this.facing = facing;
        this.color = color;
    }
}

/// <summary>
/// Decides where the lamps hang. The start and the exit always get one. After that every cell that is still too
/// dark (walls stop the light, so a lamp does not reach round corners) gets one, in a random order, so no part of
/// the maze is dark. The lamps never follow the solution path: that would give the route away.
/// </summary>
public static class MazeLampPlacer
{
    const float LampHeight = 1.9f;
    const float DistanceFromWall = 0.12f;
    const float EyeHeight = 1.5f;

    /// <summary>A lamp on a wall that has a landmark in front of it hangs this far to the side (metres), so it does not cover it.</summary>
    const float SideShift = 1.45f;

    public static List<MazeLamp> Place(MazeLayout layout, MazeGeometry geometry, MazeLightingSettings settings, IReadOnlyList<MazeLandmark> landmarks)
    {
        var lamps = new List<MazeLamp>();
        var lighting = new MazeLighting(geometry, lamps, settings);
        var random = new SeededRandom(layout.Seed, 0);
        HashSet<(Vector2Int cell, MazeSide side)> landmarkWalls = FindLandmarkWalls(landmarks);

        // The exit lamp has its own colour, so the goal is easy to recognise
        AddLamp(lamps, layout, geometry, random, landmarkWalls, layout.Start, settings.lampColor);
        AddLamp(lamps, layout, geometry, random, landmarkWalls, layout.Exit, settings.exitColor);

        List<Vector2Int> cells = AllCells(layout);
        for (int i = cells.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (cells[i], cells[j]) = (cells[j], cells[i]);
        }

        foreach (Vector2Int cell in cells)
        {
            Vector3 middle = geometry.CellCenter(cell) + Vector3.up * EyeHeight;
            if (lighting.Brightness(middle) < settings.minCellLight)
                AddLamp(lamps, layout, geometry, random, landmarkWalls, cell, settings.lampColor);
        }

        return lamps;
    }

    /// <summary>The walls that have a landmark in front of them. Shared with <see cref="MazePlaquePlacer"/>.</summary>
    internal static HashSet<(Vector2Int cell, MazeSide side)> FindLandmarkWalls(IReadOnlyList<MazeLandmark> landmarks)
    {
        var walls = new HashSet<(Vector2Int cell, MazeSide side)>();
        foreach (MazeLandmark landmark in landmarks)
            walls.Add((landmark.cell, landmark.wall));
        return walls;
    }

    static List<Vector2Int> AllCells(MazeLayout layout)
    {
        var cells = new List<Vector2Int>();
        for (int y = 0; y < layout.Height; y++)
            for (int x = 0; x < layout.Width; x++)
                cells.Add(new Vector2Int(x, y));
        return cells;
    }

    static void AddLamp(List<MazeLamp> lamps, MazeLayout layout, MazeGeometry geometry, SeededRandom random,
        HashSet<(Vector2Int cell, MazeSide side)> landmarkWalls, Vector2Int cell, Color color)
    {
        var closedSides = new List<MazeSide>();
        foreach (MazeSide side in MazeSideExtensions.All)
            if (!layout.IsOpen(cell, side))
                closedSides.Add(side);

        if (closedSides.Count == 0)
            return;

        MazeSide wallSide = closedSides[random.Next(closedSides.Count)];
        Vector3 towardsWall = geometry.SideOffset(wallSide).normalized;
        float reach = geometry.CellSize / 2f - geometry.WallThickness / 2f - DistanceFromWall;
        Vector3 position = geometry.CellCenter(cell) + towardsWall * reach + Vector3.up * LampHeight;

        if (landmarkWalls.Contains((cell, wallSide)))
        {
            float shift = random.Next(2) == 0 ? SideShift : -SideShift;
            position += Vector3.Cross(Vector3.up, towardsWall) * shift;
        }

        lamps.Add(new MazeLamp(position, -towardsWall, color));
    }
}
