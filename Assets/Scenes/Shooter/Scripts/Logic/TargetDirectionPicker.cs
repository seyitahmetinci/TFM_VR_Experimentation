using System;

namespace TFM.Shooter
{
    /// <summary>
    /// Picks the direction of the next target on a circle around the player. Plain C#: no Unity
    /// types, so it can be tested without running the game.
    /// A direction is an angle in degrees: 0 is straight ahead at the start, positive is to the
    /// right, and the range is from -180 (excluded) to 180.
    /// </summary>
    public class TargetDirectionPicker
    {
        private readonly float minimumSeparationDegrees;
        private readonly Func<float> random01;

        private bool hasPrevious;
        private float previousDegrees;

        /// <param name="minimumSeparationDegrees">How far (at least) each target must be from the previous one.</param>
        /// <param name="random01">Gives a number from 0 (included) to 1 (excluded).</param>
        public TargetDirectionPicker(float minimumSeparationDegrees, Func<float> random01)
        {
            if (minimumSeparationDegrees < 0f || minimumSeparationDegrees >= 180f)
                throw new ArgumentOutOfRangeException(nameof(minimumSeparationDegrees), "Must be from 0 to less than 180.");

            this.minimumSeparationDegrees = minimumSeparationDegrees;
            this.random01 = random01;
        }

        public float Next()
        {
            float degrees = hasPrevious ? PickAwayFromPrevious() : PickAnywhere();

            previousDegrees = degrees;
            hasPrevious = true;
            return degrees;
        }

        private float PickAnywhere()
        {
            return Normalise(-180f + random01() * 360f);
        }

        // The allowed part of the circle starts just after the forbidden part on one side of the
        // previous target and ends just before the forbidden part on the other side
        private float PickAwayFromPrevious()
        {
            float allowedDegrees = 360f - 2f * minimumSeparationDegrees;
            return Normalise(previousDegrees + minimumSeparationDegrees + random01() * allowedDegrees);
        }

        private static float Normalise(float degrees)
        {
            while (degrees > 180f) degrees -= 360f;
            while (degrees <= -180f) degrees += 360f;
            return degrees;
        }
    }
}
