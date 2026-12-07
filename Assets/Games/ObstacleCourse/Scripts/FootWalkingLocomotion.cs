using TFM.ObstacleCourse;
using UnityEngine;

/// <summary>
/// Walking by marching on the spot with a tracker on each foot: every march step moves the player one
/// step forward, in the direction they are looking.
/// </summary>
public class FootWalkingLocomotion : MonoBehaviour
{
    [Tooltip("Follows the left foot. Its local height must be its height above the real floor.")]
    [SerializeField] private Transform leftFoot;
    [Tooltip("Follows the right foot. Its local height must be its height above the real floor.")]
    [SerializeField] private Transform rightFoot;
    [Tooltip("The player's body, moved with collisions.")]
    [SerializeField] private CharacterController body;
    [SerializeField] private Transform head;

    private readonly MarchDetector march = new MarchDetector();
    private readonly StepGlide glide = new StepGlide();
    private readonly WalkingGravity gravity = new WalkingGravity();
    private Vector3 direction;

    private void Update()
    {
        Vector3 motion = direction * glide.Advance(Time.time);

        if (march.Update(Time.time, leftFoot.localPosition.y, rightFoot.localPosition.y))
        {
            direction = Vector3.ProjectOnPlane(head.forward, Vector3.up).normalized;
            glide.Start(Time.time);
        }

        motion.y = gravity.Fall(body, Time.deltaTime);
        body.Move(motion);
    }
}
