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
/// Decides which walls get a landmark and which scene stands there. Without landmarks every corridor looks the same and
/// nobody can remember a route. Every scene is used at most once per maze, so each one really is unique. There are two
/// kinds. Pictures hang first on the wall in front of a junction, a dead end or a corner, then on the side walls of the
/// straight corridors, so the long corridors are not bare. Furniture and sculptures make sense where a corridor ends or
/// bends, so they come first to dead ends and corners; there is at most one per cell, and no picture shares its cell.
/// A cell holds two landmarks at most. Cells are used whether or not they are on the solution path, so the landmarks do
/// not give the route away. Only the seed decides, in its own random stream, so the layout and the torches of a seed do
/// not change.
/// </summary>
public static class MazeLandmarkPlacer
{
    const int LandmarkStream = -1;
    const int MaxPerCell = 2;

    /// <summary>The designs are numbered: first the pictures (0 to pictureCount - 1), then the furniture.</summary>
    public static List<MazeLandmark> Place(MazeLayout layout, int pictureCount, int furnitureCount)
    {
        var landmarks = new List<MazeLandmark>();
        if (pictureCount + furnitureCount <= 0)
            return landmarks;

        var random = new SeededRandom(layout.Seed, LandmarkStream);
        var junctions = new List<Slot>();
        var deadEnds = new List<Slot>();
        var corners = new List<Slot>();
        var straights = new List<Slot>();
        var deadEndSides = new List<Slot>();
        FindSlots(layout, junctions, deadEnds, corners, straights, deadEndSides);
        foreach (List<Slot> group in new[] { junctions, deadEnds, corners, straights, deadEndSides })
            Shuffle(group, random);

        var cellCounts = new Dictionary<Vector2Int, int>();
        var furnitureCells = new HashSet<Vector2Int>();

        // The furniture chooses first, so the dead ends are not all taken by pictures
        foreach (int design in Shuffled(pictureCount, furnitureCount, random))
        {
            Slot? slot = TakeSlot(new[] { deadEnds, corners, junctions, straights }, cellCounts, furnitureCells, 1, false);
            if (slot == null)
                break;
            landmarks.Add(new MazeLandmark(slot.Value.cell, slot.Value.wall, design));
            furnitureCells.Add(slot.Value.cell);
        }

        foreach (int design in Shuffled(0, pictureCount, random))
        {
            Slot? slot = TakeSlot(new[] { junctions, deadEnds, corners, straights, deadEndSides }, cellCounts, furnitureCells, MaxPerCell, true);
            if (slot == null)
                break;
            landmarks.Add(new MazeLandmark(slot.Value.cell, slot.Value.wall, design));
        }

        return landmarks;
    }

    /// <summary>One wall of one cell that a scene could stand against.</summary>
    struct Slot
    {
        public Vector2Int cell;
        public MazeSide wall;
        public bool used;
    }

    /// <summary>The design numbers from first up to (not including) first + count, in a random order.</summary>
    static List<int> Shuffled(int first, int count, SeededRandom random)
    {
        var designs = new List<int>();
        for (int i = 0; i < count; i++)
            designs.Add(first + i);
        Shuffle(designs, random);
        return designs;
    }

    /// <summary>
    /// The first free slot, going through the groups in order of preference. A cell may only hold maxInCell scenes, and a
    /// picture skips the cells that have furniture (picturesAvoidFurniture).
    /// </summary>
    static Slot? TakeSlot(List<Slot>[] preference, Dictionary<Vector2Int, int> cellCounts, HashSet<Vector2Int> furnitureCells, int maxInCell, bool picturesAvoidFurniture)
    {
        foreach (List<Slot> group in preference)
        {
            for (int i = 0; i < group.Count; i++)
            {
                Slot slot = group[i];
                cellCounts.TryGetValue(slot.cell, out int inCell);
                if (slot.used || inCell >= maxInCell || (picturesAvoidFurniture && furnitureCells.Contains(slot.cell)))
                    continue;

                slot.used = true;
                group[i] = slot;
                cellCounts[slot.cell] = inCell + 1;
                return slot;
            }
        }

        return null;
    }

    static void FindSlots(MazeLayout layout, List<Slot> junctions, List<Slot> deadEnds, List<Slot> corners, List<Slot> straights, List<Slot> deadEndSides)
    {
        for (int y = 0; y < layout.Height; y++)
        {
            for (int x = 0; x < layout.Width; x++)
            {
                var cell = new Vector2Int(x, y);
                // The start and the exit have their own look
                if (cell == layout.Start || cell == layout.Exit)
                    continue;

                int open = CountOpenSides(layout, cell);
                MazeSide facing = WallsFacingTheCorridors(layout, cell);
                foreach (MazeSide side in MazeSideExtensions.All)
                {
                    if (layout.IsOpen(cell, side))
                        continue;

                    var slot = new Slot { cell = cell, wall = side };
                    if ((facing & side) != 0)
                        (open >= 3 ? junctions : open == 1 ? deadEnds : corners).Add(slot);
                    else if (open == 2 && facing == MazeSide.None)
                        straights.Add(slot);
                    else if (open == 1)
                        deadEndSides.Add(slot);
                }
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

    static void Shuffle<T>(List<T> list, SeededRandom random)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
