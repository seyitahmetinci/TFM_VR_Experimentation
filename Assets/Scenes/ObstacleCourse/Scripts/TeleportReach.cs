using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

/// <summary>
/// Limits how far the player can teleport. The teleport ray reaches 30 m, so the whole course could be crossed in
/// three aims. A pad or area further away than the reach is switched off, so the ray goes through it, and it
/// comes back when the player is near enough. Put it on the version of the course that teleports.
/// </summary>
public class TeleportReach : MonoBehaviour
{
    [Tooltip("The farthest a target may be from the player's head, in metres.")]
    [SerializeField] private float reach = 8f;
    [Tooltip("How often the distances are checked, in seconds.")]
    [SerializeField] private float checkInterval = 0.2f;

    private BaseTeleportationInteractable[] targets;
    private float nextCheck;

    private void OnEnable()
    {
        targets = GetComponentsInChildren<BaseTeleportationInteractable>(true);
    }

    private void Update()
    {
        if (Time.time < nextCheck) return;
        nextCheck = Time.time + checkInterval;

        var camera = Camera.main;
        if (camera == null) return;

        foreach (var target in targets)
        {
            if (target == null) continue;
            target.enabled = IsInReach(target, camera.transform.position);
        }
    }

    private void OnDisable()
    {
        if (targets == null) return;

        foreach (var target in targets)
            if (target != null) target.enabled = true;
    }

    // Measured to the nearest point of the target's collider, so a large area counts as near when any part of it is
    private bool IsInReach(BaseTeleportationInteractable target, Vector3 head)
    {
        if (target.colliders.Count == 0) return true;

        float nearest = float.MaxValue;
        foreach (var collider in target.colliders)
        {
            if (collider == null) continue;
            nearest = Mathf.Min(nearest, Vector3.Distance(head, collider.bounds.ClosestPoint(head)));
        }

        return nearest <= reach;
    }
}
