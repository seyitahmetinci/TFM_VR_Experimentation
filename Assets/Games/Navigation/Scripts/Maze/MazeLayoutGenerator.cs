using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Builds a random maze from a seed (growing tree: most steps go on along the newest corridor, the others branch
/// from a random earlier cell). The same seed always gives the same maze, on every machine, so a logged seed and
/// <see cref="Version"/> are enough to rebuild the maze a participant played.
/// </summary>
public static class MazeLayoutGenerator
{
    /// <summary>
    /// Changes whenever the same seed would give a different maze, so a logged seed says which generator it belongs to.
    /// 1 = recursive backtracker (long corridors, about 4 junctions on the route), 2 = growing tree (the old mazes' branching).
    /// </summary>
    public const int Version = 2;

    /// <summary>
    /// Carves mazes from the seed until one falls inside the difficulty band of <paramref name="settings"/>.
    /// The tries are derived from the seed, so the result only depends on the seed.
    /// </summary>
    public static MazeLayout Generate(int seed, MazeLayoutSettings settings)
    {
        MazeLayout layout = null;

        for (int attempt = 1; attempt <= settings.maxAttempts; attempt++)
        {
            layout = Carve(seed, attempt, settings);
            if (settings.Accepts(layout))
                return layout;
        }

        Debug.LogWarning($"MazeLayoutGenerator: no maze inside the difficulty band after {settings.maxAttempts} tries for seed {seed}; using the last one.");
        return layout;
    }

    static MazeLayout Carve(int seed, int attempt, MazeLayoutSettings settings)
    {
        int width = settings.width;
        int height = settings.height;

        var random = new SeededRandom(seed, attempt);
        var openSides = new MazeSide[width * height];
        var visited = new bool[width * height];
        var active = new List<Vector2Int>();
        var choices = new List<MazeSide>(4);

        visited[0] = true;
        active.Add(Vector2Int.zero);

        while (active.Count > 0)
        {
            // Mostly the newest cell (the corridor goes on), sometimes any earlier one (a branch starts there)
            int index = random.Next(100) < settings.corridorPercent ? active.Count - 1 : random.Next(active.Count);
            Vector2Int cell = active[index];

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
                active.RemoveAt(index);
                continue;
            }

            MazeSide chosen = choices[random.Next(choices.Count)];
            Vector2Int target = cell + chosen.ToOffset();

            openSides[cell.y * width + cell.x] |= chosen;
            openSides[target.y * width + target.x] |= chosen.Opposite();
            visited[target.y * width + target.x] = true;
            active.Add(target);
        }

        return new MazeLayout(seed, attempt, width, height, openSides);
    }
}
