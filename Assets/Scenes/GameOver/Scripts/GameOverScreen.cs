using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

public class GameOverScreen : MonoBehaviour
{
    [SerializeField] GameObject shootGamePanel, obstacleCoursePanel, puzzlePanel, navigationPanel;

    [Header("The result line of each panel")]
    [SerializeField] TMP_Text shooterResultText;
    [SerializeField] TMP_Text obstacleCourseResultText;
    [SerializeField] TMP_Text puzzleResultText;
    [SerializeField] TMP_Text navigationResultText;

    // Each entry of the Text_Contens table has numbered places ({0}, {1}) that the results fill in,
    // for example "Guided round: {0}" and "Unguided round: {1}" on two lines.
    [Header("The texts of those lines")]
    [SerializeField] LocalizedString shooterResult = new LocalizedString("Text_Contens", "ShooterScoreResult");
    [SerializeField] LocalizedString obstacleCourseResults = new LocalizedString("Text_Contens", "ObstacleCourseResults");
    [SerializeField] LocalizedString puzzleResults = new LocalizedString("Text_Contens", "PuzzleResults");
    [SerializeField] LocalizedString navigationRoundResults = new LocalizedString("Text_Contens", "NavigationRoundResults");

    // One entry per shown line, to stop listening when this screen goes away
    readonly List<Action> stopShowing = new List<Action>();

    void Start()
    {
        var tracker = SceneTracker.Instance;

        // The tracker is created by the room, so a game started straight from the editor has none
        if (tracker == null)
        {
            Debug.LogWarning("[GameOverScreen] No SceneTracker (the game was not started from the room), so there are no results to show");
            return;
        }

        switch (tracker.PreviousGame)
        {
            case GameType.Shooter:
                shootGamePanel.SetActive(true);
                ShowResult(shooterResult, shooterResultText, tracker.shooterScore);
                break;

            case GameType.ObstacleCourse:
                obstacleCoursePanel.SetActive(true);
                ShowResult(obstacleCourseResults, obstacleCourseResultText,
                    FormatMinutesSeconds(tracker.obstacleCourseTime),
                    tracker.obstacleCourseSuccessRate.ToString("F1"));
                break;

            case GameType.Puzzle:
                puzzlePanel.SetActive(true);
                ShowResult(puzzleResults, puzzleResultText,
                    FormatMinutesSeconds(tracker.puzzleTime),
                    tracker.puzzleAccuracy.ToString("F1"));
                break;

            case GameType.Navigation:
                navigationPanel.SetActive(true);
                ShowResult(navigationRoundResults, navigationResultText,
                    FormatNavigationDuration(tracker.navigationRound1Seconds),
                    FormatNavigationDuration(tracker.navigationRound2Seconds));
                break;

            // None (a game forgot to set PreviousGame) or a new game that has no panel here yet
            default:
                Debug.LogError($"[GameOverScreen] Unknown previous scene: '{tracker.PreviousGame}'");
                break;
        }
    }

    // The localization system calls back when the text is ready, and again whenever the language changes
    void ShowResult(LocalizedString text, TMP_Text label, params object[] results)
    {
        text.Arguments = results;

        LocalizedString.ChangeHandler show = shown => label.text = shown;
        text.StringChanged += show;
        stopShowing.Add(() => text.StringChanged -= show);
    }

    void OnDestroy()
    {
        foreach (var stop in stopShowing)
            stop();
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
