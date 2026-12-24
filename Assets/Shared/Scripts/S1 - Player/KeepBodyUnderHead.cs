using Unity.XR.CoreUtils;
using UnityEngine;

/// <summary>
/// In the Room the pads open their menu when the player's collision capsule is on the pad. After a teleport the
/// head is on the pad but the capsule stays at the middle of the play space, so a player who stands off-centre
/// could land on a pad and get no menu. This keeps the capsule under the head every frame.
/// The Desktop rig has no XR Origin, so nothing happens for it.
/// </summary>
public class KeepBodyUnderHead : MonoBehaviour
{
    [Tooltip("How often to look for the VR rig while there is none (it appears a moment after the mode is chosen).")]
    [SerializeField] private float searchSeconds = 0.5f;

    private XROrigin origin;
    private CharacterController body;
    private float nextSearchTime;

    private void Update()
    {
        if (origin == null && !FindRig()) return;

        BodyUnderHead.FollowHead(body, origin.Camera.transform);
    }

    private bool FindRig()
    {
        if (Time.time < nextSearchTime) return false;
        nextSearchTime = Time.time + searchSeconds;

        origin = FindFirstObjectByType<XROrigin>();
        if (origin == null) return false;

        body = origin.GetComponent<CharacterController>();
        if (body != null) return true;

        origin = null;
        return false;
    }
}
