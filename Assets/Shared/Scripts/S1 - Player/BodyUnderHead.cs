using UnityEngine;

/// <summary>
/// Keeps the VR player's collision capsule under the head.
/// The rig's own stick movement does this every time it moves the player, but teleporting and the Walk
/// version do not, so the capsule would stay at the middle of the play space while the player stands or
/// sways somewhere else. Anything that reacts to the capsule (platform edges, the Room's pad triggers)
/// would then react to a place the player is not in.
/// </summary>
public static class BodyUnderHead
{
    /// <summary>Call every frame before moving the body, or just every frame.</summary>
    public static void FollowHead(CharacterController body, Transform head)
    {
        Vector3 headInBody = body.transform.InverseTransformPoint(head.position);
        body.center = new Vector3(headInBody.x, body.center.y, headInBody.z);
    }
}
