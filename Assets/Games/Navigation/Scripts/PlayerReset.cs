using Unity.XR.CoreUtils;
using UnityEngine;

public static class PlayerReset
{
    /// <summary>Moves the tagged Player rig; supports XROrigin and CharacterController teleport quirks.</summary>
    public static void MoveTo(Transform destination)
    {
        if (destination == null)
        {
            Debug.LogWarning("PlayerReset: Assign playerTeleportPoint (e.g. StartPoint) so round 2 resets outside the goal.");
            return;
        }

        var tagged = GameObject.FindGameObjectWithTag("Player");
        if (tagged == null)
        {
            Debug.LogWarning("PlayerReset: No GameObject with tag 'Player' — cannot teleport for round 2.");
            return;
        }

        var origin = tagged.GetComponentInParent<XROrigin>();
        if (origin != null)
        {
            // MoveCameraToWorldLocation expects the desired *camera* world position. Using the floor
            // spawn point alone drives the HMD to ground level (round 2 VR bug).
            var rigTransform = origin.transform;
            var xrCc = rigTransform.GetComponent<CharacterController>()
                       ?? rigTransform.GetComponentInChildren<CharacterController>();

            bool hadCc = xrCc != null && xrCc.enabled;
            if (hadCc)
                xrCc.enabled = false;

            try
            {
                var cam = origin.Camera;
                if (cam != null)
                {
                    Vector3 cameraWorldOffset = cam.transform.position - rigTransform.position;
                    Vector3 targetCameraWorldPos = destination.position + cameraWorldOffset;
                    origin.MoveCameraToWorldLocation(targetCameraWorldPos);

                    // Face maze entry (yaw only); rotate around camera so eye height is unchanged.
                    Vector3 fromFwd = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up);
                    Vector3 destFwd = Vector3.ProjectOnPlane(destination.forward, Vector3.up);
                    if (fromFwd.sqrMagnitude > 1e-6f && destFwd.sqrMagnitude > 1e-6f)
                    {
                        fromFwd.Normalize();
                        destFwd.Normalize();
                        float yawAngle = Vector3.SignedAngle(fromFwd, destFwd, Vector3.up);
                        if (Mathf.Abs(yawAngle) > 0.01f)
                            rigTransform.RotateAround(cam.transform.position, Vector3.up, yawAngle);
                    }
                }
                else
                {
                    rigTransform.SetPositionAndRotation(destination.position, destination.rotation);
                }
            }
            finally
            {
                if (hadCc && xrCc != null)
                    xrCc.enabled = true;
            }

            return;
        }

        var playerTransform = tagged.transform.root;
        var cc = playerTransform.GetComponent<CharacterController>()
                 ?? playerTransform.GetComponentInChildren<CharacterController>();
        var targetPos = destination.position;
        if (cc != null)
        {
            cc.enabled = false;
            playerTransform.position = targetPos;
            cc.enabled = true;
        }
        else
            playerTransform.position = targetPos;

        var fpc = playerTransform.GetComponentInChildren<DesktopFirstPersonController>(true);
        if (fpc != null)
            fpc.SnapFacingToWorldDirection(destination.forward);
        else
        {
            Vector3 flatFwd = Vector3.ProjectOnPlane(destination.forward, Vector3.up);
            if (flatFwd.sqrMagnitude > 1e-6f)
                playerTransform.rotation = Quaternion.LookRotation(flatFwd.normalized);
        }
    }

    /// <summary>Disables desktop FPS controller during round reset so mouse look cannot fight the scripted snap.</summary>
    public static void LockDesktopControls(bool locked)
    {
        var tagged = GameObject.FindGameObjectWithTag("Player");
        if (tagged == null)
            return;

        var fpc = tagged.GetComponentInParent<DesktopFirstPersonController>()
                  ?? tagged.GetComponentInChildren<DesktopFirstPersonController>(true);
        if (fpc != null)
            fpc.enabled = !locked;

        if (!locked)
        {
            var cursor = tagged.GetComponentInChildren<CursorHelper>(true);
            if (cursor != null)
                cursor.HideCursor();
        }
    }
}
