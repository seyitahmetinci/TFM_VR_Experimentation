using UnityEngine;

/// <summary>The four sides of a maze cell. North is +z and East is +x in the world.</summary>
[System.Flags]
public enum MazeSide : byte
{
    None = 0,
    North = 1,
    East = 2,
    South = 4,
    West = 8
}

public static class MazeSideExtensions
{
    public static readonly MazeSide[] All = { MazeSide.North, MazeSide.East, MazeSide.South, MazeSide.West };

    public static MazeSide Opposite(this MazeSide side)
    {
        switch (side)
        {
            case MazeSide.North: return MazeSide.South;
            case MazeSide.East: return MazeSide.West;
            case MazeSide.South: return MazeSide.North;
            default: return MazeSide.East;
        }
    }

    /// <summary>The step in grid cells that leads through this side.</summary>
    public static Vector2Int ToOffset(this MazeSide side)
    {
        switch (side)
        {
            case MazeSide.North: return Vector2Int.up;
            case MazeSide.East: return Vector2Int.right;
            case MazeSide.South: return Vector2Int.down;
            default: return Vector2Int.left;
        }
    }

    /// <summary>The side of <paramref name="from"/> that faces the neighbouring cell <paramref name="to"/>.</summary>
    public static MazeSide Between(Vector2Int from, Vector2Int to)
    {
        Vector2Int step = to - from;
        if (step == Vector2Int.up) return MazeSide.North;
        if (step == Vector2Int.right) return MazeSide.East;
        if (step == Vector2Int.down) return MazeSide.South;
        return MazeSide.West;
    }
}
