using UnityEngine;

// Desktop grabber for the short-distance Puzzle: the hat and the stand must be close to the camera.
// The pick-up, drop and release are in DesktopHatGrabber; this one adds the stand ray and shows or hides the cross-aim object.
public class DesktopGrabber : DesktopHatGrabber
{
    [Tooltip("Assign your crosshair/cross-aim object (e.g., the sphere under the camera).")]
    public GameObject crossAim;

    private const float standMaxDistance = 3f;

    protected override void Awake()
    {
        base.Awake();

        // Optional auto-find if you didn't drag it in:
        if (crossAim == null && cam != null)
        {
            var t = cam.transform.Find("CrossAim");
            if (t != null) crossAim = t.gameObject;
        }
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        // Safety: if we disable mid-hold, re-show crosshair
        SetCrossAimVisible(true);
    }

    protected override void OnHatPickedUp() => SetCrossAimVisible(false);

    protected override void OnHatReleased() => SetCrossAimVisible(true);

    protected override HatStandTrigger FindStandInFront()
    {
        if (cam == null) return null;

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, standMaxDistance, ~0, QueryTriggerInteraction.Collide))
        {
            return hit.collider.GetComponentInParent<HatStandTrigger>();
        }

        return null;
    }

    void SetCrossAimVisible(bool visible)
    {
        if (crossAim != null && crossAim.activeSelf != visible)
            crossAim.SetActive(visible);
    }
}
