using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

public class AutoHostStarter : MonoBehaviour
{
    void Start()
    {
        if (!NetworkManager.Singleton.IsServer && !NetworkManager.Singleton.IsClient)
        {
            var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();

            transport.ConnectionData.Address = "0.0.0.0";
            transport.ConnectionData.Port = 7777;

            bool started = NetworkManager.Singleton.StartHost();

            if (started)
                Debug.Log("LAN Host started automatically.");
            else
                Debug.LogError("LAN Host could not start (is port 7777 used by another program?). No player will be created.");
        }
    }
}