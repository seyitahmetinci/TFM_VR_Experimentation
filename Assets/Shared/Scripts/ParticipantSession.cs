using System;
using System.IO;
using UnityEngine;

public class ParticipantSession : MonoBehaviour
{
    public static ParticipantSession Instance { get; private set; }

    public string ParticipantId { get; private set; }

    [Header("Log File Settings")]
    [Tooltip("Folder for the participant files, e.g. Assets/Logs/0-StartMenuLogs. See LogFolder.")]
    [SerializeField] private string customLogDirectory;

    string logFilePath;
    bool logInitialized;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Called once on the login scene when the player presses Save
    public void SetParticipant(string id)
    {
        ParticipantId = string.IsNullOrWhiteSpace(id) ? "Unknown" : id.Trim();
        InitLogFileIfNeeded();
    }

    // Called when the participant has finished the experiment. The next login then starts a new file
    // instead of writing into this participant's one.
    public void EndParticipant()
    {
        ParticipantId = null;
        logFilePath = null;
        logInitialized = false;
    }

    void InitLogFileIfNeeded()
    {
        if (logInitialized) return;

        // --- choose directory ---
        string dir = LogFolder.Get(customLogDirectory);

        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        // --- build file name: Participant(id)-yyyyMMdd-HHmmss-log.txt ---
        string timestamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");
        string fileName = $"Participant({ParticipantId})-{timestamp}-log.txt";

        logFilePath = Path.Combine(dir, fileName);

        // --- header ---
        File.WriteAllText(logFilePath,
            $"Participant: {ParticipantId}\n" +
            $"Session start: {DateTime.Now:G}\n" +
            "=========================================\n\n");

        logInitialized = true;

        Debug.Log($"[ParticipantSession] Log file created at: {logFilePath}");
    }

    public void AppendLog(string line)
    {
        InitLogFileIfNeeded();
        File.AppendAllText(logFilePath, line + "\n");
        Debug.Log($"[ParticipantSession] {line}");
    }
}
