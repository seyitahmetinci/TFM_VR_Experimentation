using UnityEngine;

/// <summary>
/// Keeps the player's collision capsule under the head in the Walk version.
/// The rig's own stick movement does this every time it moves the player, but Walk switches that movement
/// off, so without this the capsule would stay at the middle of the play space while the player stands or
/// sways somewhere else, and they could fall off a platform with their head still above it.
/// </summary>
public static class WalkingCapsule
{
    /// <summary>Call every frame before moving the body.</summary>
    public static void FollowHead(CharacterController body, Transform head)
    {
        Vector3 headInBody = body.transform.InverseTransformPoint(head.position);
        body.center = new Vector3(headInBody.x, body.center.y, headInBody.z);
    }
}
