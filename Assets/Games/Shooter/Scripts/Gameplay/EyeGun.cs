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

    [Tooltip("Testing only: look straight ahead instead of using the eye tracker, so the gun shoots what the head points at.")]
    [SerializeField] private bool useHeadDirectionInstead;

    private IGazeSource gazeSource;
    private EyeShotRule shotRule;
    private string lastStatus;

    protected override void Start()
    {
        base.Start(); // creates the bullet pool

        if (head == null && Camera.main != null) head = Camera.main.transform;
        if (head == null) Debug.LogError("[EyeGun] No head camera found, the gun cannot aim.");

        gazeSource = useHeadDirectionInstead ? new HeadForwardGazeSource() : new SRanipalGazeSource();
        if (useHeadDirectionInstead) Debug.LogWarning("[EyeGun] Testing mode: the eye tracker is NOT used.");

        shotRule = new EyeShotRule(secondsBetweenShots);

        // The eye tracker needs some time to start, so its status is checked again and again
        InvokeRepeating(nameof(LogStatusIfItChanged), 0f, StatusCheckSeconds);
    }

    private void Update()
    {
        if (head == null) return;
        if (!gazeSource.TryGetGazeDirection(out Vector3 gazeInHeadSpace)) return;

        Vector3 gazeDirection = head.TransformDirection(gazeInHeadSpace);
        bool lookingAtTarget = IsLookingAtTarget(head.position, gazeDirection);
        if (!shotRule.TryShoot(Time.time, lookingAtTarget)) return;

        BulletSpawnPoint.SetPositionAndRotation(head.position, Quaternion.LookRotation(gazeDirection));
        Shoot();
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
