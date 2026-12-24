using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NavigationGameManager : MonoBehaviour
{
    public static NavigationGameManager Instance;

    float roundStartTime;
    bool timerActive;
    AsyncOperation gameOverLoad;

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

    /// <summary>
    /// Called by the session controller once the maze of this run is built. Logs the maze, so it can be rebuilt from its seed,
    /// and its ideal route (the corners of the shortest path from the start to the exit), which the analysis compares with the walked path.
    /// </summary>
    public void BeginSession(int guideMode, MazeLayout maze, Vector3[] idealPath)
    {
        GuideMode = guideMode;
        MazeSeed = maze.Seed;

        _ = VRLogger.LoggerService.LogEvent("system", "NAVIGATION_MAZE", new
        {
            seed = maze.Seed,
            layout_version = MazeLayoutGenerator.Version,
            attempts = maze.Attempts,
            solution_cells = maze.SolutionPath.Count,
            turns = maze.Turns,
            decision_points = maze.DecisionPoints.Count,
            dead_ends = maze.DeadEnds,
            ideal_path = ToPoints(idealPath)
        }, null);
    }

    /// <summary>Ground-plane points in metres, the same {x, z} format as the old ideal_path_MazeN.json files.</summary>
    static object[] ToPoints(Vector3[] corners)
    {
        if (corners == null)
            return new object[0];

        return corners.Select(c => (object)new { x = Mathf.Round(c.x * 100f) / 100f, z = Mathf.Round(c.z * 100f) / 100f }).ToArray();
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

    /// <summary>
    /// Starts loading the GameOver scene in the background, so the game does not freeze. The scene is not shown yet:
    /// <see cref="EndNavigationSession"/> does that. Call it once the two completion times are known.
    /// </summary>
    public void PreloadGameOver()
    {
        if (gameOverLoad != null)
            return;

        if (SceneTracker.Instance != null)
        {
            SceneTracker.Instance.PreviousGame = GameType.Navigation;
            SceneTracker.Instance.SetNavigationResults(LastRound1Seconds, LastRound2Seconds, GuideMode, MazeSeed);
        }

        gameOverLoad = SceneManager.LoadSceneAsync(GameScenes.GameOver);
        gameOverLoad.allowSceneActivation = false;
    }

    /// <summary>True when the GameOver scene is loaded and only waits to be shown. Unity stops at 0.9 until it may show the scene.</summary>
    public bool GameOverReady => gameOverLoad != null && gameOverLoad.progress >= 0.9f;

    /// <summary>Shows the GameOver scene, loading it first if <see cref="PreloadGameOver"/> was not called.</summary>
    public void EndNavigationSession()
    {
        PreloadGameOver();
        gameOverLoad.allowSceneActivation = true;
    }
}
