using UnityEngine;

// What the Desktop player sees while aiming, in one place. With empty hands, the hat that can be picked up lights up.
// With a hat in the hand, the stand being aimed at shows a see-through copy of it (the ghost), and the hat in the hand
// is hidden while the ghost shows, so the two are never on screen together.
// The two Desktop grabbers use it; it only changes how things look and decides nothing.
public class HatAimFeedback
{
    private readonly HatAimHighlight highlight = new HatAimHighlight();
    private readonly StandGhostHover ghostHover = new StandGhostHover();
    private readonly HatVisibility visibility = new HatVisibility();

    // Hands empty: the hat in front (or null) lights up
    public void HatToPickUp(GameObject hatInFront)
    {
        highlight.Update(hatInFront, Time.time, Time.deltaTime);
    }

    // Hat in the hand: the aimed stand (or null) shows the ghost, and the hat hides while the ghost shows
    public void HeldHatAimedAt(GameObject heldHat, HatStandTrigger aimedStand)
    {
        ghostHover.Update(aimedStand, heldHat);
        visibility.Set(heldHat, aimedStand == null || !aimedStand.IsGhostShowing);
    }

    // The hat is placed or let go: no ghost, and the hat is visible again
    public void HeldHatLetGo(GameObject heldHat)
    {
        ghostHover.Clear();
        visibility.Set(heldHat, true);
    }

    // Only the ghost goes (a stand took the hat, and the hat is shown again by HeldHatLetGo right after)
    public void HideGhost()
    {
        ghostHover.Clear();
    }

    // The grabber is switched off: nothing stays lit or shown, and a hat in the hand (or null) is visible
    public void SwitchOff(GameObject heldHat)
    {
        highlight.Clear();
        ghostHover.Clear();
        if (heldHat != null) visibility.Set(heldHat, true);
    }
}
