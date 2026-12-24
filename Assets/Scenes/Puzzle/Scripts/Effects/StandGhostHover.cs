using UnityEngine;

// Remembers on which stand the ghost of the held hat is showing, so that only one stand shows it at a time.
// Both Desktop grabbers use it: call Update every frame while holding a hat, and Clear when the hat is let go.
public class StandGhostHover
{
    private HatStandTrigger current;

    public void Update(HatStandTrigger aimedStand, GameObject hat)
    {
        if (current != null && current != aimedStand)
            current.HideGhost();

        current = aimedStand;

        if (current != null)
            current.ShowGhost(hat);
    }

    public void Clear()
    {
        Update(null, null);
    }
}
