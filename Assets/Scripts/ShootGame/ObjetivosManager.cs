using System;
using System.IO;
using TFM.Shooter;
using UnityEngine;

public class ObjetivosManager : MonoBehaviour
{
    public static ObjetivosManager Instance;

    [Header("Target Settings")]
    public string tagToFind = "Disparable";
    public float tiempoRespawn = 4f;

    [Header("Log Settings")]
    [Tooltip("Base name for the log file, without extension.")]
    public string logFileBaseName = "reaction-time";

    [Tooltip("Optional ABSOLUTE directory path. If empty, uses Application.persistentDataPath.")]
    public string customLogDirectory;

    private GameObject[] objetivos;

    private TargetSpawner spawner;
    private ShooterLogger logger;
  
    public int puntos = 0;
    private string logPath;
    private int nlogs = 1;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        objetivos = GameObject.FindGameObjectsWithTag(tagToFind);
        Debug.Log("Objetivos encontrados: " + objetivos.Length);

        PrintAllTaggedObjectNames();
        DisableAllTaggedObjects();

        InitLogFile();   // <- prepare local log file
        InitSessionLog(); // <- also log to ParticipantSession

        logger = new ShooterLogger(AppendLogToFile, AppendLogToSession);

        if (objetivos.Length > 0)
        {
            spawner = new TargetSpawner(targetCount: objetivos.Length, respawnSeconds: tiempoRespawn,
                chooseTargetIndex: count => UnityEngine.Random.Range(0, count));
            spawner.Spawned += OnTargetSpawned;
            spawner.Despawned += OnTargetDespawned;
            spawner.Start(Time.time);
        }
        else
        {
            Debug.LogWarning("[ObjetivosManager] No objetivos found to spawn.");
        }
        
    }

    private void AppendLogToFile(string line)
    {
        if (string.IsNullOrEmpty(logPath)) return;

        try
        {
            File.AppendAllText(logPath, line + "\n");
        }
        catch (Exception ex)
        {
            Debug.LogError("[ObjetivosManager] Error writing log: " + ex);
        }
    }

    private void AppendLogToSession(string line)
    {
        if (ParticipantSession.Instance == null) 
            return;

        ParticipantSession.Instance.AppendLog(line);
    }


    /// <summary>
    /// Write a header to ParticipantSession log for shooter game details
    /// </summary>
    void InitSessionLog()
    {
        if (ParticipantSession.Instance == null) return;

        // Get current game mode
        string gameMode = "Unknown";
        if (GameSettings.Instance != null)
        {
            gameMode = GameSettings.Instance.CurrentMode == GameMode.VR ? "VR" : "Desktop";
        }

        ParticipantSession.Instance.AppendLog("");
        ParticipantSession.Instance.AppendLog("=== Shooter Game - Reaction Time Log ===");
        ParticipantSession.Instance.AppendLog($"Mode: {gameMode}");
        ParticipantSession.Instance.AppendLog($"Started: {DateTime.Now:G}");
        ParticipantSession.Instance.AppendLog("");
    }

    void Update()
    {
        spawner?.Update(Time.time);
    }

    public void HandleHit()
    {
        spawner?.HandleHit(Time.time);
    }

    // -------------------- SPAWN / DESPAWN --------------------
    private void OnTargetSpawned(int index)
    {
        GameObject obj = objetivos[index];
        obj.SetActive(true);

        if (nlogs < 16)
        {
            SafeAppendLog($"Spawned object {nlogs}: {obj.name}");
            nlogs++;
        }
        Debug.Log("Objeto activado: " + obj.name);
    }

    private void OnTargetDespawned(int index, DespawnReason reason, float secondsVisible)
    {
        GameObject obj = objetivos[index];
        obj.SetActive(false);

        if (reason == DespawnReason.Hit)
        {
            SafeAppendLog($"Reaction time: {secondsVisible:F3} seconds");
            SafeAppendLog("");   // blank line
            puntos++;
        }
        else
        {
            SafeAppendLog("Manual despawn");
            SafeAppendLog("");
        }

        Debug.Log("Objeto desactivado: " + obj.name);
    }

    // -------------------- LOGGING --------------------

    void InitLogFile()
    {
        try
        {
            // choose directory
            string dir = string.IsNullOrWhiteSpace(customLogDirectory)
                ? Application.persistentDataPath      // default safe location
                : customLogDirectory;

            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
                Debug.Log($"[ObjetivosManager] Created log directory: {dir}");
            }

            string baseName = string.IsNullOrWhiteSpace(logFileBaseName)
                ? "reaction-time"
                : logFileBaseName.Trim();

            string timestamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");
            string fileName = $"{baseName}-{timestamp}.txt";

            logPath = Path.Combine(dir, fileName);

            File.WriteAllText(logPath, "Reaction time Log Inmersive\n");
            File.AppendAllText(logPath, $"Created: {DateTime.Now:G}\n");
            File.AppendAllText(logPath, "=====================================\n\n");

            Debug.Log($"[ObjetivosManager] Log file created at: {logPath}");
        }
        catch (Exception ex)
        {
            Debug.LogError("[ObjetivosManager] Error creating log file: " + ex);
            logPath = null;
        }
    }

    void SafeAppendLog(string line)
    {
        // Write to local detailed log file
        if (!string.IsNullOrEmpty(logPath))
        {
            try
            {
                File.AppendAllText(logPath, line + "\n");
            }
            catch (Exception ex)
            {
                Debug.LogError("[ObjetivosManager] Error writing log: " + ex);
            }
        }

        // Also write to ParticipantSession log (main session log)
        if (ParticipantSession.Instance != null && !string.IsNullOrEmpty(line))
        {
            ParticipantSession.Instance.AppendLog(line);
        }
    }

    // -------------------- HELPERS --------------------

    public void PrintAllTaggedObjectNames()
    {
        foreach (GameObject obj in objetivos)
        {
            Debug.Log("Tagged Object: " + obj.name);
        }
    }

    void DisableAllTaggedObjects()
    {
        foreach (GameObject obj in objetivos)
        {
            obj.SetActive(false);
        }
    }

    public void EnableAllTaggedObjects()
    {
        foreach (GameObject obj in objetivos)
        {
            obj.SetActive(true);
        }
    }

    public bool IsAnyObjectActive()
    {
        foreach (GameObject obj in objetivos)
        {
            if (obj.activeSelf)
                return true;
        }
        return false;
    }

    /// <summary>
    /// Called when scene ends - write summary to session log
    /// </summary>
    void OnDestroy()
    {
        if (ParticipantSession.Instance != null)
        {
            ParticipantSession.Instance.AppendLog("");
            ParticipantSession.Instance.AppendLog($"=== Shooter Game Ended ===");
            ParticipantSession.Instance.AppendLog($"End time: {DateTime.Now:G}");
            ParticipantSession.Instance.AppendLog($"Final Score: {puntos}");
            ParticipantSession.Instance.AppendLog($"Total Spawns: {nlogs - 1}");
            ParticipantSession.Instance.AppendLog("");
        }
    }
}