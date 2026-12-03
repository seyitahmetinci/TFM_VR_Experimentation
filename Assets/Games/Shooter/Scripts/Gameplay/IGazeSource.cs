using UnityEngine;

/// <summary>
/// Tells the eye gun where the player is looking. One class per device: SRanipal for the
/// Vive Pro Eye, and a stand-in for testing without eye tracking.
/// </summary>
public interface IGazeSource
{
    /// <summary>
    /// Why the source works or does not, for the log. For example "WORKING".
    /// </summary>
    string Status { get; }

    /// <summary>
    /// The direction the player looks in, in the space of the headset: (0, 0, 1) is straight
    /// ahead. Returns false if there is no valid gaze right now (for example during a blink).
    /// </summary>
    bool TryGetGazeDirection(out Vector3 directionInHeadSpace);
}
