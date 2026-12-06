using System.Collections;
using Unity.XR.CoreUtils;
using UnityEngine;

/// <summary>
/// In VR the headset looks wherever the player is physically facing when the scene starts, so after a game
/// they could be looking at the back wall instead of the screen. A moment after the VR rig appears, this turns the rig
/// around the player's head until they face the screen, and puts the head on the spawn point.
/// The Desktop rig always starts facing the screen, so it has no XR Origin and nothing happens for it.
/// </summary>
public class FaceScreenOnStart : MonoBehaviour
{
    [Tooltip("What the player should face (the cinema screen).")]
    [SerializeField] private Transform screen;

    [Tooltip("Where the player's head should be (the spawn point of the scene).")]
    [SerializeField] private Transform seat;

    [Tooltip("How long to wait after the rig appears, so the headset has reported its first real position.")]
    [SerializeField] private float settleSeconds = 1f;

    [Tooltip("How long to wait for a VR rig before giving up (the Desktop rig has none).")]
    [SerializeField] private float rigWaitSeconds = 3f;

    private IEnumerator Start()
    {
        // The rig is created by the rig installer a moment after the scene starts
        XROrigin origin = null;
        float waited = 0f;
        while (origin == null && waited < rigWaitSeconds)
        {
            origin = FindFirstObjectByType<XROrigin>();
            if (origin != null) break;

            waited += Time.unscaledDeltaTime;
            yield return null;
        }

        if (origin == null) yield break;

        yield return new WaitForSeconds(settleSeconds);
        FaceScreen(origin);
    }

    private void FaceScreen(XROrigin origin)
    {
        var head = origin.Camera;
        if (head == null || screen == null) return;

        // The character controller would block the move, so it is switched off for a moment
        var controller = origin.GetComponentInChildren<CharacterController>();
        bool controllerWasOn = controller != null && controller.enabled;
        if (controllerWasOn) controller.enabled = false;

        // First put the head over the spawn point, keeping its height
        if (seat != null)
        {
            Vector3 headTarget = new Vector3(seat.position.x, head.transform.position.y, seat.position.z);
            origin.MoveCameraToWorldLocation(headTarget);
        }

        // Then turn the rig around the head, so the head does not move while turning
        Vector3 looking = Vector3.ProjectOnPlane(head.transform.forward, Vector3.up);
        Vector3 wanted = Vector3.ProjectOnPlane(screen.position - head.transform.position, Vector3.up);
        if (looking.sqrMagnitude > 1e-6f && wanted.sqrMagnitude > 1e-6f)
        {
            float yaw = Vector3.SignedAngle(looking, wanted, Vector3.up);
            origin.transform.RotateAround(head.transform.position, Vector3.up, yaw);
        }

        if (controllerWasOn) controller.enabled = true;
    }
}
