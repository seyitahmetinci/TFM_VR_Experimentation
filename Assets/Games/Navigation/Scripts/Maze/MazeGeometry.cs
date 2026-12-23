using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The measures of one maze in metres and the boxes of its walls, in the local space of the maze:
/// cell (0, 0) starts at the origin and the maze grows towards +x and +z. The floor is at y = 0.
/// The colliders, the visible mesh and the lighting are all made from this, so they always agree.
/// </summary>
public class MazeGeometry
{
    readonly List<WallBox> walls = new List<WallBox>();

    public int Width { get; }
    public int Height { get; }
    public float CellSize { get; }
    public float WallHeight { get; }
    public float WallThickness { get; }

    /// <summary>False for a maze that is open at the top.</summary>
    public bool HasCeiling { get; }

    public IReadOnlyList<WallBox> Walls => walls;

    public float AreaWidth => Width * CellSize;
    public float AreaDepth => Height * CellSize;

    public MazeGeometry(MazeLayout layout, float cellSize, float wallHeight, float wallThickness, bool hasCeiling)
    {
        Width = layout.Width;
        Height = layout.Height;
        CellSize = cellSize;
        WallHeight = wallHeight;
        WallThickness = wallThickness;
        HasCeiling = hasCeiling;

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                var cell = new Vector2Int(x, y);
                // Every wall belongs to exactly one cell: its north or east side. Only the outer
                // west and south walls need their own check.
                if (!layout.IsOpen(cell, MazeSide.North)) AddWall(cell, MazeSide.North);
                if (!layout.IsOpen(cell, MazeSide.East)) AddWall(cell, MazeSide.East);
                if (x == 0 && !layout.IsOpen(cell, MazeSide.West)) AddWall(cell, MazeSide.West);
                if (y == 0 && !layout.IsOpen(cell, MazeSide.South)) AddWall(cell, MazeSide.South);
            }
        }
    }

    public Vector3 CellCenter(Vector2Int cell)
    {
        return new Vector3((cell.x + 0.5f) * CellSize, 0f, (cell.y + 0.5f) * CellSize);
    }

    /// <summary>The middle of the given side of a cell, relative to the middle of the cell.</summary>
    public Vector3 SideOffset(MazeSide side)
    {
        Vector2Int step = side.ToOffset();
        return new Vector3(step.x, 0f, step.y) * (CellSize / 2f);
    }

    void AddWall(Vector2Int cell, MazeSide side)
    {
        // The wall is a little longer than the cell, so neighbouring walls overlap at the corners
        bool alongX = side == MazeSide.North || side == MazeSide.South;
        Vector3 center = CellCenter(cell) + SideOffset(side);
        Vector2 size = alongX
            ? new Vector2(CellSize + WallThickness, WallThickness)
            : new Vector2(WallThickness, CellSize + WallThickness);
        walls.Add(new WallBox(new Vector2(center.x, center.z), size));
    }
}
