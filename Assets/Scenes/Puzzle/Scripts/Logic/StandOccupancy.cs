namespace TFM.Puzzle
{
    // Who is on a stand. A stand holds one hat: while a hat is within the hold area (releaseDistance around the snap point)
    // no other hat is accepted. A hat that has drifted out of the area no longer counts, and the stand forgets it.
    // How far the hat is from the snap point is measured in the scene; what that means is decided here.
    public static class StandOccupancy
    {
        public static bool IsInsideHoldArea(float distanceToSnapPoint, float releaseDistance)
        {
            return distanceToSnapPoint <= releaseDistance;
        }

        public static bool IsFree(bool hasOccupant, bool occupantIsInsideHoldArea)
        {
            return !hasOccupant || !occupantIsInsideHoldArea;
        }

        // The hat being placed is refused only if a different hat still sits in the hold area
        public static bool IsOccupiedByAnother(bool hasOccupant, bool occupantIsInsideHoldArea, bool occupantIsTheIncomingHat)
        {
            return hasOccupant && occupantIsInsideHoldArea && !occupantIsTheIncomingHat;
        }

        public static bool ShouldForgetOccupant(bool hasOccupant, bool occupantIsInsideHoldArea)
        {
            return hasOccupant && !occupantIsInsideHoldArea;
        }
    }
}
