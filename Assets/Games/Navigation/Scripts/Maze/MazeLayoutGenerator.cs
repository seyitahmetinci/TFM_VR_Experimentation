using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Builds a random maze (recursive backtracker) from a seed. The same seed always gives the same maze,
/// on every machine, so a logged seed is enough to rebuild the maze a participant played.
/// </summary>
public static class MazeLayoutGenerator
{
    /// <summary>
    /// Carves mazes from the seed until one falls inside the difficulty band of <paramref name="settings"/>.
    /// The tries are derived from the seed, so the result only depends on the seed.
    /// </summary>
    public static MazeLayout Generate(int seed, MazeLayoutSettings settings)
    {
        MazeLayout layout = null;

        for (int attempt = 1; attempt <= settings.maxAttempts; attempt++)
        {
            layout = Carve(seed, attempt, settings.width, settings.height);
            if (settings.Accepts(layout))
                return layout;
        }

        Debug.LogWarning($"MazeLayoutGenerator: no maze inside the difficulty band after {settings.maxAttempts} tries for seed {seed}; using the last one.");
        return layout;
    }

    static MazeLayout Carve(int seed, int attempt, int width, int height)
    {
        var random = new SeededRandom(seed, attempt);
        var openSides = new MazeSide[width * height];
        var visited = new bool[width * height];
        var path = new Stack<Vector2Int>();
        var choices = new List<MazeSide>(4);

        visited[0] = true;
        path.Push(Vector2Int.zero);

        while (path.Count > 0)
        {
            Vector2Int cell = path.Peek();

            choices.Clear();
            foreach (MazeSide side in MazeSideExtensions.All)
            {
                Vector2Int next = cell + side.ToOffset();
                bool insideGrid = next.x >= 0 && next.x < width && next.y >= 0 && next.y < height;
                if (insideGrid && !visited[next.y * width + next.x])
                    choices.Add(side);
            }

            if (choices.Count == 0)
            {
                path.Pop();
                continue;
            }

            MazeSide chosen = choices[random.Next(choices.Count)];
            Vector2Int target = cell + chosen.ToOffset();

            openSides[cell.y * width + cell.x] |= chosen;
            openSides[target.y * width + target.x] |= chosen.Opposite();
            visited[target.y * width + target.x] = true;
            path.Push(target);
        }

        return new MazeLayout(seed, attempt, width, height, openSides);
    }
}
