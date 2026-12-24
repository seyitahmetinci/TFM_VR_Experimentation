using UnityEngine;

// What the Desktop player does to a hat's physics: off while the hat is carried, on again when it is let go,
// and a push when it is dropped with a forward boost.
public static class HatBody
{
    // The hat leaves the hand with this speed (used for a drop with a forward boost)
    public static void Push(GameObject hat, Vector3 velocity)
    {
        var body = hat.GetComponent<Rigidbody>();
        if (body == null) return;

        body.linearVelocity = velocity;
    }

    public static void SwitchPhysicsOff(GameObject hat)
    {
        var body = hat.GetComponent<Rigidbody>();
        if (body == null) return;

        body.isKinematic = true;
        body.useGravity = false;
        body.constraints = RigidbodyConstraints.None;
    }

    public static void SwitchPhysicsOn(GameObject hat)
    {
        var body = hat.GetComponent<Rigidbody>();
        if (body == null) return;

        body.isKinematic = false;
        body.useGravity = true;
        body.constraints = RigidbodyConstraints.None;
    }
}