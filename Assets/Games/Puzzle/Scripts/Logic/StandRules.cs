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

        public bool Remove(string hatName)
        {
            bool remove = hatName == correctHatName && hatAlreadyPlaced;
            if (remove) hatAlreadyPlaced = false;
            return remove;
        }
    }

    public enum PlacementResult
    {
        Correct, Wrong, Ignored
    }
}
