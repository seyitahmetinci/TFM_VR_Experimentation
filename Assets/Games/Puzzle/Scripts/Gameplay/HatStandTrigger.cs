using System.Collections;
using TFM.Puzzle;
using UnityEngine;
using UnityEngine.Serialization;

public class HatStandTrigger : MonoBehaviour
{
    [Header("Correct hat name (no '(Clone)')")]
    public string correctHatName;

    // occupancy state
    private GameObject currentOccupant = null;

    private StandRules rules;

    // Announcements for whoever wants to react (sounds, particles, ...), so they do not have to live in the stand's rules
    public event System.Action<GameObject, PlacementResult> HatPlaced;  // after the hat was snapped and scored
    public event System.Action<GameObject> HatRemoved;                  // after a hat was taken off this stand

    [Header("Occupancy")]
    public float releaseDistance = 0.20f;       // how far from the snap point to consider "really left"

    [Header("Snapping")]
    [FormerlySerializedAs("SnapPoint")]
    [SerializeField] private GameObject snapPoint;
    public float settleKinematicTime = 0.15f;
    public Vector3 SnapPosition => snapPoint ? snapPoint.transform.position : transform.position;

    // With a snap point the hat always faces the same way (fixed yaw of 180 degrees); without one it follows the stand
    public Quaternion SnapRotation => snapPoint ? Quaternion.Euler(0f, 180f, 0f) : Quaternion.Euler(0f, transform.eulerAngles.y, 0f);

    public bool IsFree => StandOccupancy.IsFree(currentOccupant != null, OccupantIsInsideHoldArea());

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

    public void RemoveHat(GameObject hatRoot)
    {
        if (rules.Remove(HatNames.Clean(hatRoot.name)))
        {
            Debug.Log($"[Stand {name}] Correct hat REMOVED.");
            PuzzleLogsManager.Instance?.RegistrarRemoverSombrero(HatNames.Clean(hatRoot.name), correctHatName);
        }
        currentOccupant = null;
        HatRemoved?.Invoke(hatRoot);
    }

    // The Desktop grabbers call this on every stand when a hat is picked up; only the stand holding it reacts
    public void RemoveHatIfOnStand(GameObject hatRoot)
    {
        if (currentOccupant != hatRoot) return;

        RemoveHat(hatRoot);
    }

    bool IsOccupiedByAnother(GameObject incomingRoot)
    {
        bool hasOccupant = currentOccupant != null;
        bool occupantIsInside = OccupantIsInsideHoldArea();
        bool occupantIsIncoming = currentOccupant == incomingRoot;

        // If the occupant drifted out, the stand forgets it
        if (StandOccupancy.ShouldForgetOccupant(hasOccupant, occupantIsInside))
            currentOccupant = null;

        return StandOccupancy.IsOccupiedByAnother(hasOccupant, occupantIsInside, occupantIsIncoming);
    }

    bool OccupantIsInsideHoldArea()
    {
        return currentOccupant != null && IsInsideHoldArea(currentOccupant);
    }

    bool IsInsideHoldArea(GameObject hatRoot)
    {
        var refPos = (snapPoint ? snapPoint.transform.position : transform.position);
        return StandOccupancy.IsInsideHoldArea(Vector3.Distance(hatRoot.transform.position, refPos), releaseDistance);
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
        if (IsOccupiedByAnother(hatRoot)) return;
        AcceptHat(hatRoot);
    }

    void AcceptHat(GameObject hatRoot)
    {
        SnapAndSettle(hatRoot);
        currentOccupant = hatRoot;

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
                PuzzleLogsManager.Instance?.RegistrarColocacionIncorrecta(incoming, correctHatName);
                break;
            case PlacementResult.Ignored:
            default:
                break;
        }

        HatPlaced?.Invoke(hatRoot, result);
    }

    static bool IsDesktop() =>
        GameSettings.Instance != null && GameSettings.Instance.CurrentMode == GameMode.Desktop;
}