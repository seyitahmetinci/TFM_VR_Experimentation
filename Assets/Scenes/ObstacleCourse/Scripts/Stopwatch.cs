using UnityEngine;
using TMPro;

/// <summary>
/// Times the run and shows it as mm:ss on the board. EndGameTeleport stops it at the finish line.
/// </summary>
public class Stopwatch : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timeText;
    private float elapsedSeconds;
    private int shownSeconds = -1;
    private bool isCounting = true;

    void Update()
    {
        if (!isCounting) return;

        elapsedSeconds += Time.deltaTime;

        // The text only changes once per second, so it is only rewritten then
        int totalSeconds = Mathf.FloorToInt(elapsedSeconds);
        if (totalSeconds == shownSeconds) return;

        shownSeconds = totalSeconds;
        timeText.text = $"{totalSeconds / 60:00}:{totalSeconds % 60:00}";
    }

    public void Stop()
    {
        isCounting = false;

        // Write the end of the course to the log
        if (ObstacleCourseLogger.Instance != null)
        {
            ObstacleCourseLogger.Instance.LogCourseCompleted(elapsedSeconds);
        }

        // Save the results in SceneTracker (for the Game Over screen)
        if (SceneTracker.Instance != null && ObstacleCourseLogger.Instance != null)
        {
            // Success rate: the one attempt that reached the end, out of all attempts (falls + that one)
            int totalAttempts = ObstacleCourseLogger.Instance.fallResetCount + 1;
            float successRate = (1.0f / totalAttempts) * 100;
            SceneTracker.Instance.SetObstacleCourseResults(elapsedSeconds, successRate);
        }
    }
}
