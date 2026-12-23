using UnityEngine;

/// <summary>A junction on the solution path, where the participant has to choose which way to go.</summary>
public readonly struct DecisionPoint
{
    public readonly Vector2Int cell;

    /// <summary>The side of the cell the participant arrives through.</summary>
    public readonly MazeSide arrivedFrom;

    /// <summary>The side of the cell that continues towards the exit.</summary>
    public readonly MazeSide correctExit;

    /// <summary>How many ways lead out of the cell, the correct one included.</summary>
    public readonly int exitCount;

    public DecisionPoint(Vector2Int cell, MazeSide arrivedFrom, MazeSide correctExit, int exitCount)
    {
        this.cell = cell;
        this.arrivedFrom = arrivedFrom;
        this.correctExit = correctExit;
        this.exitCount = exitCount;
    }
}
