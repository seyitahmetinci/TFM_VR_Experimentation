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
/// Decides where the torches hang. They only depend on the seed and are spread over the whole maze,
/// never according to the solution path: torches at the junctions of the route would give it away.
/// </summary>
public static class MazeTorchPlacer
{
    const float TorchHeight = 1.9f;
    const float DistanceFromWall = 0.12f;

    /// <summary>Torches closer than this (in metres, seen from above) do not both get hung.</summary>
    const float MinSpacing = 5.5f;

    public static List<MazeTorch> Place(MazeLayout layout, MazeGeometry geometry, MazeLightingSettings settings)
    {
        var torches = new List<MazeTorch>();
        var random = new SeededRandom(layout.Seed, 0);

        // The start and the exit always get a torch, and the exit one has its own colour
        TryAddTorch(torches, layout, geometry, random, layout.Start, settings.torchColor, true);
        TryAddTorch(torches, layout, geometry, random, layout.Exit, settings.exitColor, true);

        var cells = new List<Vector2Int>();
        for (int y = 0; y < layout.Height; y++)
            for (int x = 0; x < layout.Width; x++)
                cells.Add(new Vector2Int(x, y));

        // Shuffle, so the torches are not lined up row by row
        for (int i = cells.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (cells[i], cells[j]) = (cells[j], cells[i]);
        }

        foreach (Vector2Int cell in cells)
            TryAddTorch(torches, layout, geometry, random, cell, settings.torchColor, false);

        return torches;
    }

    static void TryAddTorch(List<MazeTorch> torches, MazeLayout layout, MazeGeometry geometry, SeededRandom random, Vector2Int cell, Color color, bool always)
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

        if (!always)
        {
            foreach (MazeTorch other in torches)
            {
                Vector3 apart = other.position - position;
                apart.y = 0f;
                if (apart.magnitude < MinSpacing)
                    return;
            }
        }

        torches.Add(new MazeTorch(position, -towardsWall, color));
    }
}
