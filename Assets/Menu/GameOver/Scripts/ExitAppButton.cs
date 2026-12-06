using UnityEngine;

public class ExitAppButton : MonoBehaviour
{
    // Called from the OnClick event of the Exit buttons in GameOverScene.
    public void ExitApplication()
    {
        Application.Quit();

        // Clears every saved setting (game mode, Navigation lobby choices, shooter version),
        // so the next participant starts without a stored mode. Whether this is wanted is to be confirmed.
        PlayerPrefs.DeleteAll();

#if UNITY_EDITOR
        // Application.Quit does nothing in the editor, so stop Play mode instead.
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
