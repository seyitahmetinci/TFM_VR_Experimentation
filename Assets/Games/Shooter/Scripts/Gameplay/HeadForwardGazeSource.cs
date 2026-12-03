using UnityEngine;

/// <summary>
/// A stand-in for testing the eye gun without eye tracking: the player "looks" straight ahead,
/// so a target is shot when the head points at it. Never used unless it is switched on in the
/// Inspector of the eye gun.
/// </summary>
public class HeadForwardGazeSource : IGazeSource
{
    public string Status => "STAND-IN: looking straight ahead, no eye tracking";

    public bool TryGetGazeDirection(out Vector3 directionInHeadSpace)
    {
        directionInHeadSpace = Vector3.forward;
        return true;
    }
}
