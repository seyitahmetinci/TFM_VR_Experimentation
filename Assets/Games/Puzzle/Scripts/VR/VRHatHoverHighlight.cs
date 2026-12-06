using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// VR: the hat that a hand or a ray is over, and that nobody holds yet, lights up the same way as the Desktop aim highlight
// (HatAimHighlight), so it is clear it can be grabbed. It is on each hat of the Puzzle scene only (not on the hat prefabs).
// Only the look changes: it decides nothing and writes nothing to the log.
[RequireComponent(typeof(XRGrabInteractable))]
public class VRHatHoverHighlight : MonoBehaviour
{
    private XRGrabInteractable grab;
    private readonly HatAimHighlight highlight = new HatAimHighlight();

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
    }

    void Update()
    {
        bool canBeGrabbed = grab.isHovered && !grab.isSelected;
        highlight.Update(canBeGrabbed ? gameObject : null, Time.time, Time.deltaTime);
    }

    void OnDisable()
    {
        highlight.Clear();
    }
}
