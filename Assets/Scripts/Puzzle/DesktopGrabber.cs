using UnityEngine;

// Desktop grabber for the short-distance Puzzle: the hat and the stand must be close to the camera.
// The pick-up, drop and release are in DesktopHatGrabber; this one only adds the stand ray.
public class DesktopGrabber : DesktopHatGrabber
{
    private const float standMaxDistance = 3f;

    protected override HatStandTrigger FindStandInFront()
    {
        if (cam == null) return null;

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, standMaxDistance, ~0, QueryTriggerInteraction.Collide))
        {
            return StandOf(hit.collider);
        }

        return null;
    }
}
