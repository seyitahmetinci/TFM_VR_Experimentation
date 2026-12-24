namespace TFM.Puzzle
{
    public class StandRules
    {
        private readonly string correctHatName;
        private bool hatAlreadyPlaced;

        public StandRules(string correctHatName)
        {
            this.correctHatName = correctHatName;
        }

        public PlacementResult Place(string incomingHatName)
        {
            bool isRightHat = incomingHatName == correctHatName;

            if (!isRightHat) return PlacementResult.Wrong;
            if (hatAlreadyPlaced) return PlacementResult.Ignored;

            hatAlreadyPlaced = true;
            return PlacementResult.Correct;
        }

        // A hat is identified by its name, because the names of the hats in the scene are unique.
        // Returns true if the hat that was counted on this stand is the one taken off, and frees the stand.
        public bool Remove(string hatName)
        {
            bool wasCounted = hatName == correctHatName && hatAlreadyPlaced;
            if (wasCounted) hatAlreadyPlaced = false;
            return wasCounted;
        }
    }

    public enum PlacementResult
    {
        Correct, Wrong, Ignored
    }
}
