namespace TFM.Puzzle
{
    public class StandRules
    {
        private readonly string correctHatName;

        public StandRules(string correctHatName)
        {
            this.correctHatName = correctHatName;
        }

        public PlacementResult Place(string incomingHatName)
        {
            return incomingHatName == correctHatName ? PlacementResult.Correct : PlacementResult.Wrong;
        }
    }

    public enum PlacementResult
    {
        Correct, Wrong, Ignored
    }
}
