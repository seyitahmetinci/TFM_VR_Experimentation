using System;
using UnityEngine;

// The name of the log file of one run of a game: Game(participant)-yyyyMMdd-HHmmss-log.txt.
// It is the same pattern as the session file of the participant, Participant(id)-yyyyMMdd-HHmmss-log.txt,
// so every run has its own file and the name says whose run it is and when it started.
public static class RunLogFile
{
    private const string Unknown = "Unknown";

    public static string NameFor(string game, DateTime startedAt)
    {
        return $"{game}({ParticipantId()})-{startedAt:yyyyMMdd-HHmmss}-log.txt";
    }

    // Desktop or VR, "Unknown" before the mode was chosen
    public static string Mode()
    {
        if (GameSettings.Instance == null) return Unknown;
        return GameSettings.Instance.CurrentMode == GameMode.VR ? "VR" : "Desktop";
    }

    // The version of the game the participant chose in the Room menu, which saves it under this key
    public static string Version()
    {
        string version = PlayerPrefs.GetString("ObjectToActivate", "");
        return version.Length > 0 ? version : Unknown;
    }

    // The participant who logged in at the start menu, "Unknown" when nobody did (e.g. a scene opened from the editor)
    public static string ParticipantId()
    {
        ParticipantSession session = ParticipantSession.Instance;
        return session != null && !string.IsNullOrEmpty(session.ParticipantId) ? session.ParticipantId : Unknown;
    }
}
