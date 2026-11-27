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

    private void Start()
    {
        if (GameSettings.Instance.HasSavedMode())
            Install();
    }

    private void Install()
    {
        var mode = GameSettings.Instance.CurrentMode;
        XRBootstrapper.Instance.ApplyMode(mode);

        var prefab = ChooseRigPrefab(mode);

        if (prefab == null)
        {
            Debug.LogError("[SceneRigInstaller_Shooter] Assign rig prefabs in the Inspector.");
            return;
        }

        var pos = spawnPoint ? spawnPoint.position : Vector3.zero;
        var rot = spawnPoint ? spawnPoint.rotation : Quaternion.identity;
        var rig = Instantiate(prefab, pos, rot);

        ApplyControllerSelectionToRig(rig);
    }

    private GameObject ChooseRigPrefab(GameMode mode)
    {
        if (mode == GameMode.VR) return vrRigPrefab;

        bool isVoiceRound = vozObject != null
              && PlayerPrefs.GetString("ObjectToActivate", "") == vozObject.name;
        return isVoiceRound ? desktopRigPrefab_Voz : desktopRigPrefab;
    }

    /// <summary>
    /// Switches on the saved controller object inside the spawned rig.
    /// </summary>
    private void ApplyControllerSelectionToRig(GameObject rigRoot)
    {
        string controllerName = PlayerPrefs.GetString("ControllerToActivate", "");
        if (string.IsNullOrEmpty(controllerName)) return;
          
        var ctrl = FindChild(rigRoot.transform, controllerName);
        if (ctrl == null)
        {
            Debug.LogWarning($"[RigInstall] Could not find controller '{controllerName}' under rig '{rigRoot.name}'");
            return;
        }

        ctrl.SetActive(true);
        Debug.Log($"[RigInstall] Activated controller in rig: {controllerName}");
    }

    private GameObject FindChild(Transform root, string targetName)
    {
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
        {
            if (t.name == targetName)
                return t.gameObject;
        }
        return null;
    }
}
