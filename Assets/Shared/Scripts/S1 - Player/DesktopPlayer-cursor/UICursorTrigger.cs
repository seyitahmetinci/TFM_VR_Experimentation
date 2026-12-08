using UnityEngine;

// Shows the mouse cursor while the player stands in this trigger, so the menus can be clicked.
// CursorHelper itself does nothing outside Desktop mode.
public class UICursorTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        var cursor = other.GetComponentInParent<CursorHelper>();
        if (cursor != null)
            cursor.ShowCursor();
    }

    private void OnTriggerExit(Collider other)
    {
        var cursor = other.GetComponentInParent<CursorHelper>();
        if (cursor != null)
            cursor.HideCursor();
    }
}
