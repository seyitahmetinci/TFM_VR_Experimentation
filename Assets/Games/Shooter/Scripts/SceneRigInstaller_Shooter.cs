using UnityEngine;
using TFM.Shooter;

public class SceneRigInstaller_Shooter : MonoBehaviour
{
    [Header("Rig Prefabs")]
    [SerializeField] private GameObject desktopRigPrefab;          // normal Desktop rig
    [SerializeField] private GameObject vrRigPrefab;               // XR Origin rig

    [Header("Scene References")]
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

        var spawnPosition = spawnPoint ? spawnPoint.position : Vector3.zero;
        var spawnRotation = spawnPoint ? spawnPoint.rotation : Quaternion.identity;
        var rig = Instantiate(prefab, spawnPosition, spawnRotation);
        SelectGun(rig);
    }

    private GameObject ChooseRigPrefab(GameMode mode)
    {
        return mode == GameMode.VR ? vrRigPrefab : desktopRigPrefab;
    }

    /// <summary>
    /// Switches on the gun for this round, on rigs that hold both guns.
    /// </summary>
    private void SelectGun(GameObject rig)
    {
        var mouseGun = rig.GetComponentInChildren<FuncionamientoPistola>(true);
        var voiceGun = rig.GetComponentInChildren<ReconocimientoVoz>(true);
        if (mouseGun == null || voiceGun == null) return;

        bool isVoiceRound = SelectedShooterVersion.Current == ShooterVersion.Voice;
        mouseGun.enabled = !isVoiceRound;
        voiceGun.enabled = isVoiceRound;
    }
}
