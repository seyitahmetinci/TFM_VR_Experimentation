using System;
using System.Collections;
using TFM.Shooter;
using UnityEngine;
using UnityEngine.Serialization;

// Starts after SceneRigInstaller_Shooter, so the player's head exists when the first target is placed
[DefaultExecutionOrder(100)]
public class ObjetivosManager : MonoBehaviour
{
    public static ObjetivosManager Instance { get; private set; }
    public int Score { get; private set; }
    public event Action<int> ScoreChanged;
    public event Action TargetSpawned;
    public event Action<DespawnReason, Vector3> TargetDespawned;

    [Header("Target Settings")]
    [Tooltip("The one target; it is moved to a new place around the player each time it appears.")]
    [SerializeField] private Target target;

    [Tooltip("How far from the player's head the target appears, in metres. Always the same.")]
    [SerializeField] private float targetDistance = 13f;

    [Tooltip("Height of the floor in the scene. The target is never placed lower than this, so it does not go into the floor.")]
    [SerializeField] private float floorHeight = 0f;

    [Tooltip("How far (at least, in degrees) each target must be from the previous one, seen from the player.")]
    [SerializeField] private float minimumDegreesFromPrevious = 45f;

    [FormerlySerializedAs("tiempoRespawn")]
    [SerializeField] private float respawnSeconds = 4f;

    [Header("Log Settings")]
    [Tooltip("Base name for the log file, without extension.")]
    [SerializeField] private string logFileBaseName = "reaction-time";

    [Tooltip("Folder for the log file. If empty, uses Application.persistentDataPath.")]
    [SerializeField] private string customLogDirectory;

    private TargetSpawner spawner;
    private TargetDirectionPicker directionPicker;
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

        // The seed is shown in the console so a round can be repeated with the same targets
        int seed = Environment.TickCount;
        var random = new System.Random(seed);
        Debug.Log($"[ObjetivosManager] Random seed: {seed}");
        directionPicker = new TargetDirectionPicker(minimumDegreesFromPrevious, () => (float)random.NextDouble());

        StartCoroutine(StartSpawningWhenTheHeadIsStill());
    }

    private void Update() => spawner?.Update(Time.time);

    // The Desktop player falls to the floor for a moment after it appears. The first target waits
    // for that, otherwise it would be placed at the height of the head while it is still falling
    private IEnumerator StartSpawningWhenTheHeadIsStill()
    {
        const float StillMetresPerFrame = 0.005f;
        const int StillFramesNeeded = 5;
        const float MaxWaitSeconds = 2f;

        float startedWaiting = Time.time;
        float lastHeight = float.NaN;
        int stillFrames = 0;

        while (stillFrames < StillFramesNeeded && Time.time - startedWaiting < MaxWaitSeconds)
        {
            yield return null;

            if (Camera.main == null) break; // nobody to wait for, GetHeadPosition explains it

            float height = Camera.main.transform.position.y;
            stillFrames = Mathf.Abs(height - lastHeight) < StillMetresPerFrame ? stillFrames + 1 : 0;
            lastHeight = height;
        }

        if (stillFrames < StillFramesNeeded && Camera.main != null)
            Debug.LogWarning("[ObjetivosManager] The head did not stop moving after 2 s: the first target is placed anyway.");

        spawner = new TargetSpawner(respawnSeconds);
        spawner.Spawned += OnTargetSpawned;
        spawner.Despawned += OnTargetDespawned;
        spawner.Start(Time.time);
    }

    private void OnDestroy() => logger?.GameEnded(Score, DateTime.Now);

    private string GetGameModeName()
    {
        if (GameSettings.Instance == null) return "Unknown";
        return GameSettings.Instance.CurrentMode == GameMode.VR ? "VR" : "Desktop";
    }

    private void HandleHit() => spawner?.HandleHit(Time.time);

    private void OnTargetSpawned()
    {
        // On a circle around the head, at the height of the head, so every target is at eye level
        // (only a head lower than half the target raises it, so that it does not go into the floor)
        Vector3 head = GetHeadPosition();
        float degrees = directionPicker.Next();
        Vector3 direction = Quaternion.Euler(0f, degrees, 0f) * Vector3.forward;

        Vector3 position = head + direction * targetDistance;
        position.y = TargetHeight.CentreHeight(head.y, GetTargetHalfHeight(), floorHeight);

        target.transform.SetPositionAndRotation(position, Quaternion.LookRotation(direction));
        target.gameObject.SetActive(true);
        logger.TargetSpawned(target.name); // the line keeps the shape it had when it carried the marker name
        TargetSpawned?.Invoke();
    }

    // Half the height of the target as it is drawn (its middle is the point that is placed)
    private float GetTargetHalfHeight()
    {
        var targetRenderer = target.GetComponentInChildren<Renderer>(true);
        return targetRenderer != null ? targetRenderer.bounds.extents.y : 0f;
    }

    private static Vector3 GetHeadPosition()
    {
        if (Camera.main != null) return Camera.main.transform.position;

        Debug.LogWarning("[ObjetivosManager] No main camera: the target is placed around the origin at 1.6 m (testing only).");
        return new Vector3(0f, 1.6f, 0f);
    }

    private void OnTargetDespawned(DespawnReason reason, float secondsVisible)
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