using UnityEngine;

public class SceneRigInstaller_Shooter : MonoBehaviour
{
    [Header("Rig Prefabs")]
    [SerializeField] private GameObject desktopRigPrefab;          // normal Desktop rig
    [SerializeField] private GameObject desktopRigPrefab_Voz;      // Desktop rig for voice control
    [SerializeField] private GameObject vrRigPrefab;               // XR Origin rig

    [Header("Scene References")]
    [SerializeField] private GameObject vozObject;                 // if active -> use voice desktop rig
    [SerializeField] private Transform spawnPoint;

    void Start()
    {
        if (GameSettings.Instance.HasSavedMode())
            Install();
    }

    void Install()
    {
        var mode = GameSettings.Instance.CurrentMode;
        XRBootstrapper.Instance.ApplyMode(mode);

        // --- pick rig prefab ---
        var prefab = ChooseRigPrefab(mode);

        if (prefab == null)
        {
            Debug.LogError("[SceneRigInstaller_Shooter] Assign rig prefabs in the Inspector.");
            return;
        }

        // --- spawn rig ---
        var pos = spawnPoint ? spawnPoint.position : Vector3.zero;
        var rot = spawnPoint ? spawnPoint.rotation : Quaternion.identity;
        var rig = Instantiate(prefab, pos, rot);

        // --- NEW: activate the correct sub-objects for this rig ---
        ApplyControllerSelectionToRig(rig);
    }

    private GameObject ChooseRigPrefab(GameMode mode)
    {
        if (mode == GameMode.VR) return vrRigPrefab;

        bool isVoiceRound = vozObject != null && vozObject.activeInHierarchy;
        return isVoiceRound ? desktopRigPrefab_Voz : desktopRigPrefab;
    }

    /// <summary>
    /// Switches on the saved controller object inside the spawned rig.
    /// </summary>
    void ApplyControllerSelectionToRig(GameObject rigRoot)
    {
        if (rigRoot == null) return;

        string controllerName = PlayerPrefs.GetString("ControllerToActivate", "");

        if (!string.IsNullOrEmpty(controllerName))
        {
            var ctrl = FindChildRecursive(rigRoot.transform, controllerName);
            if (ctrl != null)
            {
                ctrl.SetActive(true);
                Debug.Log($"[RigInstall] Activated controller in rig: {controllerName}");
            }
            else
            {
                Debug.LogWarning($"[RigInstall] Could not find controller '{controllerName}' under rig '{rigRoot.name}'");
            }
        }
    }

    /// <summary>
    /// Recursively search by name in children of root.
    /// (Works even if the object is inactive in the prefab.)
    /// </summary>
    GameObject FindChildRecursive(Transform root, string targetName)
    {
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
        {
            if (t.name == targetName)
                return t.gameObject;
        }
        return null;
    }
}
