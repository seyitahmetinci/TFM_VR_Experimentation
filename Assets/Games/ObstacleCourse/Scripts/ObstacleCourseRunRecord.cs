using System;
using System.Globalization;
using System.IO;
using UnityEngine;

// One line per Obstacle Course run: when, who, which version and in which mode.
// It is a separate file so that the text of the course log stays the same.
public static class ObstacleCourseRunRecord
{
    private const string FileName = "ObstacleCourse-runs.txt";
    private const string Header = "date and time | participant | version | mode\n";
    private const string Unknown = "Unknown";

    public static void Write()
    {
        string path = Path.Combine(Application.dataPath, FileName);
        string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        string line = $"{time} | {Participant()} | {Version()} | {Mode()}\n";

        try
        {
            if (!File.Exists(path)) File.WriteAllText(path, Header);
            File.AppendAllText(path, line);
        }
        catch (Exception ex)
        {
            Debug.LogError("Could not write the Obstacle Course run record: " + ex.Message);
        }
    }

    private static string Participant()
    {
        ParticipantSession session = ParticipantSession.Instance;
        return session != null && !string.IsNullOrEmpty(session.ParticipantId) ? session.ParticipantId : Unknown;
    }

    // The Room menu saves the chosen version under this key.
    private static string Version()
    {
        string version = PlayerPrefs.GetString("ObjectToActivate", "");
        return version.Length > 0 ? version : Unknown;
    }

    private static string Mode()
    {
        if (GameSettings.Instance == null) return Unknown;
        return GameSettings.Instance.CurrentMode == GameMode.VR ? "VR" : "Desktop";
    }
}
