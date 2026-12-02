using UnityEngine;

public class GameOverLogger : MonoBehaviour
{
    void Start()
    {
        if (ParticipantSession.Instance == null || SceneTracker.Instance == null)
            return;

        var game = SceneTracker.Instance.PreviousGame;

        // None means a game forgot to set PreviousGame: keep the old text so the log still has its lines.
        string prev = game == GameType.None ? SceneTracker.Instance.PreviousScene : GameScenes.NameOf(game);
        string line = $"[GameOver] From scene '{prev}' - ";

        switch (game)
        {
            case GameType.Shooter:
                line += $"Score = {SceneTracker.Instance.shooterScore}";
                break;

            case GameType.ObstacleCourse:
                line += $"Time = {SceneTracker.Instance.obstacleCourseTime:F1}s, " +
                        $"Success = {SceneTracker.Instance.obstacleCourseSuccessRate:F1}%";
                break;

            case GameType.Puzzle:
                line += $"Time = {SceneTracker.Instance.puzzleTime:F1}s, " +
                        $"Accuracy = {SceneTracker.Instance.puzzleAccuracy:F1}%";
                break;

            case GameType.Navigation:
                // Details are in NavigationParticipantLog blocks (same pattern as shooter + ObjetivosManager).
                line += $"Guided = {SceneTracker.Instance.navigationRound1Seconds:F3}s, " +
                        $"Unguided = {SceneTracker.Instance.navigationRound2Seconds:F3}s";
                break;

            default:
                Debug.LogWarning($"[GameOverLogger] No game was recorded ({game}); the log line says 'Unknown scene.'");
                line += "Unknown scene.";
                break;
        }

        ParticipantSession.Instance.AppendLog(line);
        ParticipantSession.Instance.AppendLog("Session finished.\n");
    }
}
