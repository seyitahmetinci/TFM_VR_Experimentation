using Unity.XR.CoreUtils;
using UnityEngine;

public static class PlayerReset
{
    /// <summary>Puts the Player rig at the destination, facing the way the destination faces.</summary>
    public static void MoveTo(Transform destination)
    {
        var player = GameObject.FindGameObjectWithTag("Player");

        // A CharacterController would undo a direct change of position
        var body = player.GetComponent<CharacterController>();
        body.enabled = false;

        var origin = player.GetComponent<XROrigin>();
        if (origin != null)
        {
            origin.transform.position = destination.position;
            origin.MatchOriginUpCameraForward(Vector3.up, destination.forward);
        }
        else
        {
            player.transform.position = destination.position;
            player.GetComponent<DesktopFirstPersonController>().SnapFacingToWorldDirection(destination.forward);
        }

        body.enabled = true;
    }

    /// <summary>Switches the desktop controls off during the reset, so the mouse cannot fight the move. VR has none.</summary>
    public static void LockDesktopControls(bool locked)
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        var controls = player.GetComponent<DesktopFirstPersonController>();
        if (controls == null)
            return;

        controls.enabled = !locked;

        if (!locked)
            player.GetComponent<CursorHelper>().HideCursor();
    }
}
