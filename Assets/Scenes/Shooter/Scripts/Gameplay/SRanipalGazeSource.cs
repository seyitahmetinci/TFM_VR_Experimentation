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
    // SRanipal gives the gaze relative to the headset, so the head turns it into a world direction
    private readonly Transform head;

    public SRanipalGazeSource(Transform head)
    {
        this.head = head;
    }

#if USE_SRANIPAL
    public string Status => SRanipal_Eye_Framework.Status.ToString();

    public bool TryGetGazeDirection(out Vector3 worldDirection)
    {
        worldDirection = head.forward;
        if (SRanipal_Eye_Framework.Status != SRanipal_Eye_Framework.FrameworkStatus.WORKING) return false;

        // Both eyes combined; the origin is not used, the ray starts at the camera
        if (!SRanipal_Eye.GetGazeRay(GazeIndex.COMBINE, out Vector3 origin, out Vector3 directionInHeadSpace)) return false;

        worldDirection = head.TransformDirection(directionInHeadSpace);
        return true;
    }
#else
    public string Status => "SRanipal is not in the project (USE_SRANIPAL is not defined)";

    public bool TryGetGazeDirection(out Vector3 worldDirection)
    {
        worldDirection = head.forward;
        return false;
    }
#endif
}
