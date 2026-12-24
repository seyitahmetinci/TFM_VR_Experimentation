/// <summary>Size of the maze, how branched it is, and the difficulty band every generated maze has to fall into.</summary>
[System.Serializable]
public class MazeLayoutSettings
{
    public int width = 8;
    public int height = 8;

    [UnityEngine.Tooltip("How often the carving goes on along the same corridor instead of branching from an earlier cell. " +
                         "100 = long winding corridors with few wrong turns, lower = more junctions and dead ends.")]
    [UnityEngine.Range(0, 100)]
    public int corridorPercent = 60;

    public int minSolutionCells = 21;
    public int maxSolutionCells = 26;
    public int minTurns = 10;
    public int maxTurns = 20;

    /// <summary>Wrong turns on the way: junctions on the route to the exit.</summary>
    public int minDecisionPoints = 9;
    public int maxDecisionPoints = 12;

    /// <summary>Corridors that end in a wall, apart from the start and the exit.</summary>
    public int minDeadEnds = 15;

    /// <summary>How many tries (derived from the same seed) before giving up on the band.</summary>
    public int maxAttempts = 5000;

    public bool Accepts(MazeLayout layout)
    {
        return layout.SolutionPath.Count >= minSolutionCells && layout.SolutionPath.Count <= maxSolutionCells
            && layout.Turns >= minTurns && layout.Turns <= maxTurns
            && layout.DecisionPoints.Count >= minDecisionPoints && layout.DecisionPoints.Count <= maxDecisionPoints
            && layout.DeadEnds >= minDeadEnds;
    }
}
