using System;
using UnityEngine;

// Moves the hat while the Desktop player carries it: it flies from where it was picked up to the hand, stays at the hand
// turned the way the player looks, and glides onto a stand when it is placed.
// The timing and the easing are in HatFlight / EasedProgress; this class only moves the hat.
// It decides nothing: when the glide arrives it only says so (ArrivedAtStand) and the grabber lets go of the hat.
public class HatCarrier
{
    // flying to the hand (positions in the hold point's space)
    private readonly HatFlight handFlight = new HatFlight();

    // gliding onto a stand (positions in the world)
    private readonly HatFlight standGlide = new HatFlight();
    private HatStandTrigger glideStand;

    private Transform hat;
    private Transform holdPoint;
    private Camera cam;

    public bool IsGliding => glideStand != null;

    // The glide has finished: the hat is at the stand's snap point (and still in the hand)
    public event Action<HatStandTrigger> ArrivedAtStand;

    // The hat moves from where it was picked up to the hold point, instead of appearing there.
    // It is already a child of the hold point.
    public void BeginFlyToHand(Transform hat, Transform holdPoint, Camera cam, Vector3 startPosition, Quaternion startRotation, float seconds)
    {
        this.hat = hat;
        this.holdPoint = holdPoint;
        this.cam = cam;

        handFlight.Begin(holdPoint.InverseTransformPoint(startPosition), startRotation, seconds);
        MoveAlongTheFlight();
    }

    // Every frame while the hat is in the hand and not gliding
    public void FlyToHand()
    {
        // arrived: stay at the hold point
        if (handFlight.IsDone)
        {
            hat.localPosition = Vector3.zero;
            hat.rotation = HeldRotation();
            return;
        }

        handFlight.Advance(Time.deltaTime);
        MoveAlongTheFlight();
    }

    // The hat stays in the hand (so the stands ignore it on the way) until it arrives at the stand
    public void BeginGlide(Transform hat, HatStandTrigger stand, float seconds)
    {
        this.hat = hat;
        glideStand = stand;
        standGlide.Begin(hat.position, hat.rotation, seconds);
    }

    // Every frame while gliding
    public void Glide()
    {
        standGlide.Advance(Time.deltaTime);

        standGlide.Evaluate(glideStand.SnapPosition, glideStand.SnapRotation, out Vector3 position, out Quaternion rotation);
        hat.SetPositionAndRotation(position, rotation);

        if (standGlide.IsDone)
        {
            var stand = glideStand;
            glideStand = null;
            ArrivedAtStand?.Invoke(stand);
        }
    }

    // The grabber is switched off: no glide goes on
    public void Cancel()
    {
        glideStand = null;
    }

    private void MoveAlongTheFlight()
    {
        handFlight.Evaluate(Vector3.zero, HeldRotation(), out Vector3 position, out Quaternion rotation);
        hat.localPosition = position;
        hat.rotation = rotation;
    }

    // How the hat is turned in the hand: upright, facing the player, the same as it will sit on a stand
    // (a stand turns it 180 degrees), so placing it does not spin it. It follows where the player looks left and right.
    private Quaternion HeldRotation()
    {
        return Quaternion.Euler(0f, cam.transform.eulerAngles.y + 180f, 0f);
    }
}
