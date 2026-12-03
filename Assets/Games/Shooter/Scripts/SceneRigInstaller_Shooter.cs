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
    /// Switches on the gun for this round. The eye gun is only on the VR rig, the voice gun only
    /// on the Desktop rig.
    /// </summary>
    private void SelectGun(GameObject rig)
    {
        var mouseGun = rig.GetComponentInChildren<FuncionamientoPistola>(true);
        var voiceGun = rig.GetComponentInChildren<ReconocimientoVoz>(true);
        var eyeGun = rig.GetComponentInChildren<EyeGun>(true);

        var version = SelectedShooterVersion.Current;

        if (eyeGun != null)
        {
            // The whole object, because it also holds the eye tracker framework
            bool isEyeRound = version == ShooterVersion.EyeControl;
            eyeGun.gameObject.SetActive(isEyeRound);
            if (mouseGun != null) mouseGun.enabled = !isEyeRound;
        }

        if (mouseGun == null || voiceGun == null) return;

        bool isVoiceRound = version == ShooterVersion.Voice;
        mouseGun.enabled = !isVoiceRound;
        voiceGun.enabled = isVoiceRound;
    }
}
