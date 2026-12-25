using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// VR: places the hats on the stands, the same way the Desktop grabbers do.
// While a hat is held, the stand it would go on shows a see-through copy of the hat (the preview).
// Letting go of the hat places it on that stand, and the stand scores it. Taking a hat off a stand removes it.
// With a ray interactor (long distance) the stand is the one the ray points at;
// with a hand grab (short distance) it is the stand whose snap point is nearest to the hat.
public class VRHatPlacement : MonoBehaviour
{
    [Tooltip("Layer of the stands (HatStand). Empty = the HatStand layer.")]
    [SerializeField] private LayerMask standLayerMask;
    [Tooltip("Ray interactor: how far away a stand can be pointed at.")]
    [SerializeField] private float rayDistance = 50f;
    [Tooltip("Hand grab: how close (in metres) the hat must be to a stand's snap point to count as on that stand.")]
    [SerializeField] private float handReach = 0.25f;

    private class Hold
    {
        public XRGrabInteractable hat;
        public IXRSelectInteractor interactor;
        public readonly StandGhostHover ghostHover = new StandGhostHover();
    }

    private readonly List<Hold> holds = new List<Hold>();
    private readonly List<XRGrabInteractable> hats = new List<XRGrabInteractable>();
    private HatStandTrigger[] stands;

    void Start()
    {
        if (standLayerMask.value == 0)
            standLayerMask = LayerMask.GetMask("HatStand");

        stands = FindObjectsByType<HatStandTrigger>(FindObjectsInactive.Include);

        foreach (var grab in FindObjectsByType<XRGrabInteractable>(FindObjectsInactive.Include))
        {
            if (!grab.CompareTag("Hat")) continue;

            grab.selectEntered.AddListener(OnGrabbed);
            grab.selectExited.AddListener(OnReleased);
            hats.Add(grab);
        }
    }

    void OnDestroy()
    {
        foreach (var grab in hats)
        {
            if (grab == null) continue;

            grab.selectEntered.RemoveListener(OnGrabbed);
            grab.selectExited.RemoveListener(OnReleased);
        }
    }

    void Update()
    {
        foreach (var hold in holds)
            hold.ghostHover.Update(FindStand(hold), hold.hat.gameObject);
    }

    void OnGrabbed(SelectEnterEventArgs args)
    {
        var hat = args.interactableObject as XRGrabInteractable;
        if (hat == null) return;

        // If the hat was on a stand, the stand is told it was taken off (only that stand reacts)
        foreach (var stand in stands)
            stand.RemoveHatIfOnStand(hat.gameObject);

        holds.Add(new Hold { hat = hat, interactor = args.interactorObject });
    }

    void OnReleased(SelectExitEventArgs args)
    {
        var hat = args.interactableObject as XRGrabInteractable;
        if (hat == null) return;

        Hold hold = holds.Find(h => h.hat == hat);
        if (hold == null) return;

        HatStandTrigger stand = FindStand(hold);
        hold.ghostHover.Clear();
        holds.Remove(hold);

        if (stand != null)
            StartCoroutine(PlaceOnStand(hat, stand));
    }

    // One frame later: the toolkit finishes letting go of the hat (it gives it its speed at the end of the frame),
    // and then the stand snaps it and scores it, which also takes its speed away
    IEnumerator PlaceOnStand(XRGrabInteractable hat, HatStandTrigger stand)
    {
        yield return null;

        // Grabbed again in the meantime
        if (hat.isSelected) yield break;

        if (stand.IsFree)
            stand.ForcePlaceHat(hat.gameObject);
    }

    HatStandTrigger FindStand(Hold hold)
    {
        if (hold.interactor is XRRayInteractor rayInteractor)
            return FindStandPointedAt(rayInteractor);

        return FindStandNear(hold.hat.transform.position);
    }

    HatStandTrigger FindStandPointedAt(XRRayInteractor rayInteractor)
    {
        Transform origin = rayInteractor.rayOriginTransform;
        Ray ray = new Ray(origin.position, origin.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, rayDistance, standLayerMask, QueryTriggerInteraction.Collide))
            return HatStandTrigger.FromCollider(hit.collider);

        return null;
    }

    HatStandTrigger FindStandNear(Vector3 position)
    {
        HatStandTrigger nearest = null;
        float nearestDistance = handReach;

        foreach (var stand in stands)
        {
            float distance = stand.DistanceToSnapPoint(position);
            if (distance <= nearestDistance)
            {
                nearest = stand;
                nearestDistance = distance;
            }
        }

        return nearest;
    }
}
