using UnityEngine;
using UnityEngine.SceneManagement;

public class NavigationGameManager : MonoBehaviour
{
    public static NavigationGameManager Instance;

    float roundStartTime;
    bool timerActive;

    /// <summary>Completion times of the finished rounds, in seconds.</summary>
    public float LastRound1Seconds { get; private set; }
    public float LastRound2Seconds { get; private set; }

    /// <summary>The guide chosen in the lobby and the seed of the maze built for this run.</summary>
    public int GuideMode { get; private set; }
    public int MazeSeed { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    /// <summary>Called by the session controller once the maze of this run is built. Logs the maze, so it can be rebuilt from its seed.</summary>
    public void BeginSession(int guideMode, MazeLayout maze)
    {
        GuideMode = guideMode;
        MazeSeed = maze.Seed;

        _ = VRLogger.LoggerService.LogEvent("system", "NAVIGATION_MAZE", new
        {
            seed = maze.Seed,
            attempts = maze.Attempts,
            solution_cells = maze.SolutionPath.Count,
            turns = maze.Turns,
            decision_points = maze.DecisionPoints.Count,
            dead_ends = maze.DeadEnds
        }, null);
    }

    /// <summary>Called by the session controller when loading finishes and when round 2 begins.</summary>
    public void BeginRoundTimer()
    {
        roundStartTime = Time.time;
        timerActive = true;

        _ = VRLogger.LoggerService.LogEvent("task_start", "task_start", 1, null);
    }

    public void NotifyRoundGoalReached(int roundIndex)
    {
        if (!timerActive)
            return;

        float elapsed = Time.time - roundStartTime;
        if (roundIndex == 1)
            LastRound1Seconds = elapsed;
        else
            LastRound2Seconds = elapsed;

        Debug.Log($"Navigation round {roundIndex} completion time: {elapsed:F2}s");
        timerActive = false;

        _ = VRLogger.LoggerService.LogEvent("task_end", "task_end", "success", null);
    }

    public void EndNavigationSession()
    {
        if (SceneTracker.Instance != null)
        {
            SceneTracker.Instance.PreviousGame = GameType.Navigation;
            SceneTracker.Instance.SetNavigationResults(LastRound1Seconds, LastRound2Seconds, GuideMode, MazeSeed);
        }

        SceneManager.LoadScene(GameScenes.GameOver);
    }
}
