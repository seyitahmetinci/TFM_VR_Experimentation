using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// Takes hats back to where they started, smoothly, instead of making them jump there.
// While a hat travels its physics and its colliders are off: it cannot be grabbed half way, and it cannot knock the other
// hats over. When it arrives the colliders and the physics come back on, with no speed, so it settles where it started.
// The timing and the easing are in HatFlight; the one who calls decides which hats go and when (CheckHatsOnTouch).
public class HatGlideHome
{
    private class Glide
    {
        public GameObject hat;
        public readonly HatFlight flight = new HatFlight();
        public Vector3 homePosition;
        public Quaternion homeRotation;
        public readonly List<Collider> switchedOff = new List<Collider>();
    }

    private readonly List<Glide> glides = new List<Glide>();

    // A hat in somebody's hand cannot glide: the toolkit holds it in VR, and the Desktop grabber carries it as a child of the rig
    public static bool IsHeld(GameObject hat)
    {
        var grab = hat.GetComponent<XRGrabInteractable>();
        if (grab != null && grab.isSelected) return true;

        return hat.GetComponentInParent<DesktopHatGrabber>(true) != null;
    }

    public void Begin(GameObject hat, Vector3 homePosition, Quaternion homeRotation, float seconds)
    {
        var glide = new Glide { hat = hat, homePosition = homePosition, homeRotation = homeRotation };

        // no speed left when the hat stops being moved by physics (set before it becomes kinematic, which does not allow it)
        var body = hat.GetComponent<Rigidbody>();
        if (body != null)
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }

        HatBody.SwitchPhysicsOff(hat);

        foreach (var collider in hat.GetComponentsInChildren<Collider>())
        {
            if (!collider.enabled) continue;

            collider.enabled = false;
            glide.switchedOff.Add(collider);
        }

        glide.flight.Begin(hat.transform.position, hat.transform.rotation, seconds);
        glides.Add(glide);
    }

    // Every frame while hats travel. True while at least one is still on its way.
    public bool Advance(float deltaSeconds)
    {
        for (int i = glides.Count - 1; i >= 0; i--)
        {
            var glide = glides[i];
            if (glide.hat == null)
            {
                glides.RemoveAt(i);
                continue;
            }

            glide.flight.Advance(deltaSeconds);
            glide.flight.Evaluate(glide.homePosition, glide.homeRotation, out Vector3 position, out Quaternion rotation);
            glide.hat.transform.SetPositionAndRotation(position, rotation);

            if (glide.flight.IsDone)
            {
                Arrive(glide);
                glides.RemoveAt(i);
            }
        }

        return glides.Count > 0;
    }

    private static void Arrive(Glide glide)
    {
        foreach (var collider in glide.switchedOff)
        {
            if (collider != null) collider.enabled = true;
        }

        HatBody.SwitchPhysicsOn(glide.hat);
    }
}
