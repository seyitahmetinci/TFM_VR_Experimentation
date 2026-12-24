using Unity.XR.CoreUtils;
using UnityEngine;

public static class PlayerReset
{
    /// <summary>Puts the Player rig at this position, looking in this direction (the height is ignored).</summary>
    public static void MoveTo(Vector3 position, Vector3 facing)
    {
        var player = GameObject.FindGameObjectWithTag("Player");

        // A CharacterController would undo a direct change of position
        var body = player.GetComponent<CharacterController>();
        body.enabled = false;

        var origin = player.GetComponent<XROrigin>();
        if (origin != null)
        {
            origin.transform.position = position;
            origin.MatchOriginUpCameraForward(Vector3.up, facing);
        }
        else
        {
            player.transform.position = position;
            player.GetComponent<DesktopFirstPersonController>().SnapFacingToWorldDirection(facing);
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
