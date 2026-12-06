using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

/// <summary>
/// Plays a short whoosh when the player teleports onto one of the portal pads.
/// It listens to every teleport anchor in the room, so the anchors themselves stay untouched.
/// The sound is flat (not placed in the room), so it sounds the same wherever the player lands.
/// </summary>
public class TeleportWhoosh : MonoBehaviour
{
    [SerializeField] private AudioClip whoosh;

    [Range(0f, 1f)]
    [SerializeField] private float volume = 0.6f;

    private AudioSource source;
    private TeleportationAnchor[] anchors;

    private void Awake()
    {
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
    }

    private void OnEnable()
    {
        anchors = FindObjectsByType<TeleportationAnchor>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var anchor in anchors)
            anchor.teleporting.AddListener(OnTeleporting);
    }

    private void OnDisable()
    {
        foreach (var anchor in anchors)
        {
            if (anchor != null)
                anchor.teleporting.RemoveListener(OnTeleporting);
        }
    }

    private void OnTeleporting(TeleportingEventArgs args)
    {
        if (whoosh != null)
            source.PlayOneShot(whoosh, volume);
    }
}
