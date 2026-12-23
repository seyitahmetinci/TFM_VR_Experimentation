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

    void Awake()
    {
        Instance = this;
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
        NavigationLobbyPrefs.TryGet(out int guide, out int maze);

        if (SceneTracker.Instance != null)
        {
            SceneTracker.Instance.PreviousGame = GameType.Navigation;
            SceneTracker.Instance.SetNavigationResults(LastRound1Seconds, LastRound2Seconds, guide, maze);
        }

        SceneManager.LoadScene(GameScenes.GameOver);
    }
}
