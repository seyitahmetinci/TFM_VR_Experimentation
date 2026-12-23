using System.Collections.Generic;
using UnityEngine;

/// <summary>A hand-made scene (statue, door, cellar...) that stands in a cell and makes it recognisable.</summary>
public readonly struct MazeLandmark
{
    public readonly Vector2Int cell;

    /// <summary>The wall of the cell the scene stands against.</summary>
    public readonly MazeSide wall;

    /// <summary>Which of the available scenes it is.</summary>
    public readonly int design;

    public MazeLandmark(Vector2Int cell, MazeSide wall, int design)
    {
        this.cell = cell;
        this.wall = wall;
        this.design = design;
    }
}

/// <summary>
/// Decides which cells get a landmark and which scene stands there. Without landmarks every corridor looks the same and
/// nobody can remember a route. Every scene is used at most once per maze, so each one really is unique. Junctions come
/// first, then dead ends, then corners, whether or not they are on the solution path, so the landmarks do not give the
/// route away. Only the seed decides, in its own random stream, so the layout and the torches of a seed do not change.
/// </summary>
public static class MazeLandmarkPlacer
{
    const int LandmarkStream = -1;

    public static List<MazeLandmark> Place(MazeLayout layout, int designCount)
    {
        var landmarks = new List<MazeLandmark>();
        if (designCount <= 0)
            return landmarks;

        var random = new SeededRandom(layout.Seed, LandmarkStream);
        var junctions = new List<Vector2Int>();
        var deadEnds = new List<Vector2Int>();
        var corners = new List<Vector2Int>();
        SortCells(layout, junctions, deadEnds, corners);

        var cells = new List<Vector2Int>();
        foreach (List<Vector2Int> group in new[] { junctions, deadEnds, corners })
        {
            Shuffle(group, random);
            cells.AddRange(group);
        }

        var designs = new List<int>();
        for (int i = 0; i < designCount; i++)
            designs.Add(i);
        Shuffle(designs, random);

        int count = Mathf.Min(cells.Count, designs.Count);
        for (int i = 0; i < count; i++)
            landmarks.Add(new MazeLandmark(cells[i], PickWall(layout, cells[i], random), designs[i]));

        return landmarks;
    }

    static void SortCells(MazeLayout layout, List<Vector2Int> junctions, List<Vector2Int> deadEnds, List<Vector2Int> corners)
    {
        for (int y = 0; y < layout.Height; y++)
        {
            for (int x = 0; x < layout.Width; x++)
            {
                var cell = new Vector2Int(x, y);
                // The start and the exit have their own look, and a scene needs a wall to stand against
                if (cell == layout.Start || cell == layout.Exit || WallsFacingTheCorridors(layout, cell) == MazeSide.None)
                    continue;

                int open = CountOpenSides(layout, cell);
                if (open >= 3)
                    junctions.Add(cell);
                else if (open == 1)
                    deadEnds.Add(cell);
                else if (layout.IsOpen(cell, MazeSide.North) != layout.IsOpen(cell, MazeSide.South))
                    corners.Add(cell);
            }
        }
    }

    static int CountOpenSides(MazeLayout layout, Vector2Int cell)
    {
        int open = 0;
        foreach (MazeSide side in MazeSideExtensions.All)
            if (layout.IsOpen(cell, side))
                open++;
        return open;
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

    static MazeSide PickWall(MazeLayout layout, Vector2Int cell, SeededRandom random)
    {
        var candidates = new List<MazeSide>();
        MazeSide walls = WallsFacingTheCorridors(layout, cell);
        foreach (MazeSide side in MazeSideExtensions.All)
            if ((walls & side) != 0)
                candidates.Add(side);
        return candidates[random.Next(candidates.Count)];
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
