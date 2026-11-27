using Unity.Netcode;
using UnityEngine;

public class NetworkRigSpawner : NetworkBehaviour
{
    public static NetworkRigSpawner Instance;

    private void Awake()
    {
        Instance = this;
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void SpawnRigServerRpc(bool isVR, Vector3 pos, Quaternion rot, RpcParams rpcParams = default)
    {
        var installer = FindAnyObjectByType<SceneRigInstaller>();
        GameObject prefab = isVR ? installer.vrRigPrefab : installer.desktopRigPrefab;

        var oldRig = NetworkManager.SpawnManager.GetPlayerNetworkObject(rpcParams.Receive.SenderClientId);
        if (oldRig != null) oldRig.Despawn();

        var rig = Instantiate(prefab, pos, rot);

        var netObj = rig.GetComponent<NetworkObject>();
        if (!NetworkManager.Singleton.IsHost)
        {
            return;
        }
        netObj.SpawnAsPlayerObject(rpcParams.Receive.SenderClientId);
    }
}