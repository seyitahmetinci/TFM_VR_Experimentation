using System;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.ResourceManagement.AsyncOperations;

public class GameOverScreen : MonoBehaviour
{
    [SerializeField] GameObject shootGamePanel, obstacleCoursePanel, puzzlePanel, navigationPanel;
    [SerializeField] TMP_Text scoreText;            // today's hidden Score_text
    [SerializeField] TMP_Text navigationResultText; // the label inside the Navigation panel

    [Header("Navigation round labels (table Text_Contens)")]
    [SerializeField] LocalizedString guidedRoundLabel = new LocalizedString("Text_Contens", "NavigationGuidedRound");
    [SerializeField] LocalizedString unguidedRoundLabel = new LocalizedString("Text_Contens", "NavigationUnguidedRound");

    string guidedRoundText = "Guided round";
    string unguidedRoundText = "Unguided round";
    string guidedRoundTime;
    string unguidedRoundTime;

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
                guidedRoundTime = FormatNavigationDuration(tracker.navigationRound1Seconds);
                unguidedRoundTime = FormatNavigationDuration(tracker.navigationRound2Seconds);
                ShowNavigationResults();
                LoadLabel(guidedRoundLabel, text => guidedRoundText = text);
                LoadLabel(unguidedRoundLabel, text => unguidedRoundText = text);
                break;
            case GameType.None:
                Debug.LogError($"[GameOverScreen] Unknown previous scene: '{tracker.PreviousGame}'");
                break;
            default:
                Debug.LogWarning($"[GameOverScreen] Unknown previous scene: '{tracker.PreviousGame}'");
                break;
        }
    }

    void ShowNavigationResults()
    {
        navigationResultText.text =
            $"{guidedRoundText}: {guidedRoundTime}\n" +
            $"{unguidedRoundText}: {unguidedRoundTime}";
    }

    /// <summary>
    /// Asks the table for a label; when it arrives the results are shown again with it.
    /// If the table has no answer, the English text above stays.
    /// </summary>
    void LoadLabel(LocalizedString source, Action<string> store)
    {
        var handle = source.GetLocalizedStringAsync();
        handle.Completed += op =>
        {
            if (op.Status != AsyncOperationStatus.Succeeded || string.IsNullOrEmpty(op.Result)) return;

            store(op.Result);
            ShowNavigationResults();
        };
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
