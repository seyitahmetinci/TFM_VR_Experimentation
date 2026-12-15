using TFM.ObstacleCourse;
using Unity.XR.CoreUtils;
using UnityEngine;

/// <summary>
/// Walking by marching on the spot with a tracker on each foot: every march step moves the player one
/// step forward, in the direction they are looking. Without trackers it switches itself off and the
/// Walk version is walked by swinging the arms (HandWalkingLocomotion).
/// </summary>
public class FootWalkingLocomotion : MonoBehaviour
{
    private readonly MarchDetector march = new MarchDetector();
    private readonly StepGlide glide = new StepGlide();
    private readonly WalkingGravity gravity = new WalkingGravity();

    private FootInput feet;
    private CharacterController body;
    private Transform head;
    private Vector3 direction;

    private void Start()
    {
        bool isVR = GameSettings.Instance == null || GameSettings.Instance.CurrentMode == GameMode.VR;
        XROrigin origin = FindAnyObjectByType<XROrigin>();
        WalkMethod method = FootInput.Method;

        if (!isVR || origin == null || method == WalkMethod.ArmSwing)
        {
            enabled = false;
            return;
        }

        // The step height is measured from the real floor
        if (method == WalkMethod.FootTrackers) origin.RequestedTrackingOriginMode = XROrigin.TrackingOriginMode.Floor;
        if (method == WalkMethod.ControllersAsFeet) Debug.LogWarning("Walk test: the controllers stand in for the feet.");

        feet = new FootInput(method);
        body = origin.GetComponent<CharacterController>();
        head = origin.Camera.transform;
    }

    private void Update()
    {
        float time = Time.time;
        Vector3 motion = direction * glide.Advance(time);

        if (march.Update(time, feet.LeftHeight(time), feet.RightHeight(time)))
        {
            direction = Vector3.ProjectOnPlane(head.forward, Vector3.up).normalized;
            glide.Start(time);
        }

        if (!body.enabled) return;

        WalkingCapsule.FollowHead(body, head);
        motion.y = gravity.Fall(body, Time.deltaTime);
        body.Move(motion);
    }
}
