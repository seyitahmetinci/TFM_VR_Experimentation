using UnityEngine;
using TFM.Shooter;

public class SceneRigInstaller_Shooter : MonoBehaviour
{
    private const string RevolverName = "Revolver_LP";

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
    /// Switches on the gun for this round. The eye gun is only on the VR rig.
    /// </summary>
    private void SelectGun(GameObject rig)
    {
        var mouseGun = rig.GetComponentInChildren<FuncionamientoPistola>(true);
        var voiceGun = rig.GetComponentInChildren<ReconocimientoVoz>(true);
        var eyeGun = rig.GetComponentInChildren<EyeGun>(true);

        var version = SelectedShooterVersion.Current;
        bool isVoiceRound = version == ShooterVersion.Voice;
        bool isEyeRound = version == ShooterVersion.EyeControl;

        if (mouseGun != null && voiceGun != null)
        {
            mouseGun.enabled = !isVoiceRound;
            voiceGun.enabled = isVoiceRound;
        }

        if (eyeGun != null)
        {
            // The whole object, because it also holds the eye tracker framework
            eyeGun.gameObject.SetActive(isEyeRound);

            // The eye gun replaces the trigger. This comes last so that it wins
            if (isEyeRound && mouseGun != null)
            {
                mouseGun.enabled = false;
                HideRevolver(mouseGun);
            }
        }
    }

    /// <summary>
    /// In the eye round the revolver does not shoot, so its model and its laser sight are hidden.
    /// The revolver is a child of the object that holds the trigger gun.
    /// </summary>
    private static void HideRevolver(FuncionamientoPistola triggerGun)
    {
        var revolver = triggerGun.transform.Find(RevolverName);
        if (revolver == null)
        {
            Debug.LogWarning($"[SceneRigInstaller_Shooter] No child called '{RevolverName}' on the trigger gun, the revolver stays visible.");
            return;
        }

        revolver.gameObject.SetActive(false);
    }
}
