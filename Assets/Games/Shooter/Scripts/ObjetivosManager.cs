using System;
using TFM.Shooter;
using UnityEngine;

[DefaultExecutionOrder(100)]   // start after ActivateObjectOnStart has switched on the version
public class ObjetivosManager : MonoBehaviour
{
    public static ObjetivosManager Instance { get; private set; }
    public int Score { get; private set; }
    public event Action<int> ScoreChanged;

    [Header("Target Settings")]
    [SerializeField] private float tiempoRespawn = 4f;

    [Header("Log Settings")]
    [Tooltip("Base name for the log file, without extension.")]
    [SerializeField] private string logFileBaseName = "reaction-time";

    [Tooltip("Folder for the log file. If empty, uses Application.persistentDataPath.")]
    [SerializeField] private string customLogDirectory;

    private Target[] objetivos;
    private TargetSpawner spawner;
    private ShooterLogger logger;

    private void Awake() => Instance = this;

    private void Start()
    {
        objetivos = FindObjectsByType<Target>();

        foreach (var target in objetivos)
        {
            target.WasHit += HandleHit;
            target.gameObject.SetActive(false);
        }

        var logFile = new LogFile(GetLogDirectory(), logFileBaseName, DateTime.Now,
            message => Debug.LogError("[ObjetivosManager] " + message));
        if (logFile.FilePath != null) Debug.Log($"[ObjetivosManager] Log file created at: {logFile.FilePath}");

        logger = new ShooterLogger(logFile.AppendLine, AppendLogToSession);
        logger.GameStarted(GetGameModeName(), DateTime.Now);

        if (objetivos.Length == 0)
        {
            Debug.LogWarning("[ObjetivosManager] No targets found to spawn.");
            return;
        }

        spawner = new TargetSpawner(
            targetCount: objetivos.Length,
            respawnSeconds: tiempoRespawn,
            chooseTargetIndex: count => UnityEngine.Random.Range(0, count));
        spawner.Spawned += OnTargetSpawned;
        spawner.Despawned += OnTargetDespawned;
        spawner.Start(Time.time);
    }

    private void Update() => spawner?.Update(Time.time);

    private void OnDestroy() => logger?.GameEnded(Score, DateTime.Now);

    private string GetGameModeName()
    {
        if (GameSettings.Instance == null) return "Unknown";
        return GameSettings.Instance.CurrentMode == GameMode.VR ? "VR" : "Desktop";
    }

    private void HandleHit() => spawner?.HandleHit(Time.time);

    private void OnTargetSpawned(int index)
    {
        Target target = objetivos[index];
        target.gameObject.SetActive(true);
        logger.TargetSpawned(target.name);
    }

    private void OnTargetDespawned(int index, DespawnReason reason, float secondsVisible)
    {
        Target target = objetivos[index];
        target.gameObject.SetActive(false);

        if (reason == DespawnReason.Hit)
        {
            logger.TargetHit(secondsVisible);
            Score++;
            ScoreChanged?.Invoke(Score);
        }
        else
        {
            logger.TargetMissed();
        }
    }

    private string GetLogDirectory()
    {
        return string.IsNullOrWhiteSpace(customLogDirectory)
            ? Application.persistentDataPath
            : customLogDirectory;
    }

    private void AppendLogToSession(string line)
    {
        if (ParticipantSession.Instance != null) ParticipantSession.Instance.AppendLog(line);
    }
}