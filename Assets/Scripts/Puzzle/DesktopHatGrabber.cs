using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// What the two Desktop grabbers have in common: pick up the hat in front of the camera, carry it,
// then let it go or place it on the stand being aimed at.
// Each grabber only says how it finds that stand and what its crosshair does.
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

    protected XRGrabInteractable held;

    // shows where the held hat would go on the stand being aimed at
    private readonly StandGhostHover ghostHover = new StandGhostHover();

    protected virtual void Awake()
    {
        if (cam == null)
            cam = Camera.main;
    }

    protected virtual void OnEnable()
    {
        if (interactAction != null)
            interactAction.action.performed += OnInteract;
    }

    protected virtual void OnDisable()
    {
        if (interactAction != null)
            interactAction.action.performed -= OnInteract;

        ghostHover.Clear();
    }

    protected virtual void Update()
    {
        if (held != null)
            ghostHover.Update(FindStandInFront(), held.gameObject);
    }

    // The stand the camera is aimed at, or null
    protected abstract HatStandTrigger FindStandInFront();

    // Each grabber shows or hides its crosshair here
    protected virtual void OnHatPickedUp() { }
    protected virtual void OnHatReleased() { }

    void OnInteract(InputAction.CallbackContext ctx)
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

    protected void TryPickup()
    {
        if (cam == null) return;

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, pickupRange, pickupMask, QueryTriggerInteraction.Ignore))
            return;

        if (!hit.collider.CompareTag("Hat")) return;

        var grab = hit.collider.GetComponentInParent<XRGrabInteractable>();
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

        grab.transform.SetParent(holdPoint, worldPositionStays: false);
        grab.transform.localPosition = Vector3.zero;
        grab.transform.localRotation = Quaternion.identity;

        held = grab;

        // show the clue and write AGARRE / PISTA, same as in VR
        var clue = grab.GetComponent<ShowClueOnGrab>();
        if (clue != null) clue.HandleGrab();

        // If the hat was on a stand, tell the stands it was taken off (only that stand reacts)
        foreach (var stand in FindObjectsByType<HatStandTrigger>(FindObjectsInactive.Exclude))
            stand.RemoveHatIfOnStand(grab.gameObject);

        OnHatPickedUp();
    }

    protected void TryDropOrPlace()
    {
        if (held == null) return;

        ghostHover.Clear();

        // Try to find stand in front
        HatStandTrigger stand = FindStandInFront();

        GiveHatBackToPhysics();

        if (stand != null)
        {
            // Let stand snap + handle scoring
            stand.ForcePlaceHat(held.gameObject);

            // A stand that takes the hat makes this grabber let go of it (ForceFullReleaseIfHolding),
            // which already did everything below. A stand that refuses it leaves the hat in the hand.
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

    // Called by HatStandTrigger.ForceHandReleaseDesktop() when a stand takes the hat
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
        // Re-enable XR grab so VR/desktop can pick up later
        held.enabled = true;

        // hide the clue and write SUELTA, same as in VR
        var clue = held.GetComponent<ShowClueOnGrab>();
        if (clue != null) clue.HandleRelease();

        held = null;

        OnHatReleased();
    }
}
