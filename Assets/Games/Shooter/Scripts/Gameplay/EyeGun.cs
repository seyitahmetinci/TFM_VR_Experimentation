using TFM.Shooter;
using UnityEngine;
using UnityEngine.XR.Management;

/// <summary>
/// A gun that shoots where the player looks: when the gaze rests on a target, a bullet is fired
/// along the gaze, at most once per cooldown. Version 4 of the Shooter (VR with eye tracking).
/// Based on the EyeTrackingShooter of the SteamVR branch.
/// </summary>
public class EyeGun : Gun
{
    private const float StatusCheckSeconds = 1f;

    [Tooltip("The VR camera. The gaze starts here. If empty, the main camera is used.")]
    [SerializeField] private Transform head;

    [Tooltip("How far the player can look at a target from.")]
    [SerializeField] private float maxDistance = 100f;

    [SerializeField] private LayerMask layerMask = ~0;

    [SerializeField] private float secondsBetweenShots = 1f;

    [Tooltip("How the eyes are read. SRanipal needs the SRanipal runtime of the Vive Pro Eye; OpenXR needs a runtime that offers eye gaze. HeadDirectionForTesting does not use the eyes: the gun shoots what the head points at.")]
    [SerializeField] private GazeSourceKind gazeSourceKind = GazeSourceKind.SRanipal;

    public enum GazeSourceKind { SRanipal, OpenXR, HeadDirectionForTesting }

    private IGazeSource gazeSource;
    private EyeShotRule shotRule;
    private string lastStatus;

    protected override void Start()
    {
        base.Start(); // creates the bullet pool

        if (head == null && Camera.main != null) head = Camera.main.transform;
        if (head == null)
        {
            Debug.LogError("[EyeGun] No head camera found, the gun cannot aim.");
            return;
        }

        gazeSource = CreateGazeSource();
        if (gazeSourceKind == GazeSourceKind.HeadDirectionForTesting) Debug.LogWarning("[EyeGun] Testing mode: the eye tracker is NOT used.");

        shotRule = new EyeShotRule(secondsBetweenShots);

        // The eye tracker needs some time to start, so its status is checked again and again
        InvokeRepeating(nameof(LogStatusIfItChanged), 0f, StatusCheckSeconds);
    }

    private void Update()
    {
        if (head == null) return;
        if (!gazeSource.TryGetGazeDirection(out Vector3 gazeDirection)) return;

        bool lookingAtTarget = IsLookingAtTarget(head.position, gazeDirection);
        if (!shotRule.TryShoot(Time.time, lookingAtTarget)) return;

        BulletSpawnPoint.SetPositionAndRotation(head.position, Quaternion.LookRotation(gazeDirection));
        Shoot();
    }

    private void OnDestroy()
    {
        (gazeSource as System.IDisposable)?.Dispose();
    }

    private IGazeSource CreateGazeSource()
    {
        switch (gazeSourceKind)
        {
            case GazeSourceKind.OpenXR: return new OpenXRGazeSource(head);
            case GazeSourceKind.HeadDirectionForTesting: return new HeadForwardGazeSource(head);
            default: return new SRanipalGazeSource(head);
        }
    }

    private bool IsLookingAtTarget(Vector3 origin, Vector3 direction)
    {
        return Physics.Raycast(origin, direction, out RaycastHit hit, maxDistance, layerMask, QueryTriggerInteraction.Ignore)
               && hit.collider.TryGetComponent<IShootable>(out _);
    }

    // Written to the console so it is clear at the lab whether the eye tracker works, and with which XR loader
    private void LogStatusIfItChanged()
    {
        string status = gazeSource.Status;
        if (status == lastStatus) return;

        lastStatus = status;
        var loader = XRGeneralSettings.Instance?.Manager?.activeLoader;
        Debug.Log($"[EyeGun] Eye tracker: {status}. XR loader: {(loader != null ? loader.name : "none")}");
    }
}
