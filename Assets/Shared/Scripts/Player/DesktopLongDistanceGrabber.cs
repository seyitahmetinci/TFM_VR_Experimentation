using UnityEngine;

// Desktop grabber that picks up hats and places them on stands from far away.
// The pick-up, drop, release and stand aiming are in DesktopHatGrabber; this one adds a crosshair that changes colour.
// Its long ranges (pick-up 40, stand distance 50) are the settings on the prefab.
public class DesktopLongDistanceGrabber : DesktopHatGrabber
{
    [Header("Crosshair")]
    [Tooltip("Renderer of your crosshair sphere/quad under the camera.")]
    [SerializeField] private Renderer crosshairRenderer;
    [SerializeField] private Color crosshairTargetColor = Color.yellow;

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
}
