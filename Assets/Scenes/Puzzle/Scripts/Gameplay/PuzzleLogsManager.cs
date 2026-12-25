using System;
using System.IO;
using TFM.Puzzle;
using UnityEngine;

/// <summary>
/// The Puzzle log of the scene. What is written, and when, is decided by <see cref="PuzzleLogger"/> (plain C#);
/// this component gives it the time, checks the names it is given, and appends the lines to the log file
/// of this run (every run has its own file, see <see cref="RunLogFile"/>).
/// The method names stay in Spanish because the stands, the grabbers and the check button call them.
/// </summary>
public class PuzzleLogsManager : MonoBehaviour
{
    public static PuzzleLogsManager Instance;

    [Header("Log settings")]
    [Tooltip("Folder of the logs, for example Assets/Logs/3-PuzzleSceneLogs. See LogFolder.")]
    [SerializeField] private string customLogsPath = "";

    private string path;
    private PuzzleLogger logger;
    private float gameStartedAt;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        CreateLogFile();
        ParticipantLogBlock.WriteStart("Puzzle", RunLogFile.Version(), Path.GetFileName(path));
        PuzzleRunRecord.Write(Path.GetDirectoryName(path));
        StartGame();
    }

    private void StartGame()
    {
        // One stand for each hat of the puzzle
        int standCount = FindObjectsByType<HatStandTrigger>(FindObjectsInactive.Exclude).Length;

        gameStartedAt = Time.time;
        logger = new PuzzleLogger(AppendLine, standCount);
        logger.GameStarted(DateTime.Now, Time.time);
    }

    public void LogHatGrabbed(string hatName)
    {
        if (string.IsNullOrEmpty(hatName))
        {
            Debug.LogWarning("PuzzleLogsManager: tried to log a grab with an empty hat name.");
            return;
        }

        logger?.HatGrabbed(hatName, Time.time);
    }

    public void LogHatReleased(string hatName)
    {
        if (string.IsNullOrEmpty(hatName))
        {
            Debug.LogWarning("PuzzleLogsManager: tried to log a release with an empty hat name.");
            return;
        }

        logger?.HatReleased(hatName, Time.time);
    }

    public void LogClueShown(string hatName)
    {
        if (string.IsNullOrEmpty(hatName))
        {
            Debug.LogWarning("PuzzleLogsManager: tried to log a hint with an empty hat name.");
            return;
        }

        logger?.ClueShown(hatName, Time.time);
    }

    public void LogCorrectPlacement(string hatName, string standName)
    {
        if (string.IsNullOrEmpty(hatName) || string.IsNullOrEmpty(standName))
        {
            Debug.LogWarning($"PuzzleLogsManager: tried to log a correct placement with an empty name. Hat: '{hatName}', stand: '{standName}'");
            return;
        }

        logger?.HatPlacedCorrectly(hatName, standName, Time.time);
    }

    public void LogWrongPlacement(string hatName, string standName)
    {
        if (string.IsNullOrEmpty(hatName) || string.IsNullOrEmpty(standName))
        {
            Debug.LogWarning($"PuzzleLogsManager: tried to log a wrong placement with an empty name. Hat: '{hatName}', stand: '{standName}'");
            return;
        }

        logger?.HatPlacedWrongly(hatName, standName, Time.time);
    }

    public void LogHatRemoved(string hatName, string standName)
    {
        if (string.IsNullOrEmpty(hatName) || string.IsNullOrEmpty(standName))
        {
            Debug.LogWarning($"PuzzleLogsManager: tried to log a removal with an empty name. Hat: '{hatName}', stand: '{standName}'");
            return;
        }

        logger?.HatRemoved(hatName, standName, Time.time);
    }

    public void LogPuzzleCompleted()
    {
        logger?.PuzzleCompleted(DateTime.Now, Time.time);
    }

    public void GetStatistics(out int totalAttempts, out int totalCorrect, out int totalMistakes, out float totalTime)
    {
        totalAttempts = logger != null ? logger.TotalAttempts : 0;
        totalCorrect = logger != null ? logger.CorrectCount : 0;
        totalMistakes = logger != null ? logger.ErrorCount : 0;
        totalTime = Time.time - gameStartedAt;
    }

    // The function the logger writes its lines with
    private void AppendLine(string line)
    {
        try
        {
            File.AppendAllText(path, line + "\n");
            Debug.Log($"LOG: {line}");
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error al escribir en el log: {ex.Message}");
        }
    }

    private void CreateLogFile()
    {
        string folder = LogFolder.Get(customLogsPath);
        path = Path.Combine(folder, RunLogFile.NameFor("Puzzle", DateTime.Now));

        Debug.Log("Puzzle log file path: " + path);

        try
        {
            Directory.CreateDirectory(folder);

            File.WriteAllText(path, $"PUZZLE GAME - Log de Actividad\n");
            File.AppendAllText(path, $"Creado el: {DateTime.Now}\n");
            File.AppendAllText(path, $"=========================================\n\n");
            Debug.Log("Puzzle log file creado en: " + path);
        }
        catch (Exception ex)
        {
            Debug.LogError("Could not create the puzzle log: " + ex.Message);
        }
    }
}
