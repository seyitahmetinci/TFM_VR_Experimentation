using UnityEngine;

/// <summary>
/// Tells the eye gun where the player is looking. One class per way of reading the eyes:
/// SRanipal for the Vive Pro Eye, and a stand-in for testing without eye tracking.
/// Each source does its own conversion, because every eye tracker gives the gaze in a different space.
/// </summary>
public interface IGazeSource
{
    /// <summary>
    /// Why the source works or does not, for the log. For example "WORKING".
    /// </summary>
    string Status { get; }

    /// <summary>
    /// The direction the player looks in, in the world. Returns false if there is no valid
    /// gaze right now (for example during a blink).
    /// </summary>
    bool TryGetGazeDirection(out Vector3 worldDirection);
}
