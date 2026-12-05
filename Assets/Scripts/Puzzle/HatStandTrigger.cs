using System.Collections;
using TFM.Puzzle;
using UnityEngine;

public class HatStandTrigger : MonoBehaviour
{
    [Header("Correct hat name (no '(Clone)')")]
    public string correctHatName;

    // occupancy state
    private GameObject currentOccupant = null;

    private StandRules rules;

    [Header("Cooldown & Debounce")]
    public float regrabCooldownSeconds = 2f;    // after removal
    public float occupyDebounceSeconds = 0.15f; // ignore trig events right after snap
    public float releaseDistance = 0.20f;       // how far from SnapPoint to consider "really left"
    private float cooldownUntil = 0f;
    private float ignoreEventsUntil = 0f;

    [Header("Snapping")]
    public GameObject SnapPoint;
    public float settleKinematicTime = 0.15f;
    public Vector3 SnapPosition => SnapPoint ? SnapPoint.transform.position : transform.position;

    // With a SnapPoint the hat always faces the same way (fixed yaw of 180 degrees); without one it follows the stand
    public Quaternion SnapRotation => SnapPoint ? Quaternion.Euler(0f, 180f, 0f) : Quaternion.Euler(0f, transform.eulerAngles.y, 0f);

    public bool IsFree => currentOccupant == null || !IsInsideHoldArea(currentOccupant);

    [Header("Placement preview")]
    [Tooltip("Translucent material of the ghost that shows where the hat in the player's hand would go. The same for every stand, so it does not tell which hat belongs here.")]
    public Material ghostMaterial;
    private GameObject ghost;

    private void Awake()
    {
        rules = new StandRules(correctHatName);
    }

    private void OnDestroy()
    {
        if (ghost != null) Destroy(ghost);
    }

    // Shows a see-through copy of the hat at the snap point, exactly where the hat would end up
    public void ShowGhost(GameObject hat)
    {
        if (!IsFree || ghostMaterial == null)
        {
            HideGhost();
            return;
        }

        var hatMesh = hat.GetComponent<MeshFilter>();
        if (hatMesh == null) return;

        if (ghost == null) CreateGhost();

        ghost.GetComponent<MeshFilter>().sharedMesh = hatMesh.sharedMesh;
        UseGhostMaterialOnEveryPart(hatMesh.sharedMesh.subMeshCount);
        ghost.transform.SetPositionAndRotation(SnapPosition, SnapRotation);
        ghost.transform.localScale = hat.transform.lossyScale;
        ghost.SetActive(true);
    }

    // True while the ghost is on show (the grabber hides the hat in the hand then, so it does not cover the ghost)
    public bool IsGhostShowing => ghost != null && ghost.activeSelf;

    // The stand a collider belongs to. The script is on the stand's invisible zone, a child of the stand's body,
    // so a ray that hits the body (the pole, the base) has to look down to find it.
    public static HatStandTrigger FromCollider(Collider collider)
    {
        var stand = collider.GetComponentInParent<HatStandTrigger>();
        return stand != null ? stand : collider.GetComponentInChildren<HatStandTrigger>();
    }

    // True while this hat is the one sitting on this stand
    public bool HoldsHat(GameObject hatRoot)
    {
        return currentOccupant == hatRoot && IsInsideHoldArea(hatRoot);
    }

    public float DistanceToSnapPoint(Vector3 position)
    {
        return Vector3.Distance(position, SnapPosition);
    }

    public void HideGhost()
    {
        if (ghost != null) ghost.SetActive(false);
    }

    // A hat is made of several parts (submeshes), and Unity draws a part only if the renderer has a material for it.
    // With a single material only the first part of the hat would show, so the ghost gets the ghost material once per part.
    void UseGhostMaterialOnEveryPart(int partCount)
    {
        var ghostRenderer = ghost.GetComponent<MeshRenderer>();
        if (ghostRenderer.sharedMaterials.Length == partCount) return;

        var materials = new Material[partCount];
        for (int i = 0; i < partCount; i++)
            materials[i] = ghostMaterial;

        ghostRenderer.sharedMaterials = materials;
    }

    void CreateGhost()
    {
        ghost = new GameObject("HatGhost");
        ghost.AddComponent<MeshFilter>();

        var ghostRenderer = ghost.AddComponent<MeshRenderer>();
        ghostRenderer.sharedMaterial = ghostMaterial;
        ghostRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        ghostRenderer.receiveShadows = false;
    }

    void Reset()
    {
        var col = GetComponent<Collider>();
        if (col) col.isTrigger = true;
    }

    void OnTriggerEnter(Collider other) => TryAcceptHat(other, false);
    void OnTriggerStay(Collider other) => TryAcceptHat(other, true);

    void OnTriggerExit(Collider other)
    {
        var root = GetHatRoot(other);
        if (root == null) return;

        // Ignore noisy exits during debounce window
        if (Time.time < ignoreEventsUntil) return;

        // Only clear if this exact occupant is truly away from the snap area
        if (currentOccupant != null && root == currentOccupant)
        {
            if (!IsInsideHoldArea(root))
            {
                RemoveHat(root);
            }
        }
    }

    public void RemoveHat(GameObject hatRoot)
    {
        if (rules.Remove(HatNames.Clean(hatRoot.name)))
        {
            Debug.Log($"[Stand {name}] Correct hat REMOVED.");
            PuzzleLogsManager.Instance?.RegistrarRemoverSombrero(HatNames.Clean(hatRoot.name), correctHatName);
        }
        currentOccupant = null;
        cooldownUntil = Time.time + regrabCooldownSeconds;
    }

    // The Desktop grabbers call this on every stand when a hat is picked up; only the stand holding it reacts
    public void RemoveHatIfOnStand(GameObject hatRoot)
    {
        if (currentOccupant != hatRoot) return;

        RemoveHat(hatRoot);
    }

    void TryAcceptHat(Collider other, bool fromStay)
    {
        if (Time.time < cooldownUntil) return;

        var hatRoot = GetHatRoot(other);
        if (hatRoot == null) return;

        // Must be tagged on the root OR collider
        if (!(other.CompareTag("Hat") || hatRoot.CompareTag("Hat"))) return;

        // If stand looks occupied (occupant still inside hold area), refuse any other hat
        if (IsOccupiedByAnother(hatRoot)) return;

        // If same hat already registered as occupant (extra colliders firing), ignore
        if (currentOccupant == hatRoot) return;

        // In VR a hat is only placed on purpose, when the player lets go of it (VRHatPlacement calls ForcePlaceHat),
        // never by touching the zone
        if (!IsDesktop()) return;

        // On Desktop a hat in the player's hand is only placed when the player presses the key (ForcePlaceHat)
        if (IsHeldByDesktopPlayer(hatRoot)) return;

        // Accept & snap
        AcceptHat(hatRoot, !fromStay);
    }

    bool IsHeldByDesktopPlayer(GameObject hatRoot)
    {
        var grabber = FindAnyObjectByType<DesktopHatGrabber>();
        return grabber != null && grabber.IsHolding(hatRoot);
    }

    GameObject GetHatRoot(Collider col)
    {
        var rb = col.attachedRigidbody ?? col.GetComponentInParent<Rigidbody>();
        return rb ? rb.gameObject : null;
    }

    bool IsOccupiedByAnother(GameObject incomingRoot)
    {
        if (currentOccupant == null) return false;
        // Treat as occupied only if the current occupant is still inside the hold area
        if (IsInsideHoldArea(currentOccupant) && currentOccupant != incomingRoot)
            return true;
        // If occupant drifted out, free it
        if (!IsInsideHoldArea(currentOccupant))
            currentOccupant = null;
        return false;
    }

    bool IsInsideHoldArea(GameObject hatRoot)
    {
        var refPos = (SnapPoint ? SnapPoint.transform.position : transform.position);
        return Vector3.Distance(hatRoot.transform.position, refPos) <= releaseDistance;
    }

    void SnapAndSettle(GameObject hatRoot)
    {
        var rb = hatRoot.GetComponent<Rigidbody>();
        if (!rb) return;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.None;

        hatRoot.transform.SetParent(null, true);
        hatRoot.transform.position = SnapPosition;
        hatRoot.transform.rotation = SnapRotation;

        StartCoroutine(FinishSnap(rb));
    }

    IEnumerator FinishSnap(Rigidbody rb)
    {
        yield return new WaitForSeconds(settleKinematicTime);
        rb.isKinematic = false;
        rb.useGravity = true;
        rb.constraints = RigidbodyConstraints.FreezeAll; // your HatGrabPhysicsReset frees on grab
    }

    void ForceHandReleaseDesktop(GameObject hatRoot)
    {
        var grabber = FindAnyObjectByType<DesktopHatGrabber>();
        if (grabber != null)
            grabber.ForceFullReleaseIfHolding(hatRoot);
    }

    public void ForcePlaceHat(GameObject hatRoot)
    {
        if (!hatRoot) return;
        if (Time.time < cooldownUntil) return;
        if (IsOccupiedByAnother(hatRoot)) return;
        AcceptHat(hatRoot, true);
    }
    void AcceptHat(GameObject hatRoot, bool logWrongHat)
    {
        SnapAndSettle(hatRoot);
        currentOccupant = hatRoot;
        ignoreEventsUntil = Time.time + occupyDebounceSeconds;

        if (IsDesktop())
            ForceHandReleaseDesktop(hatRoot);

        string incoming = HatNames.Clean(hatRoot.name);
        var result = rules.Place(incoming);
        switch (result)
        {
            case PlacementResult.Correct:
                PuzzleLogsManager.Instance?.RegistrarColocacionCorrecta(incoming, correctHatName);
                break;
            case PlacementResult.Wrong:
                if (logWrongHat)
                    PuzzleLogsManager.Instance?.RegistrarColocacionIncorrecta(incoming, correctHatName);
                break;
            case PlacementResult.Ignored:
            default:
                break;
        }
    }

    static bool IsDesktop() =>
        GameSettings.Instance != null && GameSettings.Instance.CurrentMode == GameMode.Desktop;
}