/// <summary>
/// What Navigation writes into the participant's session file when a run starts: the same block as every game
/// (see <see cref="ParticipantLogBlock"/>). Its version is the guide mode chosen in the lobby and the seed of the maze built for this run.
/// Navigation has no log file of its own: its details go to the database.
/// </summary>
public static class NavigationParticipantLog
{
    public static void LogSessionStart(int guideModeIndex, int mazeSeed)
    {
        string version = $"{NavigationLobbyPrefs.GetGuideModeDisplayName(guideModeIndex)}, maze seed {mazeSeed}";
        ParticipantLogBlock.WriteStart("Navigation", version, "");
    }
}
