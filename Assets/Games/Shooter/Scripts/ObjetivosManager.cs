using System;
using TFM.Shooter;
using UnityEngine;
using UnityEngine.Serialization;

public class ObjetivosManager : MonoBehaviour
{
    public static ObjetivosManager Instance { get; private set; }
    public int Score { get; private set; }
    public event Action<int> ScoreChanged;
    public event Action<Target> TargetSpawned;
    public event Action<DespawnReason, Vector3> TargetDespawned;

    [Header("Target Settings")]
    [Tooltip("The one target; it is moved to a spawn point each time it appears.")]
    [SerializeField] private Target target;

    [Tooltip("The places where the target can appear. The log uses the name of the spawn point.")]
    [SerializeField] private Transform[] spawnPoints;

    [FormerlySerializedAs("tiempoRespawn")]
    [SerializeField] private float respawnSeconds = 4f;

    [Header("Log Settings")]
    [Tooltip("Base name for the log file, without extension.")]
    [SerializeField] private string logFileBaseName = "reaction-time";

    [Tooltip("Folder for the log file. If empty, uses Application.persistentDataPath.")]
    [SerializeField] private string customLogDirectory;

    private TargetSpawner spawner;
    private ShooterLogger logger;

    private void Awake() => Instance = this;

    private void Start()
    {
        target.WasHit += HandleHit;
        target.gameObject.SetActive(false);

        var logFile = new LogFile(GetLogDirectory(), logFileBaseName, DateTime.Now,
            message => Debug.LogError("[ObjetivosManager] " + message));
        if (logFile.FilePath != null) Debug.Log($"[ObjetivosManager] Log file created at: {logFile.FilePath}");

        logger = new ShooterLogger(logFile.AppendLine, AppendLogToSession);
        logger.GameStarted(GetGameModeName(), DateTime.Now);

        if (spawnPoints.Length == 0)
        {
            Debug.LogWarning("[ObjetivosManager] No spawn points to spawn the target at.");
            return;
        }

        spawner = new TargetSpawner(
            targetCount: spawnPoints.Length,
            respawnSeconds: respawnSeconds,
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
        Transform spawnPoint = spawnPoints[index];
        target.transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);
        target.gameObject.SetActive(true);
        logger.TargetSpawned(spawnPoint.name);
        TargetSpawned?.Invoke(target);
    }

    private void OnTargetDespawned(int index, DespawnReason reason, float secondsVisible)
    {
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

        TargetDespawned?.Invoke(reason, target.transform.position);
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