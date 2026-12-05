using UnityEngine;

// Desktop grabber that picks up hats and places them on stands from far away.
// The pick-up, drop and release are in DesktopHatGrabber; this one adds the stand ray and a crosshair that changes colour.
public class DesktopLongDistanceGrabber : DesktopHatGrabber
{
    [Header("Stand placing")]
    [Tooltip("LayerMask for HatStandTrigger objects (HatStand layer).")]
    public LayerMask standLayerMask;
    public float standMaxDistance = 50f;

    [Header("Crosshair")]
    [Tooltip("Renderer of your crosshair sphere/quad under the camera.")]
    public Renderer crosshairRenderer;
    public Color crosshairTargetColor = Color.yellow;

    private Color crosshairOriginalColor;
    private bool hasCrosshair;

    protected override void Awake()
    {
        base.Awake();

        if (crosshairRenderer != null)
        {
            crosshairOriginalColor = crosshairRenderer.material.color;
            hasCrosshair = true;
        }
    }

    protected override void Update()
    {
        UpdateCrosshairHighlight();

        base.Update();
    }

    protected override void OnHatPickedUp() => SetCrosshairVisible(false);

    protected override void OnHatReleased() => SetCrosshairVisible(true);

    // ─────────────────────────────────────
    // Stand detection from camera forward
    // ─────────────────────────────────────
    protected override HatStandTrigger FindStandInFront()
    {
        if (cam == null) return null;

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, standMaxDistance, standLayerMask))
        {
            return hit.collider.GetComponentInParent<HatStandTrigger>();
        }

        return null;
    }

    // ─────────────────────────────────────
    // Crosshair feedback (highlight stand)
    // ─────────────────────────────────────
    void UpdateCrosshairHighlight()
    {
        if (!hasCrosshair) return;
        if (!crosshairRenderer.enabled) return;

        // Not holding a hat → always base color
        if (held == null)
        {
            crosshairRenderer.material.color = crosshairOriginalColor;
            return;
        }

        // Holding a hat → yellow if a stand is in front
        HatStandTrigger stand = FindStandInFront();
        crosshairRenderer.material.color =
            (stand != null) ? crosshairTargetColor : crosshairOriginalColor;
    }

    void SetCrosshairVisible(bool visible)
    {
        if (!hasCrosshair) return;
        crosshairRenderer.enabled = visible;
    }
}
