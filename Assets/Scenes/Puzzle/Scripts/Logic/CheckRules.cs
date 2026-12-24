using System.Collections.Generic;

namespace TFM.Puzzle
{
    // The decisions of the check button that only need names and numbers.
    // Where the hats are (the physics) is asked in the scene; what that means is decided here.
    public static class CheckRules
    {
        // A thing found in a stand's zone counts for that stand if it is a hat (has the Hat tag) and is the stand's own hat.
        // The name is compared as it is in the scene, without removing "(Clone)".
        public static bool IsCorrectHat(bool hasHatTag, string colliderName, string correctHatName)
        {
            return hasHatTag && colliderName == correctHatName;
        }

        // The stand a hat belongs to: the first one that wants a hat with this name. -1 if no stand does (the Sombrero).
        public static int OwnStandIndex(string hatName, IReadOnlyList<string> correctHatNamesOfTheStands)
        {
            for (int i = 0; i < correctHatNamesOfTheStands.Count; i++)
            {
                if (hatName == correctHatNamesOfTheStands[i]) return i;
            }

            return -1;
        }

        public static bool AllHatsCorrect(int correctHats, int totalHats)
        {
            return correctHats >= totalHats;
        }

        // The accuracy the Game Over screen shows: the share of placements that were right. 0 if nothing was placed.
        public static float AccuracyPercent(int attempts, int correctPlacements)
        {
            return attempts > 0 ? (float)correctPlacements / attempts * 100 : 0;
        }
    }
}
