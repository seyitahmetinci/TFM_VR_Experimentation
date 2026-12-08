using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// Desktop mode: shows the mouse cursor and pauses mouse-look while a menu is open,
// and hides and locks the cursor again afterwards. Does nothing in VR.
public class CursorHelper : MonoBehaviour
{
    private InputAction lookAction;

    void Awake()
    {
        // The rig's PlayerInput owns the "Look" action that turns the camera
        var playerInput = GetComponentInParent<PlayerInput>();
        if (playerInput != null)
            lookAction = playerInput.actions?["Look"];
    }

    void Start()
    {
        if (!IsDesktop()) return;

        HideCursor();
        StartCoroutine(HideCursorAfterOtherScripts());
    }

    // Other scripts may change the cursor during the first frame, so it is hidden once more a frame later
    IEnumerator HideCursorAfterOtherScripts()
    {
        yield return null;
        HideCursor();
    }

    public void ShowCursor()
    {
        if (!IsDesktop()) return;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        lookAction?.Disable();
    }

    public void HideCursor()
    {
        if (!IsDesktop()) return;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        lookAction?.Enable();
    }

    private static bool IsDesktop()
    {
        return GameSettings.Instance != null && GameSettings.Instance.CurrentMode == GameMode.Desktop;
    }
}
