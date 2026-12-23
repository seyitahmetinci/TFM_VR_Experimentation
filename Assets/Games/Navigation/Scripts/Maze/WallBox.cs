using UnityEngine;

/// <summary>The footprint of one wall seen from above, in the local space of the maze.</summary>
public readonly struct WallBox
{
    public readonly Vector2 min;
    public readonly Vector2 max;

    public WallBox(Vector2 center, Vector2 size)
    {
        min = center - size / 2f;
        max = center + size / 2f;
    }

    public Vector2 Center => (min + max) / 2f;
    public Vector2 Size => max - min;

    public bool Contains(Vector2 point)
    {
        return point.x >= min.x && point.x <= max.x && point.y >= min.y && point.y <= max.y;
    }

    /// <summary>The distance from the point to the wall, 0 when the point is inside it.</summary>
    public float DistanceTo(Vector2 point)
    {
        float dx = Mathf.Max(Mathf.Max(min.x - point.x, 0f), point.x - max.x);
        float dy = Mathf.Max(Mathf.Max(min.y - point.y, 0f), point.y - max.y);
        return Mathf.Sqrt(dx * dx + dy * dy);
    }

    /// <summary>Whether the straight line from a to b passes through the wall.</summary>
    public bool Blocks(Vector2 a, Vector2 b)
    {
        Vector2 direction = b - a;
        float enter = 0f;
        float leave = 1f;

        for (int axis = 0; axis < 2; axis++)
        {
            if (Mathf.Abs(direction[axis]) < 1e-6f)
            {
                // Parallel to this pair of sides: it only passes if it already lies between them
                if (a[axis] < min[axis] || a[axis] > max[axis])
                    return false;
                continue;
            }

            float t1 = (min[axis] - a[axis]) / direction[axis];
            float t2 = (max[axis] - a[axis]) / direction[axis];
            enter = Mathf.Max(enter, Mathf.Min(t1, t2));
            leave = Mathf.Min(leave, Mathf.Max(t1, t2));
            if (enter > leave)
                return false;
        }

        return true;
    }
}
