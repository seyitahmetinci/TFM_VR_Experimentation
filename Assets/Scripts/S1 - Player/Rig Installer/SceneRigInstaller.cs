using Unity.Netcode;
using UnityEngine;
public class SceneRigInstaller : NetworkBehaviour
{
    public GameObject desktopRigPrefab; // your Desktop Rig prefab
    public GameObject vrRigPrefab;      // your XR Origin (Action-based) prefab
    public Transform spawnPoint;

    void Start()
    {
        // Only auto-install if the player already has a saved mode
        if (GameSettings.Instance.HasSavedMode())
        {
            Install();
        }
        // else: wait. ModeSelectionUI will call ForceInstallNow() after the user chooses.
    }

    public void ForceInstallNow() => Install();

    void Install()
    {
        if (!NetworkManager.Singleton.IsHost)
            return;

        var mode = GameSettings.Instance.CurrentMode;
        XRBootstrapper.Instance.ApplyMode(mode);

        var prefab = mode == GameMode.VR ? vrRigPrefab : desktopRigPrefab;
        if (prefab == null)
        {
            Debug.LogError("Assign rig prefabs on SceneRigInstaller.");
            return;
        }

        var pos = spawnPoint ? spawnPoint.position : Vector3.zero;
        var rot = spawnPoint ? spawnPoint.rotation : Quaternion.identity;
        NetworkRigSpawner.Instance.SpawnRigServerRpc(mode == GameMode.VR, pos, rot);
    }
}
