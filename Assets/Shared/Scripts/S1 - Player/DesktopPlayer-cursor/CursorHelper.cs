using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Desktop mode: shows the mouse cursor and pauses mouse-look while a menu is open (a portal menu calls this),
// and hides and locks the cursor again afterwards. Does nothing in VR.
public class CursorHelper : MonoBehaviour
{
    private const float PointerStartHeight = 0.1f;   // part of the screen height, from the bottom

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

        bool menuJustOpened = Cursor.lockState == CursorLockMode.Locked;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        lookAction?.Disable();

        if (menuJustOpened)
            StartCoroutine(MovePointerBelowMenu());
    }

    // A freed pointer appears in the middle of the screen, on top of a menu button, which then looks
    // already chosen. So it is moved to the bottom, one frame later, when it is free to move.
    IEnumerator MovePointerBelowMenu()
    {
        yield return null;

        var mouse = Mouse.current;
        if (mouse == null || Cursor.lockState != CursorLockMode.None) yield break;

        var belowMenu = new Vector2(Screen.width / 2f, Screen.height * PointerStartHeight);
        mouse.WarpCursorPosition(belowMenu);
        InputState.Change(mouse.position, belowMenu);   // so the game knows the new place right away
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
