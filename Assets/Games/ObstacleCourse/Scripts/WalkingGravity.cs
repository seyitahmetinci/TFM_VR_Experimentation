using UnityEngine;

/// <summary>
/// Gravity for the walking methods that switch the stick movement off: on this rig the gravity is part of
/// the stick movement, so it goes off with it.
/// </summary>
public class WalkingGravity
{
    // A gentle push down while standing keeps the feet on the ground, also down a ramp
    private const float GroundedFallSpeed = -1f;

    private float fallSpeed;

    /// <summary>Call once a frame. Returns how far to move the body vertically, in metres.</summary>
    public float Fall(CharacterController body, float deltaTime)
    {
        if (body.isGrounded) fallSpeed = GroundedFallSpeed;
        fallSpeed += Physics.gravity.y * deltaTime;
        return fallSpeed * deltaTime;
    }
}
