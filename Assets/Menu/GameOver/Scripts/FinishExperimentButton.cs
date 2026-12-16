using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

// The Exit buttons of the GameOver scene. The participant is finishing the experiment, so this does not close
// the program: it clears this participant and goes back to the start menu, ready for the next login.
// Closing the program is the Quit button of the start menu.
public class FinishExperimentButton : MonoBehaviour
{
    // Called from the OnClick event of the Exit buttons in GameOverScene.
    public void FinishExperiment()
    {
        // Clears every saved setting (game mode, Navigation lobby choices, shooter version),
        // so the next participant starts without a stored mode. Whether this is wanted is to be confirmed.
        PlayerPrefs.DeleteAll();

        ParticipantSession.Instance.EndParticipant();

        StopNetwork();
        StopVR();

        SceneManager.LoadScene(GameScenes.StartMenu);
    }

    // VR keeps running between scenes. The start menu is a monitor screen: with VR still running it would be
    // drawn for the headset, and the monitor would show it too big, with its edges cut off.
    // VR has to be shut down completely, not only paused: after a pause OpenXR did not start the headset
    // again when the next participant chose VR.
    private void StopVR()
    {
        if (XRBootstrapper.Instance != null)
            XRBootstrapper.Instance.ShutDownXR();
    }

    // The Room starts the network host when it loads, and the host and its manager stay alive when the Room is left.
    // The Room of the next participant would then find a running host that does not know its objects,
    // and the player could not be placed after choosing the mode. Without them, the next Room starts a fresh host.
    private void StopNetwork()
    {
        NetworkManager network = NetworkManager.Singleton;
        if (network == null) return;

        network.Shutdown();
        Destroy(network.gameObject);
    }
}
