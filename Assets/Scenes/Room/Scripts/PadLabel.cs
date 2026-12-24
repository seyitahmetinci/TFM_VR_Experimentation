using UnityEngine;

/// <summary>
/// The name sign that hovers above a portal pad, so you can tell where each portal leads before you open its menu.
/// While the pad's menu is open the sign hides itself, because the menu covers the same spot.
/// </summary>
public class PadLabel : MonoBehaviour
{
    [Tooltip("The menu of this pad. The sign is hidden while this menu is on screen.")]
    [SerializeField] private GameObject menu;

    [Tooltip("The part that is switched off while the menu is open (the text of the sign).")]
    [SerializeField] private GameObject sign;

    private void Update()
    {
        bool menuIsOpen = menu != null && menu.activeInHierarchy;

        // Only touch the sign when something changed
        if (sign.activeSelf == menuIsOpen)
            sign.SetActive(!menuIsOpen);
    }
}
