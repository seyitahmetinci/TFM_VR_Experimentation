using UnityEngine;

// What the Desktop player does to a hat's physics: off while the hat is carried, on again when it is let go.
public static class HatBody
{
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