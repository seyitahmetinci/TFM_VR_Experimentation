using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MenuKeyboardNavigation : MonoBehaviour
{
    void Update()
    {
        var keyboard = Keyboard.current;
        var eventSystem = EventSystem.current;
        if ( keyboard == null || eventSystem == null) return;

        if (keyboard.tabKey.wasPressedThisFrame)
            SelectNext(eventSystem, keyboard.shiftKey.isPressed ? -1 : 1);

        if (keyboard.spaceKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
            PressSelected(eventSystem);
    }

    void SelectNext(EventSystem eventSystem, int step)
    {
        // A menu that sets its own links (like the Navigation menu) decides its own order
        Selectable linked = FindLinkedSelectable(eventSystem.currentSelectedGameObject, step);
        if (linked != null)
        {
            eventSystem.SetSelectedGameObject(linked.gameObject);
            return;
        }

        var selectables = new List<Selectable>();
        foreach (var selectable in Selectable.allSelectablesArray)
            if (selectable.IsInteractable()) selectables.Add(selectable);

        if (selectables.Count == 0) return;

        // Top to bottom, as the old navigator did
        selectables.Sort((a, b) => b.transform.position.y.CompareTo(a.transform.position.y));

        int current = selectables.FindIndex(s => s.gameObject == eventSystem.currentSelectedGameObject);
        int next = current < 0
            ? (step > 0 ? 0 : selectables.Count - 1)
            : (current + step + selectables.Count) % selectables.Count;

        eventSystem.SetSelectedGameObject(selectables[next].gameObject);
        (selectables[next] as TMP_InputField)?.ActivateInputField();
    }

    static Selectable FindLinkedSelectable(GameObject current, int step)
    {
        var selectable = current != null ? current.GetComponent<Selectable>() : null;
        if (selectable == null || selectable.navigation.mode != Navigation.Mode.Explicit)
            return null;

        var target = step > 0 ? selectable.navigation.selectOnDown : selectable.navigation.selectOnUp;
        return target != null && target.IsInteractable() ? target : null;
    }

    void PressSelected(EventSystem eventSystem)
    {
        var selected = eventSystem.currentSelectedGameObject;
        if (selected == null || selected.GetComponent<TMP_InputField>() != null)
            return;
        ExecuteEvents.Execute(selected, new BaseEventData(eventSystem), ExecuteEvents.submitHandler);
    }
}
