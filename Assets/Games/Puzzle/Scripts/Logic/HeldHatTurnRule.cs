using System;

namespace TFM.Puzzle
{
    // With the long ray, the thumbstick up and down brings the held hat nearer or further, and the same thumbstick turns the player.
    // So that moving the hat never turns the player by mistake, while a hat is held the player only turns on a firm push
    // that is almost exactly sideways, and never turns around (which is what pulling the stick down would do).
    public static class HeldHatTurnRule
    {
        private const float MinimumPush = 0.7f;
        private const float MaximumDegreesFromSideways = 25f;

        // -1 = turn left, 0 = do not turn, 1 = turn right
        public static int TurnDirection(float stickX, float stickY)
        {
            float push = (float)Math.Sqrt(stickX * stickX + stickY * stickY);
            if (push < MinimumPush) return 0;

            float degreesFromSideways = (float)(Math.Atan2(Math.Abs(stickY), Math.Abs(stickX)) * 180.0 / Math.PI);
            if (degreesFromSideways > MaximumDegreesFromSideways) return 0;

            return stickX > 0f ? 1 : -1;
        }
    }
}
