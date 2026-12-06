using UnityEngine;
using UnityEngine.InputSystem;
using TFM.Puzzle;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// What the two Desktop grabbers have in common: pick up the hat in front of the camera, carry it,
// then let it go or place it on the stand being aimed at.
// The short and the long grabber only differ in their settings (pick-up range, stand distance) and in the long one's crosshair.
public abstract class DesktopHatGrabber : MonoBehaviour
{
    [Header("Input")]
    public InputActionReference interactAction;   // same Interact action as other rigs

    [Header("References")]
    public Camera cam;
    public Transform holdPoint;
    public float pickupRange = 8f;
    public LayerMask pickupMask = ~0;
    public float dropForwardBoost = 0f;

    [Header("Stand aiming")]
    [Tooltip("Layer of the stands (HatStand). Empty = the HatStand layer. The aim ray only sees this layer, so the hat in the hand, walls and statues never block it.")]
    public LayerMask standLayerMask;
    [Tooltip("How far away a stand can be aimed at.")]
    public float standMaxDistance = 3f;

    [Header("Feel")]
    [Tooltip("Seconds the hat takes to fly to the hand when picked up. 0 = it appears in the hand at once.")]
    public float flyToHandSeconds = 0.15f;
    [Tooltip("Seconds the hat takes to glide onto the stand when placed. 0 = it is placed at once.")]
    public float glideToStandSeconds = 0.2f;

    protected XRGrabInteractable held;

    // shows where the held hat would go on the stand being aimed at
    private readonly StandGhostHover ghostHover = new StandGhostHover();

    // lights up the hat that can be picked up
    private readonly HatAimHighlight hatHighlight = new HatAimHighlight();

    // the hat in the hand is hidden while the ghost shows, so the two are never on screen together
    private bool heldHidden;

    // the stands this grabber listens to (HatSnapped) while it is enabled
    private HatStandTrigger[] listenedStands = new HatStandTrigger[0];

    // flying to the hand (positions in the hold point's space)
    private readonly HatFlight handFlight = new HatFlight();

    // gliding onto a stand (positions in the world)
    private readonly HatFlight standGlide = new HatFlight();
    private HatStandTrigger glideStand;

    protected virtual void Awake()
    {
        if (cam == null)
            cam = Camera.main;

        if (standLayerMask.value == 0)
            standLayerMask = LayerMask.GetMask("HatStand");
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

        glideStand = null;
        hatHighlight.Clear();
        ghostHover.Clear();
        SetHeldVisible(true);
    }

    protected virtual void Update()
    {
        // with the hands empty, the hat that can be picked up lights up
        hatHighlight.Update(held == null ? FindHatInFront()?.gameObject : null, Time.time, Time.deltaTime);

        if (held == null) return;

        if (glideStand != null)
        {
            GlideToStand();
            return;
        }

        FlyToHand();

        HatStandTrigger aimedStand = FindStandInFront();
        ghostHover.Update(aimedStand, held.gameObject);
        SetHeldVisible(aimedStand == null || !aimedStand.IsGhostShowing);
    }

    void SetHeldVisible(bool visible)
    {
        if (held == null || heldHidden == !visible) return;

        foreach (var hatRenderer in held.GetComponentsInChildren<Renderer>())
            hatRenderer.enabled = visible;

        heldHidden = !visible;
    }

    // How the hat is turned in the hand: upright, facing the player, the same as it will sit on a stand
    // (a stand turns it 180 degrees), so placing it does not spin it. It follows where the player looks left and right.
    Quaternion HeldRotation()
    {
        return Quaternion.Euler(0f, cam.transform.eulerAngles.y + 180f, 0f);
    }

    // The hat moves from where it was picked up to the hold point, instead of appearing there
    void StartFlyingToHand(Vector3 worldPosition, Quaternion worldRotation)
    {
        handFlight.Begin(holdPoint.InverseTransformPoint(worldPosition), worldRotation, flyToHandSeconds);

        handFlight.Evaluate(Vector3.zero, HeldRotation(), out Vector3 position, out Quaternion rotation);
        held.transform.localPosition = position;
        held.transform.rotation = rotation;
    }

    void FlyToHand()
    {
        // arrived: stay at the hold point
        if (handFlight.IsDone)
        {
            held.transform.localPosition = Vector3.zero;
            held.transform.rotation = HeldRotation();
            return;
        }

        handFlight.Advance(Time.deltaTime);

        handFlight.Evaluate(Vector3.zero, HeldRotation(), out Vector3 position, out Quaternion rotation);
        held.transform.localPosition = position;
        held.transform.rotation = rotation;
    }

    // The hat stays in the hand (so the stands ignore it on the way) until it arrives at the stand
    void GlideToStand()
    {
        standGlide.Advance(Time.deltaTime);

        standGlide.Evaluate(glideStand.SnapPosition, glideStand.SnapRotation, out Vector3 position, out Quaternion rotation);
        held.transform.SetPositionAndRotation(position, rotation);

        if (standGlide.IsDone)
        {
            var stand = glideStand;
            glideStand = null;
            LetGo(stand);
        }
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
        var rb = grab.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.constraints = RigidbodyConstraints.None;
        }

        grab.enabled = false;

        Vector3 startPosition = grab.transform.position;
        Quaternion startRotation = grab.transform.rotation;

        grab.transform.SetParent(holdPoint, worldPositionStays: false);
        held = grab;

        StartFlyingToHand(startPosition, startRotation);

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
        if (glideStand != null) return;

        ghostHover.Clear();
        SetHeldVisible(true);

        // Try to find stand in front
        HatStandTrigger stand = FindStandInFront();

        // A free stand: the hat glides there first and is let go when it arrives
        if (stand != null && stand.IsFree && glideToStandSeconds > 0f)
        {
            glideStand = stand;
            standGlide.Begin(held.transform.position, held.transform.rotation, glideToStandSeconds);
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
            var rb = held.GetComponent<Rigidbody>();
            if (rb != null && cam != null && dropForwardBoost > 0f)
                rb.linearVelocity = cam.transform.forward * dropForwardBoost;
        }

        FinishRelease();
    }

    // Called when a stand takes the hat (the stand's HatSnapped event)
    public void ForceFullReleaseIfHolding(GameObject hat)
    {
        if (held == null) return;
        if (held.gameObject != hat) return;

        ghostHover.Clear();
        GiveHatBackToPhysics();
        FinishRelease();
    }

    // Detach the hat from the hand and let physics move it again
    void GiveHatBackToPhysics()
    {
        held.transform.SetParent(null, true);

        var rb = held.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
            rb.constraints = RigidbodyConstraints.None;
        }
    }

    // The hat is no longer in the hand
    void FinishRelease()
    {
        SetHeldVisible(true);

        // Re-enable XR grab so VR/desktop can pick up later
        held.enabled = true;

        // hide the clue and write SUELTA, same as in VR
        var clue = held.GetComponent<ShowClueOnGrab>();
        if (clue != null) clue.HandleRelease();

        held = null;
    }
}
