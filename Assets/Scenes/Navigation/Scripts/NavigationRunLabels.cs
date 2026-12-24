using Newtonsoft.Json.Linq;
using VRLogger;

/// <summary>
/// Puts the real run into the labels of the database records: the participant who logged in, the guide chosen in the
/// lobby and the kind of maze. Without this every run is saved with the labels of the profile in the scene
/// (always the same user, PathLine and Maze1). Call it before the logger starts the session.
/// </summary>
public static class NavigationRunLabels
{
    // The names the study already used for the three guides: Roadline, Agent, Verbal
    static readonly string[] independentVariables = { "PathLine", "Bot", "Audio" };

    // Every run builds its own maze; the seed of each one is in the NAVIGATION_MAZE event
    const string MapName = "Random";

    public static void Apply(int guideMode)
    {
        ExperimentConfig experimentConfig = ExperimentConfig.Instance;
        JObject config = experimentConfig != null ? experimentConfig.GetConfig() : null;

        if (config == null || guideMode < 0 || guideMode >= independentVariables.Length)
            return;

        config["session"]["independent_variable"] = independentVariables[guideMode];
        config["session"]["map_name"] = MapName;

        // One participant per run; the logger saves it as "<group>_<participant>"
        config["participants"]["order"] = new JArray(RunLogFile.ParticipantId());
        config["participants"]["count"] = 1;

        if (ParticipantFlowController.Instance != null)
            ParticipantFlowController.Instance.RefreshSettings();
    }
}
