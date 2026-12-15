using System;

// The name of the log file of one run of a game: Game(participant)-yyyyMMdd-HHmmss-log.txt.
// It is the same pattern as the session file of the participant, Participant(id)-yyyyMMdd-HHmmss-log.txt,
// so every run has its own file and the name says whose run it is and when it started.
public static class RunLogFile
{
    private const string UnknownParticipant = "Unknown";

    public static string NameFor(string game, DateTime startedAt)
    {
        return $"{game}({ParticipantId()})-{startedAt:yyyyMMdd-HHmmss}-log.txt";
    }

    // The participant who logged in at the start menu, "Unknown" when nobody did (e.g. a scene opened from the editor)
    public static string ParticipantId()
    {
        ParticipantSession session = ParticipantSession.Instance;
        return session != null && !string.IsNullOrEmpty(session.ParticipantId) ? session.ParticipantId : UnknownParticipant;
    }
}
