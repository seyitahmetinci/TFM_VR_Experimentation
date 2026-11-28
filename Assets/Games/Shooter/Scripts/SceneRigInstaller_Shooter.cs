using UnityEngine;
using UnityEngine.Serialization;

public class SceneRigInstaller_Shooter : MonoBehaviour
{
    [Header("Rig Prefabs")]
    [SerializeField] private GameObject desktopRigPrefab;          // normal Desktop rig
    [SerializeField] private GameObject vrRigPrefab;               // XR Origin rig

    [Header("Scene References")]
    [FormerlySerializedAs("vozObject")]
    [SerializeField] private GameObject voiceVersionObject;        // the voice version; if chosen in the menu -> use the voice gun
    [SerializeField] private Transform spawnPoint;

    [Header("Extra Effects")]
    [SerializeField] private bool extraEffects;                     // keep off for experiments
    public bool ExtraEffects => extraEffects;
    [SerializeField] private TargetEffects targetEffects;
    [SerializeField] private AudioSource ambientSound;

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
        SelectGun(rig);
        ApplyExtraEffects(rig);
        ApplyControllerSelectionToRig(rig);
    }

    private GameObject ChooseRigPrefab(GameMode mode)
    {
        return mode == GameMode.VR ? vrRigPrefab : desktopRigPrefab;
    }

    private bool IsVoiceRound()
    {
        return voiceVersionObject != null
            && PlayerPrefs.GetString("ObjectToActivate", "") == voiceVersionObject.name;
    }

    /// <summary>
    /// Switches on the gun for this round, on rigs that hold both guns.
    /// </summary>
    private void SelectGun(GameObject rig)
    {
        var mouseGun = rig.GetComponent<FuncionamientoPistola>();
        var voiceGun = rig.GetComponent<ReconocimientoVoz>();
        if (mouseGun == null || voiceGun == null) return;

        bool isVoiceRound = IsVoiceRound();
        mouseGun.enabled = !isVoiceRound;
        voiceGun.enabled = isVoiceRound;
    }

    /// <summary>
    /// Applies the extra effects switch to the rig and the scene.
    /// </summary>
    private void ApplyExtraEffects(GameObject rig)
    {
        var shotEffects = rig.GetComponent<ShotEffects>();
        if (shotEffects != null) shotEffects.enabled = extraEffects;

        var screenEffects = rig.GetComponent<ScreenEffects>();
        if (screenEffects != null) screenEffects.enabled = extraEffects;

        if (targetEffects != null) targetEffects.enabled = extraEffects;
        if (extraEffects && ambientSound != null) ambientSound.Play();
        if (extraEffects) RenderSettings.fog = true;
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
