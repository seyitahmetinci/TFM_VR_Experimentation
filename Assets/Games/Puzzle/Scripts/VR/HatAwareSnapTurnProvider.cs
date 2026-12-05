using TFM.Puzzle;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// The rig's snap turn, with one change: while a ray is holding a hat the thumbstick is also used to bring the hat nearer or further,
// so the player only turns on a firm, almost sideways push (see HeldHatTurnRule), and pulling the stick down does not turn around.
// Without a held hat it behaves exactly like the normal snap turn.
#pragma warning disable CS0618 // the rig uses the toolkit's older turn providers
public class HatAwareSnapTurnProvider : UnityEngine.XR.Interaction.Toolkit.ActionBasedSnapTurnProvider
{
    private XRRayInteractor[] rays;

    protected override float GetTurnAmount(Vector2 input)
    {
        if (!IsAnyRayHoldingAHat())
            return base.GetTurnAmount(input);

        return HeldHatTurnRule.TurnDirection(input.x, input.y) * turnAmount;
    }

    bool IsAnyRayHoldingAHat()
    {
        // Ask again while none were found, the rig may not have set its rays up yet
        if (rays == null || rays.Length == 0)
            rays = transform.root.GetComponentsInChildren<XRRayInteractor>(true);

        foreach (var ray in rays)
        {
            if (ray != null && ray.isActiveAndEnabled && ray.hasSelection)
                return true;
        }

        return false;
    }
}
#pragma warning restore CS0618
