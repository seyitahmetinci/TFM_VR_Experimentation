using UnityEngine;

/// <summary>
/// PlayerPrefs key written when the player confirms START on the navigation lobby (UI_TeleportF).
/// The maze is not chosen there: every run builds its own random maze.
/// </summary>
public static class NavigationLobbyPrefs
{
    public const string GuideModeKey = "nav_lobby_guide_mode";

    /// <summary>Saved when START is pressed; guide mode is 0 Roadline, 1 Agent, 2 Verbal.</summary>
    public static void Save(int guideModeIndex)
    {
        PlayerPrefs.SetInt(GuideModeKey, guideModeIndex);
        PlayerPrefs.Save();
    }

    public static bool TryGet(out int guideModeIndex)
    {
        guideModeIndex = PlayerPrefs.GetInt(GuideModeKey, -1);
        return guideModeIndex >= 0;
    }

    /// <summary>0 Roadline, 1 Agent, 2 Verbal — matches UI order.</summary>
    public static string GetGuideModeDisplayName(int guideModeIndex)
    {
        string[] labels = { "Roadline", "Humanoid agent", "Verbal agent" };
        if (guideModeIndex >= 0 && guideModeIndex < labels.Length)
            return labels[guideModeIndex];
        if (guideModeIndex >= 0)
            return $"Mode {guideModeIndex}";
        return "Unknown";
    }
}
