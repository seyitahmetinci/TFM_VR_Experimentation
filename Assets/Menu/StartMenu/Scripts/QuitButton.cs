using UnityEngine;

// The Quit button of the start menu, for the person running the experiment. It closes the program;
// the participants' Exit buttons go back to this menu instead.
public class QuitButton : MonoBehaviour
{
    // Called from the OnClick event of the Quit button.
    public void Quit()
    {
        Application.Quit();

#if UNITY_EDITOR
        // Application.Quit does nothing in the editor, so stop Play mode instead.
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
