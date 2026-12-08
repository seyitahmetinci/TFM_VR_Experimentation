using UnityEngine;

// Keyboard hint on a menu panel. Its text comes from the localization table on the label;
// this script only hides the hint when it does not apply to the current mode.
public class DesktopHint : MonoBehaviour
{
    [Tooltip("On: shown in every mode (the mode is not chosen yet). Off: shown in Desktop mode only.")]
    [SerializeField] private bool showInEveryMode;

    void Start()
    {
        if (!showInEveryMode && !IsDesktopMode())
            gameObject.SetActive(false);
    }

    private static bool IsDesktopMode()
    {
        return GameSettings.Instance != null && GameSettings.Instance.CurrentMode == GameMode.Desktop;
    }
}
