using TMPro;
using UnityEngine;

public class GameOverScreen : MonoBehaviour
{
    [SerializeField] GameObject shootGamePanel, obstacleCoursePanel, puzzlePanel, navigationPanel;
    [SerializeField] TMP_Text scoreText;            // today's hidden Score_text
    [SerializeField] TMP_Text navigationResultText; // the label inside the Navigation panel

    void Start()
    {
        var tracker = SceneTracker.Instance;

        switch (tracker.PreviousGame)
        {
            case GameType.Shooter:
                shootGamePanel.SetActive(true);
                scoreText.text = $"Score: {tracker.shooterScore}";
                break;

            case GameType.ObstacleCourse:
                obstacleCoursePanel.SetActive(true);
                scoreText.text = $"Time: {FormatMinutesSeconds(tracker.obstacleCourseTime)}      " +
                                 $"Success rate: {tracker.obstacleCourseSuccessRate:F1}%";
                break;

            case GameType.Puzzle:
                puzzlePanel.SetActive(true);
                scoreText.text = $"Time: {FormatMinutesSeconds(tracker.puzzleTime)}        " +
                                 $"Accuracy: {tracker.puzzleAccuracy:F1}%";
                break;

            case GameType.Navigation:
                navigationPanel.SetActive(true);
                navigationResultText.text =
                    $"Guided round: {FormatNavigationDuration(tracker.navigationRound1Seconds)}\n" +
                    $"Unguided round: {FormatNavigationDuration(tracker.navigationRound2Seconds)}";
                break;
            case GameType.None:
                Debug.LogError($"[GameOverScreen] Unknown previous scene: '{tracker.PreviousGame}'");
                break;
            default:
                Debug.LogWarning($"[GameOverScreen] Unknown previous scene: '{tracker.PreviousGame}'");
                break;
        }
    }

    /// <summary>mm:ss</summary>
    static string FormatMinutesSeconds(float totalSeconds)
    {
        int minutes = Mathf.FloorToInt(totalSeconds / 60F);
        int seconds = Mathf.FloorToInt(totalSeconds % 60F);
        return $"{minutes:00}:{seconds:00}";
    }

    /// <summary>mm:ss.mmm (milliseconds always three digits).</summary>
    static string FormatNavigationDuration(float seconds)
    {
        if (seconds < 0f)
            seconds = 0f;

        int totalMs = Mathf.RoundToInt(seconds * 1000f);
        int ms = totalMs % 1000;
        int totalSec = totalMs / 1000;
        int s = totalSec % 60;
        int m = totalSec / 60;

        return $"{m:00}:{s:00}.{ms:000}";
    }
}
