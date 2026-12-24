using System.Collections;
using UnityEngine;
using UnityEngine.XR.Management;

// Starts XR when the player chooses VR and stops it for Desktop; shuts XR down when the game ends.
// XR is NOT shut down when a scene unloads: the next scene finds the loader running and only starts
// the subsystems. Shutting it down and starting it again within a second made OpenXR fail
// (xrCreateReferenceSpace) and crashed the editor when Play mode stopped.
// It IS shut down completely when a participant finishes (the Exit button of the GameOver scene).
public class XRBootstrapper : MonoBehaviour
{
    public static XRBootstrapper Instance { get; private set; }

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    // Called by the mode screen and by each game's rig installer once the mode is known
    public void ApplyMode(GameMode mode)
    {
        if (mode == GameMode.VR)
            StartCoroutine(StartXR());
        else
            StopXR();
    }

    IEnumerator StartXR()
    {
        var manager = XRGeneralSettings.Instance?.Manager;
        if (manager == null)
            yield break;

        // The loader is only created the first time VR is chosen
        if (manager.activeLoader == null)
        {
            yield return manager.InitializeLoader();

            if (manager.activeLoader == null)
            {
                Debug.LogError("[XRBootstrapper] Failed to initialize XR Loader.");
                yield break;
            }
        }

        manager.StartSubsystems();
    }

    // Desktop: stop the XR subsystems but keep the loader, so VR can start again quickly
    void StopXR()
    {
        RunningManager()?.StopSubsystems();
    }

    // Also runs when the editor leaves Play mode
    void OnApplicationQuit()
    {
        ShutDownXR();
    }

    // Full stop, so SteamVR knows the app is gone. Also used when a participant finishes,
    // so that VR starts afresh for the next one.
    public void ShutDownXR()
    {
        var manager = RunningManager();
        if (manager == null)
            return;

        try
        {
            manager.StopSubsystems();
            manager.DeinitializeLoader();
            Debug.Log("[XRBootstrapper] XR subsystems and loader fully deinitialized.");
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"[XRBootstrapper] Error while deinitializing XR: {e}");
        }
    }

    // The XR manager, or null when no loader is running
    private static XRManagerSettings RunningManager()
    {
        var manager = XRGeneralSettings.Instance?.Manager;
        return manager != null && manager.activeLoader != null ? manager : null;
    }
}
