using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

/// <summary>
/// For a pad menu whose versions only differ in VR. The other buttons are hidden in Desktop mode
/// (see PadMenuPlacement), and this one then moves to the middle and changes its text.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class SingleDesktopButton : MonoBehaviour
{
    [SerializeField] private LocalizeStringEvent label;
    [SerializeField] private LocalizedString desktopText;
    [SerializeField] private Vector2 desktopPosition;

    private RectTransform rect;
    private LocalizedString vrText;
    private Vector2 vrPosition;

    private void Awake()
    {
        rect = (RectTransform)transform;
        vrText = label.StringReference;
        vrPosition = rect.anchoredPosition;
    }

    private void OnEnable()
    {
        bool isDesktop = GameSettings.Instance.CurrentMode == GameMode.Desktop;

        rect.anchoredPosition = isDesktop ? desktopPosition : vrPosition;
        label.StringReference = isDesktop ? desktopText : vrText;
    }
}
