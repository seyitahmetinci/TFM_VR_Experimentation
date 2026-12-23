using System.Collections.Generic;
using UnityEngine;

/// <summary>A torch on a wall of the maze, in the local space of the maze.</summary>
public readonly struct MazeTorch
{
    public readonly Vector3 position;

    /// <summary>The direction the torch shines in: away from its wall, into the corridor.</summary>
    public readonly Vector3 facing;

    public readonly Color color;

    public MazeTorch(Vector3 position, Vector3 facing, Color color)
    {
        this.position = position;
        this.facing = facing;
        this.color = color;
    }
}

/// <summary>
/// Decides where the torches hang. The start and the exit always get one. After that every cell that is still too
/// dark (walls stop the light, so a torch does not reach round corners) gets one, in a random order, so no part of
/// the maze is dark. The torches never follow the solution path: that would give the route away.
/// </summary>
public static class MazeTorchPlacer
{
    const float TorchHeight = 1.9f;
    const float DistanceFromWall = 0.12f;
    const float EyeHeight = 1.5f;

    /// <summary>A torch on a wall that carries a banner hangs this far beside it (metres), so it does not cover it.</summary>
    const float SideShift = 1.15f;

    public static List<MazeTorch> Place(MazeLayout layout, MazeGeometry geometry, MazeLightingSettings settings, IReadOnlyList<MazeLandmark> landmarks)
    {
        var torches = new List<MazeTorch>();
        var lighting = new MazeLighting(geometry, torches, settings);
        var random = new SeededRandom(layout.Seed, 0);
        HashSet<(Vector2Int cell, MazeSide side)> bannerWalls = FindBannerWalls(landmarks);

        // The exit torch has its own colour, so the goal is easy to recognise
        AddTorch(torches, layout, geometry, random, bannerWalls, layout.Start, settings.torchColor);
        AddTorch(torches, layout, geometry, random, bannerWalls, layout.Exit, settings.exitColor);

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
                AddTorch(torches, layout, geometry, random, bannerWalls, cell, settings.torchColor);
        }

        return torches;
    }

    static HashSet<(Vector2Int cell, MazeSide side)> FindBannerWalls(IReadOnlyList<MazeLandmark> landmarks)
    {
        var walls = new HashSet<(Vector2Int cell, MazeSide side)>();
        foreach (MazeLandmark landmark in landmarks)
            foreach (MazeSide side in MazeSideExtensions.All)
                if ((landmark.walls & side) != 0)
                    walls.Add((landmark.cell, side));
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

    static void AddTorch(List<MazeTorch> torches, MazeLayout layout, MazeGeometry geometry, SeededRandom random,
        HashSet<(Vector2Int cell, MazeSide side)> bannerWalls, Vector2Int cell, Color color)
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
        Vector3 position = geometry.CellCenter(cell) + towardsWall * reach + Vector3.up * TorchHeight;

        if (bannerWalls.Contains((cell, wallSide)))
        {
            float shift = random.Next(2) == 0 ? SideShift : -SideShift;
            position += Vector3.Cross(Vector3.up, towardsWall) * shift;
        }

        torches.Add(new MazeTorch(position, -towardsWall, color));
    }
}
