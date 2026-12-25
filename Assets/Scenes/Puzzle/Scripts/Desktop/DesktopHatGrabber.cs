using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// What the two Desktop grabbers have in common: pick up the hat in front of the camera, carry it,
// then let it go or place it on the stand being aimed at.
// The short and the long grabber only differ in their settings (pick-up range, stand distance) and in the long one's crosshair.
public abstract class DesktopHatGrabber : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference interactAction;   // same Interact action as other rigs

    [Header("References")]
    [SerializeField] private Camera cam;
    [SerializeField] private Transform holdPoint;
    [SerializeField] private float pickupRange = 8f;
    [SerializeField] private LayerMask pickupMask = ~0;
    [SerializeField] private float dropForwardBoost = 0f;

    [Header("Stand aiming")]
    [Tooltip("Layer of the stands (HatStand). Empty = the HatStand layer. The aim ray only sees this layer, so the hat in the hand, walls and statues never block it.")]
    [SerializeField] private LayerMask standLayerMask;
    [Tooltip("How far away a stand can be aimed at.")]
    [SerializeField] private float standMaxDistance = 3f;

    [Header("Feel")]
    [Tooltip("Seconds the hat takes to fly to the hand when picked up. 0 = it appears in the hand at once.")]
    [SerializeField] private float flyToHandSeconds = 0.15f;
    [Tooltip("Seconds the hat takes to glide onto the stand when placed. 0 = it is placed at once.")]
    [SerializeField] private float glideToStandSeconds = 0.2f;

    protected XRGrabInteractable held;

    // what the player sees while aiming: the hat that can be picked up lights up, the aimed stand shows a ghost of the held hat
    private readonly HatAimFeedback feedback = new HatAimFeedback();

    // the stands this grabber listens to (HatSnapped) while it is enabled
    private HatStandTrigger[] listenedStands = new HatStandTrigger[0];

    // moves the hat while it is carried: flies to the hand, glides onto a stand
    private readonly HatCarrier carrier = new HatCarrier();

    protected virtual void Awake()
    {
        if (cam == null)
            cam = Camera.main;

        if (standLayerMask.value == 0)
            standLayerMask = LayerMask.GetMask("HatStand");

        // the hat has glided onto the stand: let go of it there
        carrier.ArrivedAtStand += LetGo;
    }

    protected virtual void OnEnable()
    {
        if (interactAction != null)
            interactAction.action.performed += HandleInteract;

        // A stand that takes the hat tells us, so that the hat leaves the hand
        listenedStands = FindObjectsByType<HatStandTrigger>(FindObjectsInactive.Include);
        foreach (var stand in listenedStands)
            stand.HatSnapped += ForceFullReleaseIfHolding;
    }

    protected virtual void OnDisable()
    {
        if (interactAction != null)
            interactAction.action.performed -= HandleInteract;

        foreach (var stand in listenedStands)
        {
            if (stand != null) stand.HatSnapped -= ForceFullReleaseIfHolding;
        }
        listenedStands = new HatStandTrigger[0];

        carrier.Cancel();
        feedback.SwitchOff(held != null ? held.gameObject : null);
    }

    protected virtual void Update()
    {
        // with the hands empty, the hat that can be picked up lights up
        feedback.HatToPickUp(held == null ? FindHatInFront()?.gameObject : null);

        if (held == null) return;

        if (carrier.IsGliding)
        {
            carrier.Glide();
            return;
        }

        carrier.FlyToHand();

        feedback.HeldHatAimedAt(held.gameObject, FindStandInFront());
    }

    // The stand the camera is aimed at, or null
    protected HatStandTrigger FindStandInFront()
    {
        if (cam == null) return null;

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, standMaxDistance, standLayerMask, QueryTriggerInteraction.Collide))
            return HatStandTrigger.FromCollider(hit.collider);

        return null;
    }

    // Not called OnInteract: the rig's PlayerInput sends a message with that name, and Unity cannot call a private method of a base class by name
    void HandleInteract(InputAction.CallbackContext ctx)
    {
        if (held == null)
            TryPickup();
        else
            TryDropOrPlace();
    }

    // The stands ask this to ignore a hat that is in the player's hand
    public bool IsHolding(GameObject hat)
    {
        return held != null && held.gameObject == hat;
    }

    // The hat the camera is aimed at and could pick up, or null
    protected XRGrabInteractable FindHatInFront()
    {
        if (cam == null) return null;

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, pickupRange, pickupMask, QueryTriggerInteraction.Ignore))
            return null;

        if (!hit.collider.CompareTag("Hat")) return null;

        return hit.collider.GetComponentInParent<XRGrabInteractable>();
    }

    protected void TryPickup()
    {
        var grab = FindHatInFront();
        if (grab == null) return;

        // Take manual control: the Desktop player carries the hat, not the XR interactor
        HatBody.SwitchPhysicsOff(grab.gameObject);

        grab.enabled = false;

        Vector3 startPosition = grab.transform.position;
        Quaternion startRotation = grab.transform.rotation;

        grab.transform.SetParent(holdPoint, worldPositionStays: false);
        held = grab;

        carrier.BeginFlyToHand(grab.transform, holdPoint, cam, startPosition, startRotation, flyToHandSeconds);

        // show the clue and write AGARRE / PISTA, same as in VR
        var clue = grab.GetComponent<ShowClueOnGrab>();
        if (clue != null) clue.HandleGrab();

        // If the hat was on a stand, tell the stands it was taken off (only that stand reacts)
        foreach (var stand in FindObjectsByType<HatStandTrigger>(FindObjectsInactive.Exclude))
            stand.RemoveHatIfOnStand(grab.gameObject);
    }

    protected void TryDropOrPlace()
    {
        if (held == null) return;

        // the hat is already gliding to a stand
        if (carrier.IsGliding) return;

        feedback.HeldHatLetGo(held.gameObject);

        // Try to find stand in front
        HatStandTrigger stand = FindStandInFront();

        // A free stand: the hat glides there first and is let go when it arrives
        if (stand != null && stand.IsFree && glideToStandSeconds > 0f)
        {
            carrier.BeginGlide(held.transform, stand, glideToStandSeconds);
            return;
        }

        LetGo(stand);
    }

    // Let go of the hat: on the stand if there is one (it snaps and scores the hat), otherwise in the world
    void LetGo(HatStandTrigger stand)
    {
        GiveHatBackToPhysics();

        if (stand != null)
        {
            // Let stand snap + handle scoring
            stand.ForcePlaceHat(held.gameObject);

            // A stand that takes the hat makes this grabber let go of it (ForceFullReleaseIfHolding),
            // which already did everything below. A stand that refuses it (busy or cooling down)
            // leaves the hat where it is, and it is let go here.
            if (held == null) return;
        }
        else
        {
            // Normal drop in world with optional forward boost
            if (cam != null && dropForwardBoost > 0f)
                HatBody.Push(held.gameObject, cam.transform.forward * dropForwardBoost);
        }

        FinishRelease();
    }

    // Called when a stand takes the hat (the stand's HatSnapped event)
    public void ForceFullReleaseIfHolding(GameObject hat)
    {
        if (held == null) return;
        if (held.gameObject != hat) return;

        feedback.HideGhost();
        GiveHatBackToPhysics();
        FinishRelease();
    }

    // Detach the hat from the hand and let physics move it again
    void GiveHatBackToPhysics()
    {
        held.transform.SetParent(null, true);
        HatBody.SwitchPhysicsOn(held.gameObject);
    }

    // The hat is no longer in the hand
    void FinishRelease()
    {
        feedback.HeldHatLetGo(held.gameObject);

        // Re-enable XR grab so VR/desktop can pick up later
        held.enabled = true;

        // hide the clue and write SUELTA, same as in VR
        var clue = held.GetComponent<ShowClueOnGrab>();
        if (clue != null) clue.HandleRelease();

        held = null;
    }
}
