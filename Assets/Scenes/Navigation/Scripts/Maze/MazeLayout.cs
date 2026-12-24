using System.Collections.Generic;
using System.Text;
using UnityEngine;

/// <summary>
/// The shape of one maze as plain data: which cells are connected, the path from the start to the exit
/// and the decision points on that path. Start is the cell (0, 0), the exit is the opposite corner.
/// </summary>
public class MazeLayout
{
    readonly MazeSide[] openSides;
    readonly List<Vector2Int> solutionPath = new List<Vector2Int>();
    readonly List<DecisionPoint> decisionPoints = new List<DecisionPoint>();

    public int Seed { get; }

    /// <summary>How many tries it took to get a maze inside the difficulty band (1 = the first one).</summary>
    public int Attempts { get; }

    public int Width { get; }
    public int Height { get; }
    public Vector2Int Start => Vector2Int.zero;
    public Vector2Int Exit => new Vector2Int(Width - 1, Height - 1);

    /// <summary>Every cell from the start to the exit, both included.</summary>
    public IReadOnlyList<Vector2Int> SolutionPath => solutionPath;

    public IReadOnlyList<DecisionPoint> DecisionPoints => decisionPoints;

    /// <summary>How many times the solution path changes direction.</summary>
    public int Turns { get; private set; }

    /// <summary>Cells with a single opening, apart from the start and the exit.</summary>
    public int DeadEnds { get; private set; }

    public MazeLayout(int seed, int attempts, int width, int height, MazeSide[] openSides)
    {
        Seed = seed;
        Attempts = attempts;
        Width = width;
        Height = height;
        this.openSides = openSides;

        FindSolutionPath();
        FindDecisionPoints();
        CountTurnsAndDeadEnds();
    }

    public bool IsOpen(Vector2Int cell, MazeSide side)
    {
        return (openSides[Index(cell)] & side) != 0;
    }

    int Index(Vector2Int cell)
    {
        return cell.y * Width + cell.x;
    }

    int OpenCount(Vector2Int cell)
    {
        int count = 0;
        foreach (MazeSide side in MazeSideExtensions.All)
            if (IsOpen(cell, side))
                count++;
        return count;
    }

    /// <summary>Breadth-first search from the start. The maze has no loops, so this is the only route.</summary>
    void FindSolutionPath()
    {
        var cameFrom = new Vector2Int?[Width * Height];
        var queue = new Queue<Vector2Int>();
        queue.Enqueue(Start);
        cameFrom[Index(Start)] = Start;

        while (queue.Count > 0)
        {
            Vector2Int cell = queue.Dequeue();
            if (cell == Exit)
                break;

            foreach (MazeSide side in MazeSideExtensions.All)
            {
                Vector2Int next = cell + side.ToOffset();
                if (!IsOpen(cell, side) || cameFrom[Index(next)].HasValue)
                    continue;

                cameFrom[Index(next)] = cell;
                queue.Enqueue(next);
            }
        }

        for (Vector2Int cell = Exit; cell != Start; cell = cameFrom[Index(cell)].Value)
            solutionPath.Add(cell);
        solutionPath.Add(Start);
        solutionPath.Reverse();
    }

    void FindDecisionPoints()
    {
        for (int i = 1; i < solutionPath.Count - 1; i++)
        {
            Vector2Int cell = solutionPath[i];
            int exits = OpenCount(cell) - 1;
            if (exits < 2)
                continue;

            MazeSide arrivedFrom = MazeSideExtensions.Between(cell, solutionPath[i - 1]);
            MazeSide correctExit = MazeSideExtensions.Between(cell, solutionPath[i + 1]);
            decisionPoints.Add(new DecisionPoint(cell, arrivedFrom, correctExit, exits));
        }
    }

    void CountTurnsAndDeadEnds()
    {
        for (int i = 1; i < solutionPath.Count - 1; i++)
        {
            MazeSide before = MazeSideExtensions.Between(solutionPath[i - 1], solutionPath[i]);
            MazeSide after = MazeSideExtensions.Between(solutionPath[i], solutionPath[i + 1]);
            if (before != after)
                Turns++;
        }

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                var cell = new Vector2Int(x, y);
                if (cell != Start && cell != Exit && OpenCount(cell) == 1)
                    DeadEnds++;
            }
        }
    }

    public string Describe()
    {
        return $"seed {Seed} (attempt {Attempts}): {Width}x{Height}, path {solutionPath.Count} cells, " +
               $"{Turns} turns, {decisionPoints.Count} decision points, {DeadEnds} dead ends";
    }

    /// <summary>A picture of the maze for the console. S start, E exit, D decision point, . solution path.</summary>
    public string ToAscii()
    {
        var onPath = new HashSet<Vector2Int>(solutionPath);
        var decisions = new HashSet<Vector2Int>();
        foreach (DecisionPoint d in decisionPoints)
            decisions.Add(d.cell);

        var text = new StringBuilder();
        for (int y = Height - 1; y >= 0; y--)
        {
            for (int x = 0; x < Width; x++)
                text.Append(IsOpen(new Vector2Int(x, y), MazeSide.North) ? "+   " : "+---");
            text.AppendLine("+");

            for (int x = 0; x < Width; x++)
            {
                var cell = new Vector2Int(x, y);
                char mark = cell == Start ? 'S' : cell == Exit ? 'E' : decisions.Contains(cell) ? 'D' : onPath.Contains(cell) ? '.' : ' ';
                text.Append(IsOpen(cell, MazeSide.West) ? ' ' : '|').Append(' ').Append(mark).Append(' ');
            }
            text.AppendLine("|");
        }

        for (int x = 0; x < Width; x++)
            text.Append("+---");
        text.AppendLine("+");
        return text.ToString();
    }
}
