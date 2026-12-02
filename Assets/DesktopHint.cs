using TMPro;
using UnityEngine;
using UnityEngine.Localization.Components;

public class DesktopHint : MonoBehaviour
{
    [Header("Text")]
    [SerializeField] private TMP_Text label;
    [SerializeField, TextArea] private string desktopMessage = "• Switch buttons: Tab\n• Confirm: Space";

    [Tooltip("On: shown in every mode (the mode is not chosen yet). Off: shown in Desktop mode only.")]
    [SerializeField] private bool showInEveryMode;

    void Start()
    {
        if (!showInEveryMode && !IsDesktopMode())
        {
            gameObject.SetActive(false);
            return;
        }

        SetupLabel();
    }

    private static bool IsDesktopMode()
    {
        return GameSettings.Instance != null && GameSettings.Instance.CurrentMode == GameMode.Desktop;
    }

    void SetupLabel()
    {
        if (label == null) label = GetComponentInChildren<TMP_Text>(true);
        if (label == null) return;

        // Don't overwrite the text when a localization component drives this label
        bool localized = label.GetComponent<LocalizeStringEvent>() != null
                         || label.GetComponentInParent<LocalizeStringEvent>() != null;
        if (!localized)
            label.text = desktopMessage;
    }
}
