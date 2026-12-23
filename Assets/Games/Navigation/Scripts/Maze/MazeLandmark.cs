using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A banner (a symbol on a coloured cloth) that makes a cell recognisable. A cell has one banner design,
/// hung on the wall at the far end of every corridor that leads into the cell, so it can be seen from afar.
/// </summary>
public readonly struct MazeLandmark
{
    public readonly Vector2Int cell;

    /// <summary>The walls of the cell that carry the banner.</summary>
    public readonly MazeSide walls;

    public readonly int symbol;
    public readonly int colorIndex;

    public MazeLandmark(Vector2Int cell, MazeSide walls, int symbol, int colorIndex)
    {
        this.cell = cell;
        this.walls = walls;
        this.symbol = symbol;
        this.colorIndex = colorIndex;
    }
}

/// <summary>
/// Decides which cells get a banner and which one. Without landmarks every corridor looks the same and nobody can
/// remember a route. Every junction, dead end and (optionally) corner gets its own banner, whether or not it is on
/// the solution path, so the banners do not give the route away. Only the seed decides, so a maze always looks the same.
/// </summary>
public static class MazeLandmarkPlacer
{
    /// <summary>Its own stream, so the banners do not change the layout or the torches of a seed.</summary>
    const int LandmarkStream = -1;

    public static List<MazeLandmark> Place(MazeLayout layout, bool includeCorners)
    {
        List<Vector2Int> cells = FindLandmarkCells(layout, includeCorners);
        var random = new SeededRandom(layout.Seed, LandmarkStream);
        Shuffle(cells, random);

        List<(int symbol, int color)> pool = null;
        var placed = new Dictionary<Vector2Int, MazeLandmark>();
        var landmarks = new List<MazeLandmark>();

        foreach (Vector2Int cell in cells)
        {
            if (pool == null || pool.Count == 0)
                pool = NewShuffledPool(random);

            int choice = FindDesign(pool, cell, placed);
            var landmark = new MazeLandmark(cell, WallsFacingTheCorridors(layout, cell), pool[choice].symbol, pool[choice].color);
            pool.RemoveAt(choice);

            placed[cell] = landmark;
            landmarks.Add(landmark);
        }

        return landmarks;
    }

    static List<Vector2Int> FindLandmarkCells(MazeLayout layout, bool includeCorners)
    {
        var cells = new List<Vector2Int>();
        for (int y = 0; y < layout.Height; y++)
        {
            for (int x = 0; x < layout.Width; x++)
            {
                var cell = new Vector2Int(x, y);
                if (cell == layout.Exit || !NeedsLandmark(layout, cell, includeCorners))
                    continue;
                if (WallsFacingTheCorridors(layout, cell) != MazeSide.None)
                    cells.Add(cell);
            }
        }
        return cells;
    }

    static bool NeedsLandmark(MazeLayout layout, Vector2Int cell, bool includeCorners)
    {
        int open = 0;
        foreach (MazeSide side in MazeSideExtensions.All)
            if (layout.IsOpen(cell, side))
                open++;

        if (open == 2)
        {
            // A straight corridor does not need one, a corner may
            bool straight = layout.IsOpen(cell, MazeSide.North) == layout.IsOpen(cell, MazeSide.South);
            return includeCorners && !straight;
        }
        return open != 4; // a dead end or a junction (a cell with four open sides has no wall to hang a banner on)
    }

    /// <summary>The closed walls that someone walking into the cell through an open side looks at.</summary>
    static MazeSide WallsFacingTheCorridors(MazeLayout layout, Vector2Int cell)
    {
        MazeSide walls = MazeSide.None;
        foreach (MazeSide side in MazeSideExtensions.All)
        {
            MazeSide far = side.Opposite();
            if (layout.IsOpen(cell, side) && !layout.IsOpen(cell, far))
                walls |= far;
        }
        return walls;
    }

    static List<(int symbol, int color)> NewShuffledPool(SeededRandom random)
    {
        var pool = new List<(int symbol, int color)>();
        for (int symbol = 0; symbol < BannerAtlas.SymbolCount; symbol++)
            for (int color = 0; color < BannerAtlas.ColorCount; color++)
                pool.Add((symbol, color));

        Shuffle(pool, random);
        return pool;
    }

    /// <summary>The first unused design that neither shares its symbol nor its colour with a banner in a neighbouring cell.</summary>
    static int FindDesign(List<(int symbol, int color)> pool, Vector2Int cell, Dictionary<Vector2Int, MazeLandmark> placed)
    {
        for (int i = 0; i < pool.Count; i++)
        {
            if (!SharesWithNeighbour(pool[i], cell, placed))
                return i;
        }
        return 0;
    }

    static bool SharesWithNeighbour((int symbol, int color) design, Vector2Int cell, Dictionary<Vector2Int, MazeLandmark> placed)
    {
        foreach (MazeSide side in MazeSideExtensions.All)
        {
            if (placed.TryGetValue(cell + side.ToOffset(), out MazeLandmark neighbour)
                && (neighbour.symbol == design.symbol || neighbour.colorIndex == design.color))
                return true;
        }
        return false;
    }

    static void Shuffle<T>(List<T> list, SeededRandom random)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
