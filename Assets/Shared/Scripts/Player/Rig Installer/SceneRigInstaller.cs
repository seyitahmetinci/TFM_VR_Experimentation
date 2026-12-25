using Unity.Netcode;
using UnityEngine;
public class SceneRigInstaller : NetworkBehaviour
{
    public GameObject desktopRigPrefab; // your Desktop Rig prefab
    public GameObject vrRigPrefab;      // your XR Origin (Action-based) prefab
    [SerializeField] private Transform spawnPoint;

    // ModeSelectionUI calls this after the participant has chosen the mode
    public void ForceInstallNow() => Install();

    void Install()
    {
        if (!NetworkManager.Singleton.IsHost)
        {
            Debug.LogError("No player rig was created because the network host is not running.");
            return;
        }

        var mode = GameSettings.Instance.CurrentMode;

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
