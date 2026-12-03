using UnityEngine;
#if USE_SRANIPAL
using ViveSR.anipal.Eye;
#endif

/// <summary>
/// Reads the gaze of the HTC Vive Pro Eye with the SRanipal SDK. Needs a "SRanipal Eye Framework"
/// object in the scene and the SRanipal runtime running on the PC.
/// </summary>
public class SRanipalGazeSource : IGazeSource
{
#if USE_SRANIPAL
    public string Status => SRanipal_Eye_Framework.Status.ToString();

    public bool TryGetGazeDirection(out Vector3 directionInHeadSpace)
    {
        directionInHeadSpace = Vector3.forward;
        if (SRanipal_Eye_Framework.Status != SRanipal_Eye_Framework.FrameworkStatus.WORKING) return false;

        // Both eyes combined; the origin is not used, the ray starts at the camera
        return SRanipal_Eye.GetGazeRay(GazeIndex.COMBINE, out Vector3 origin, out directionInHeadSpace);
    }
#else
    public string Status => "SRanipal is not in the project (USE_SRANIPAL is not defined)";

    public bool TryGetGazeDirection(out Vector3 directionInHeadSpace)
    {
        directionInHeadSpace = Vector3.forward;
        return false;
    }
#endif
}
