/// <summary>Size of the maze and the difficulty band every generated maze has to fall into.</summary>
[System.Serializable]
public class MazeLayoutSettings
{
    public int width = 8;
    public int height = 8;

    public int minSolutionCells = 21;
    public int maxSolutionCells = 26;
    public int minTurns = 10;
    public int maxTurns = 20;
    public int minDecisionPoints = 4;
    public int maxDecisionPoints = 7;

    /// <summary>How many tries (derived from the same seed) before giving up on the band.</summary>
    public int maxAttempts = 5000;

    public bool Accepts(MazeLayout layout)
    {
        return layout.SolutionPath.Count >= minSolutionCells && layout.SolutionPath.Count <= maxSolutionCells
            && layout.Turns >= minTurns && layout.Turns <= maxTurns
            && layout.DecisionPoints.Count >= minDecisionPoints && layout.DecisionPoints.Count <= maxDecisionPoints;
    }
}
