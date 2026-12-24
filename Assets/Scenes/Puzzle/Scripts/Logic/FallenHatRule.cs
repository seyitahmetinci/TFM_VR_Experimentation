namespace TFM.Puzzle
{
    // Decides when a hat that nobody is holding and that is not on a stand has lain on the floor long enough
    // to be taken back to where it started, so a fallen hat is never lost.
    public class FallenHatRule
    {
        private readonly float lowestOkHeight;
        private readonly float secondsBeforeReturn;
        private float secondsOnTheFloor;

        public FallenHatRule(float lowestOkHeight, float secondsBeforeReturn)
        {
            this.lowestOkHeight = lowestOkHeight;
            this.secondsBeforeReturn = secondsBeforeReturn;
        }

        // Call every frame. Returns true on the frame the hat has to go back; the counting then starts again.
        public bool ShouldReturn(float hatHeight, bool isHeld, bool isOnStand, float deltaSeconds)
        {
            bool isLost = hatHeight < lowestOkHeight && !isHeld && !isOnStand;
            if (!isLost)
            {
                secondsOnTheFloor = 0f;
                return false;
            }

            secondsOnTheFloor += deltaSeconds;
            if (secondsOnTheFloor < secondsBeforeReturn) return false;

            secondsOnTheFloor = 0f;
            return true;
        }
    }
}
