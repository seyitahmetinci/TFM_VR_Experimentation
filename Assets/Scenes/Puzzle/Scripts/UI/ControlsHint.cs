using System.Collections;
using UnityEngine;
using UnityEngine.Localization.Components;

// The controls text on the plaque under the watch. The controls differ by mode (Desktop or VR) and by distance (short or long),
// so this picks the matching text from the HintPuzzle table once the scene has decided which variant is active.
// It only changes which text is shown; it does not touch the game.
public class ControlsHint : MonoBehaviour
{
    [Tooltip("The text that shows the hint")]
    [SerializeField] private LocalizeStringEvent text;
    [Tooltip("The object that is active only in the long-distance variant (the same one the rig installer uses)")]
    [SerializeField] private GameObject longDistanceObject;
    [SerializeField] private string table = "HintPuzzle";

    public const string DesktopShort = "ControlsDesktopShort";
    public const string DesktopLong = "ControlsDesktopLong";
    public const string VrShort = "ControlsVrShort";
    public const string VrLong = "ControlsVrLong";

    public static string KeyFor(bool isVr, bool isLongDistance)
    {
        if (isVr) return isLongDistance ? VrLong : VrShort;
        return isLongDistance ? DesktopLong : DesktopShort;
    }

    // One frame late: the variant is switched on by another script's Start
    IEnumerator Start()
    {
        yield return null;

        bool isVr = GameSettings.Instance != null && GameSettings.Instance.CurrentMode == GameMode.VR;
        bool isLong = longDistanceObject != null && longDistanceObject.activeInHierarchy;

        if (text != null)
            text.StringReference.SetReference(table, KeyFor(isVr, isLong));
    }
}
