using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Reads the gaze through OpenXR (the "Eye Gaze Interaction" profile), so it needs no SRanipal.
/// It only works if the headset and the OpenXR runtime both offer eye tracking: otherwise the
/// eye device never appears and the status says so.
/// </summary>
public class OpenXRGazeSource : IGazeSource, IDisposable
{
    // OpenXR gives the pose in the tracking space of the rig, which is the space of the head's parent
    private readonly Transform trackingSpace;
    private readonly InputAction rotation;
    private readonly InputAction isTracked;

    public OpenXRGazeSource(Transform head)
    {
        trackingSpace = head.parent != null ? head.parent : head;

        rotation = new InputAction("GazeRotation", InputActionType.Value, "<EyeGaze>/pose/rotation");
        isTracked = new InputAction("GazeIsTracked", InputActionType.Value, "<EyeGaze>/pose/isTracked");
        rotation.Enable();
        isTracked.Enable();
    }

    public string Status
    {
        get
        {
            if (rotation.controls.Count == 0) return "OPENXR: no eye device (the runtime does not offer eye gaze)";
            return isTracked.IsPressed() ? "OPENXR: tracking" : "OPENXR: eye device found, not tracking";
        }
    }

    public bool TryGetGazeDirection(out Vector3 worldDirection)
    {
        worldDirection = trackingSpace.forward;
        if (rotation.controls.Count == 0 || !isTracked.IsPressed()) return false;

        // Unity already turns the OpenXR pose into its own axes, so straight ahead is (0, 0, 1)
        Quaternion gaze = rotation.ReadValue<Quaternion>();
        worldDirection = trackingSpace.TransformDirection(gaze * Vector3.forward);
        return true;
    }

    public void Dispose()
    {
        rotation.Dispose();
        isTracked.Dispose();
    }
}
