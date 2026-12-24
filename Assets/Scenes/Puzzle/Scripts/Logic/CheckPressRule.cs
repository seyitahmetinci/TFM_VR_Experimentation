namespace TFM.Puzzle
{
    // Decides whether a press of the check button counts, and whether a thing that touched the button may press it.
    // The cooldown clock starts at 0 (the start of the scene), as it always did.
    public class CheckPressRule
    {
        private float lastPressTime;

        // Call on every press. Returns true if the press counts (and starts the cooldown); a refused press changes nothing.
        // isBusy is true while the wrong hats are on their way back.
        public bool TryPress(float now, float cooldownSeconds, bool isBusy)
        {
            if (isBusy) return false;
            if (now - lastPressTime < cooldownSeconds) return false;

            lastPressTime = now;
            return true;
        }

        // In VR the button is pressed by touch: the player's body or one of the hands/controllers may do it, nothing else
        public static bool IsPresser(bool hasPlayerTag, string name)
        {
            return hasPlayerTag || name.Contains("Hand") || name.Contains("Controller");
        }
    }
}
