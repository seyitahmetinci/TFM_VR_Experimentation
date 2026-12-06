using UnityEngine;

// Hides and shows the hat in the hand, and remembers which it is, so the renderers are only touched when it changes.
public class HatVisibility
{
    private bool hidden;

    public void Set(GameObject hat, bool visible)
    {
        if (hidden == !visible) return;

        foreach (var hatRenderer in hat.GetComponentsInChildren<Renderer>())
            hatRenderer.enabled = visible;

        hidden = !visible;
    }
}