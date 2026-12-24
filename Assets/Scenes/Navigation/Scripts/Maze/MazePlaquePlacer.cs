using System.Collections.Generic;
using UnityEngine;

/// <summary>Where a plaque hangs: a point on a wall, and the direction it faces (away from the wall, into the corridor). Local space of the maze.</summary>
public readonly struct MazePlaqueSpot
{
    public readonly Vector3 position;
    public readonly Vector3 facing;

    public MazePlaqueSpot(Vector3 position, Vector3 facing)
    {
        this.position = position;
        this.facing = facing;
    }
}

/// <summary>
/// Decides where the two plaques of the maze hang. The instructions hang in the first cell, on a wall beside the player
/// (the wall behind is the second choice). The message at the goal hangs in the last cell, on the wall straight ahead of
/// the player on arrival, so it is in view when the round ends. A plaque never covers a landmark or a lamp: it takes a wall
/// without a landmark, and if that wall has a lamp it hangs to the side of it. Nothing here is random, so the lamps and
/// landmarks of a seed stay as they were.
/// </summary>
public static class MazePlaquePlacer
{
    const float Height = 1.75f;
    const float DistanceFromWall = 0.02f;

    /// <summary>How far to the side a plaque moves to leave a lamp free (metres).</summary>
    const float SideShift = 0.95f;

    /// <summary>Half the width of a lamp, plus a small gap to the plaque.</summary>
    const float LampClearance = 0.15f;

    public static MazePlaqueSpot? PlaceAtStart(MazeLayout layout, MazeGeometry geometry, IReadOnlyList<MazeLamp> lamps,
        IReadOnlyList<MazeLandmark> landmarks, float plaqueWidth)
    {
        MazeSide ahead = MazeSideExtensions.Between(layout.Start, layout.SolutionPath[1]);
        MazeSide[] order = { Turn(ahead), Turn(ahead).Opposite(), ahead.Opposite(), ahead };
        return Place(layout, geometry, lamps, landmarks, layout.Start, order, plaqueWidth);
    }

    public static MazePlaqueSpot? PlaceAtExit(MazeLayout layout, MazeGeometry geometry, IReadOnlyList<MazeLamp> lamps,
        IReadOnlyList<MazeLandmark> landmarks, float plaqueWidth)
    {
        int last = layout.SolutionPath.Count - 1;
        MazeSide ahead = MazeSideExtensions.Between(layout.SolutionPath[last - 1], layout.Exit);
        MazeSide[] order = { ahead, Turn(ahead), Turn(ahead).Opposite(), ahead.Opposite() };
        return Place(layout, geometry, lamps, landmarks, layout.Exit, order, plaqueWidth);
    }

    /// <summary>The side that is a quarter turn from the given one.</summary>
    static MazeSide Turn(MazeSide side)
    {
        switch (side)
        {
            case MazeSide.North: return MazeSide.East;
            case MazeSide.East: return MazeSide.South;
            case MazeSide.South: return MazeSide.West;
            default: return MazeSide.North;
        }
    }

    static MazePlaqueSpot? Place(MazeLayout layout, MazeGeometry geometry, IReadOnlyList<MazeLamp> lamps,
        IReadOnlyList<MazeLandmark> landmarks, Vector2Int cell, MazeSide[] sidesInOrder, float plaqueWidth)
    {
        HashSet<(Vector2Int cell, MazeSide side)> landmarkWalls = MazeLampPlacer.FindLandmarkWalls(landmarks);

        // First choice: a wall without a landmark. Last resort: any wall, even one with a landmark.
        foreach (bool allowLandmark in new[] { false, true })
        {
            foreach (MazeSide side in sidesInOrder)
            {
                if (layout.IsOpen(cell, side) || (!allowLandmark && landmarkWalls.Contains((cell, side))))
                    continue;

                MazePlaqueSpot? spot = TryWall(geometry, lamps, cell, side, plaqueWidth);
                if (spot.HasValue)
                    return spot;
            }
        }

        return null;
    }

    /// <summary>The plaque in the middle of the wall, or to one side if a lamp is in the way. Null if neither fits.</summary>
    static MazePlaqueSpot? TryWall(MazeGeometry geometry, IReadOnlyList<MazeLamp> lamps, Vector2Int cell, MazeSide side, float plaqueWidth)
    {
        Vector3 towardsWall = geometry.SideOffset(side).normalized;
        Vector3 along = Vector3.Cross(Vector3.up, towardsWall);
        float surface = geometry.CellSize / 2f - geometry.WallThickness / 2f;
        Vector3 wallMiddle = geometry.CellCenter(cell) + towardsWall * surface;

        // The plaque must stay on the flat part of the wall, between the walls that meet it at the corners
        float room = surface - plaqueWidth / 2f;
        float shift = Mathf.Min(SideShift, room);

        foreach (float offset in new[] { 0f, shift, -shift })
        {
            if (Mathf.Abs(offset) > room || (offset != 0f && shift < LampClearance))
                continue;

            if (!HitsLamp(lamps, wallMiddle, towardsWall, along, offset, plaqueWidth))
            {
                Vector3 position = wallMiddle - towardsWall * DistanceFromWall + along * offset + Vector3.up * Height;
                return new MazePlaqueSpot(position, -towardsWall);
            }
        }

        return null;
    }

    static bool HitsLamp(IReadOnlyList<MazeLamp> lamps, Vector3 wallMiddle, Vector3 towardsWall, Vector3 along, float offset, float plaqueWidth)
    {
        foreach (MazeLamp lamp in lamps)
        {
            Vector3 fromWall = lamp.position - wallMiddle;

            // Only a lamp on this face of the wall counts: a little in front of it, not behind it or on another wall
            float distance = Vector3.Dot(fromWall, towardsWall);
            if (distance > 0.05f || distance < -0.5f)
                continue;

            float side = Vector3.Dot(fromWall, along);
            if (Mathf.Abs(side - offset) < plaqueWidth / 2f + LampClearance)
                return true;
        }

        return false;
    }
}
