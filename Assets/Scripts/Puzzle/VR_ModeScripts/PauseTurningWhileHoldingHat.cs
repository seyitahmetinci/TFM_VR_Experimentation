using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// With the long ray, the thumbstick up and down brings the held hat nearer or further.
// The same thumbstick also turns the player (snap turn), and a little sideways drift turns you at every push.
// So the player cannot turn while a ray is holding a hat; the turning comes back when the hat is let go.
public class PauseTurningWhileHoldingHat : MonoBehaviour
{
#pragma warning disable CS0618 // the rig uses the toolkit's older turn providers
    private UnityEngine.XR.Interaction.Toolkit.SnapTurnProviderBase[] snapTurns;
    private UnityEngine.XR.Interaction.Toolkit.ContinuousTurnProviderBase[] continuousTurns;
#pragma warning restore CS0618

    private XRRayInteractor[] rays;
    private bool turningPaused;

    void Awake()
    {
        snapTurns = GetComponentsInChildren<UnityEngine.XR.Interaction.Toolkit.SnapTurnProviderBase>(true);
        continuousTurns = GetComponentsInChildren<UnityEngine.XR.Interaction.Toolkit.ContinuousTurnProviderBase>(true);
        rays = GetComponentsInChildren<XRRayInteractor>(true);
    }

    void Update()
    {
        bool holdingHat = IsAnyRayHoldingAHat();
        if (holdingHat == turningPaused) return;

        turningPaused = holdingHat;
        SetTurningEnabled(!holdingHat);
    }

    // Do not leave the player unable to turn if this is switched off while a hat is held
    void OnDisable()
    {
        if (!turningPaused) return;

        turningPaused = false;
        SetTurningEnabled(true);
    }

    bool IsAnyRayHoldingAHat()
    {
        foreach (var ray in rays)
        {
            if (ray != null && ray.isActiveAndEnabled && ray.hasSelection)
                return true;
        }

        return false;
    }

    void SetTurningEnabled(bool turningEnabled)
    {
        foreach (var turn in snapTurns)
        {
            if (turn != null) turn.enabled = turningEnabled;
        }

        foreach (var turn in continuousTurns)
        {
            if (turn != null) turn.enabled = turningEnabled;
        }
    }
}
