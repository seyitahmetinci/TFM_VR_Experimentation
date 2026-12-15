using System;

// What every game writes into the participant's session file when a run starts, the same for all games:
//
//   === Puzzle ===
//   Mode: Desktop
//   Version: V1_Corta_Distancia
//   Started: 15/12/2026 12:54:39
//   Run log: Puzzle(P1)-20261215-125439-log.txt
//
// Then, when the game is over, the game over screen adds its [GameOver] line with the result.
// What happens during the run goes only into the run's own file in the game's folder (the "Run log").
public static class ParticipantLogBlock
{
    // walkingMethod only for the games that have one (empty is not written);
    // runLogFileName is empty for a game without a log file of its own
    public static void WriteStart(string game, string version, string runLogFileName, string walkingMethod = "")
    {
        ParticipantSession session = ParticipantSession.Instance;
        if (session == null) return;

        session.AppendLog("");
        session.AppendLog($"=== {game} ===");
        session.AppendLog($"Mode: {RunLogFile.Mode()}");
        session.AppendLog($"Version: {version}");
        if (!string.IsNullOrEmpty(walkingMethod)) session.AppendLog($"Walking method: {walkingMethod}");
        session.AppendLog($"Started: {DateTime.Now:G}");
        if (!string.IsNullOrEmpty(runLogFileName)) session.AppendLog($"Run log: {runLogFileName}");
        session.AppendLog("");
    }
}
