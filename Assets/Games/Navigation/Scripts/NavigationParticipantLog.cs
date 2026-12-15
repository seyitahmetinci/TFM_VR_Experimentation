/// <summary>
/// What Navigation writes into the participant's session file when a run starts: the same block as every game
/// (see <see cref="ParticipantLogBlock"/>). Its version is the guide mode and the maze chosen in the lobby.
/// Navigation has no log file of its own: its details go to the database.
/// </summary>
public static class NavigationParticipantLog
{
    public static void LogSessionStart(int guideModeIndex, int mazeIndex)
    {
        string version = $"{NavigationLobbyPrefs.GetGuideModeDisplayName(guideModeIndex)}, {NavigationLobbyPrefs.GetMazeDisplayName(mazeIndex)}";
        ParticipantLogBlock.WriteStart("Navigation", version, "");
    }
}
