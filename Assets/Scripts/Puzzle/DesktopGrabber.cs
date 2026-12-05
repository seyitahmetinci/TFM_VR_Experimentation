using UnityEngine;

// Desktop grabber for the short-distance Puzzle: the hat and the stand must be close to the camera.
// The pick-up, drop and release are in DesktopHatGrabber; this one only adds the stand ray.
public class DesktopGrabber : DesktopHatGrabber
{
    private const float standMaxDistance = 3f;

    private readonly RaycastHit[] hitBuffer = new RaycastHit[16];

    // The ray sees everything (not only the stands), so the first thing it hits decides: a stand or not.
    // The hat in the hand is skipped, it is right in front of the camera.
    protected override HatStandTrigger FindStandInFront()
    {
        if (cam == null) return null;

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        int hitCount = Physics.RaycastNonAlloc(ray, hitBuffer, standMaxDistance, ~0, QueryTriggerInteraction.Collide);

        Collider nearest = null;
        float nearestDistance = float.MaxValue;
        for (int i = 0; i < hitCount; i++)
        {
            if (IsPartOfHeldHat(hitBuffer[i].collider)) continue;

            if (hitBuffer[i].distance < nearestDistance)
            {
                nearest = hitBuffer[i].collider;
                nearestDistance = hitBuffer[i].distance;
            }
        }

        return nearest != null ? StandOf(nearest) : null;
    }
}
