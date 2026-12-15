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

        SceneManager.LoadScene(GameScenes.StartMenu);
    }
}
