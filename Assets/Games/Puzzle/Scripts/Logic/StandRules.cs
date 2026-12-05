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
            bool result = incomingHatName == correctHatName;

            if (!result) return PlacementResult.Wrong;
            if (hatAlreadyPlaced) return PlacementResult.Ignored;

            hatAlreadyPlaced = true;
            return PlacementResult.Correct;
        }
    }

    public enum PlacementResult
    {
        Correct, Wrong, Ignored
    }
}
