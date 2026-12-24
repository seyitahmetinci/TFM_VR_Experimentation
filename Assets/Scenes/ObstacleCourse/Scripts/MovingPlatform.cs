using TFM.ObstacleCourse;
using UnityEngine;

/// <summary>
/// A platform that slides to and fro between the place where it is put and a second place, waiting at
/// each end. A player standing on it is carried along, because a character controller does not follow
/// the ground by itself.
/// </summary>
[RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
public class MovingPlatform : MonoBehaviour
{
    // A body counts as standing on the platform when its feet are within this distance of the top
    private const float FeetBelowTop = 0.1f;
    private const float FeetAboveTop = 0.3f;

    [Tooltip("How far the platform slides from where it is put, along the world axes, in metres.")]
    [SerializeField] private Vector3 travel = new Vector3(0f, 0f, -1.85f);
    [Tooltip("Seconds for one slide from one end to the other.")]
    [SerializeField] private float travelSeconds = 2f;
    [Tooltip("Seconds it waits at each end, so a player can step on or off.")]
    [SerializeField] private float pauseSeconds = 1.5f;

    private PingPongTravel motion;
    private Rigidbody body;
    private BoxCollider box;
    private Vector3 start;
    private float elapsed;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        box = GetComponent<BoxCollider>();
        body.isKinematic = true;
        body.useGravity = false;

        motion = new PingPongTravel(travelSeconds, pauseSeconds);
        start = body.position;
    }

    private void FixedUpdate()
    {
        elapsed += Time.fixedDeltaTime;
        Vector3 target = start + travel * motion.Fraction(elapsed);
        Vector3 step = target - body.position;

        CarryRiders(step);
        body.MovePosition(target);
    }

    private void CarryRiders(Vector3 step)
    {
        if (step == Vector3.zero) return;

        Bounds platform = box.bounds;
        var reachCentre = new Vector3(platform.center.x, platform.max.y + (FeetAboveTop - FeetBelowTop) / 2f, platform.center.z);
        var reachHalf = new Vector3(platform.extents.x, (FeetAboveTop + FeetBelowTop) / 2f, platform.extents.z);

        foreach (Collider other in Physics.OverlapBox(reachCentre, reachHalf, Quaternion.identity, ~0,
                     QueryTriggerInteraction.Ignore))
        {
            if (!(other is CharacterController rider)) continue;

            float feet = rider.bounds.min.y;
            if (feet < platform.max.y - FeetBelowTop || feet > platform.max.y + FeetAboveTop) continue;

            rider.Move(step);
        }
    }

    private void OnDrawGizmosSelected()
    {
        var box = GetComponent<BoxCollider>();
        if (box == null) return;

        Gizmos.color = Color.yellow;
        Vector3 from = Application.isPlaying ? start : transform.position;
        Gizmos.matrix = Matrix4x4.TRS(from + box.center, transform.rotation, Vector3.one);
        Gizmos.DrawWireCube(Vector3.zero, box.size);
        Gizmos.matrix = Matrix4x4.TRS(from + travel + box.center, transform.rotation, Vector3.one);
        Gizmos.DrawWireCube(Vector3.zero, box.size);
    }
}
