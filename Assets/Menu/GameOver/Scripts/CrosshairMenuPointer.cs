using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.UI;

// For the Desktop player of the Game Over scene: the menu button under the crosshair (the middle of
// the screen) lights up, and a left click or E presses it. So the player can look around freely.
public class CrosshairMenuPointer : MonoBehaviour
{
    private readonly List<RaycastResult> hits = new List<RaycastResult>();
    private PointerEventData pointer;
    private GameObject aimedAt;

    void Start()
    {
        pointer = new PointerEventData(EventSystem.current);

        // The crosshair does the pointing, so the menu input must not follow the hidden mouse as well
        var menuInput = EventSystem.current.GetComponent<XRUIInputModule>();
        if (menuInput != null) menuInput.enableMouseInput = false;
    }

    void Update()
    {
        AimAt(ButtonUnderCrosshair());

        if (aimedAt != null && PressedThisFrame())
            ExecuteEvents.Execute(aimedAt, pointer, ExecuteEvents.pointerClickHandler);
    }

    private GameObject ButtonUnderCrosshair()
    {
        pointer.position = new Vector2(Screen.width / 2f, Screen.height / 2f);
        hits.Clear();
        EventSystem.current.RaycastAll(pointer, hits);
        if (hits.Count == 0) return null;

        // The first hit is the one in front, usually the label or picture inside a button
        var button = hits[0].gameObject.GetComponentInParent<Button>();
        return button != null && button.IsInteractable() ? button.gameObject : null;
    }

    // Tells the buttons when the crosshair comes and goes, so they light up like under a mouse
    private void AimAt(GameObject button)
    {
        if (button == aimedAt) return;

        if (aimedAt != null) ExecuteEvents.Execute(aimedAt, pointer, ExecuteEvents.pointerExitHandler);
        if (button != null) ExecuteEvents.Execute(button, pointer, ExecuteEvents.pointerEnterHandler);
        aimedAt = button;
    }

    private static bool PressedThisFrame()
    {
        bool clicked = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        bool keyPressed = Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
        return clicked || keyPressed;
    }
}
