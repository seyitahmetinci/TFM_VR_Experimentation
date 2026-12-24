using System;

namespace TFM.Shooter
{
    /// <summary>
    /// How far the revolver cylinder has turned. Every shot adds one chamber to the angle it must reach,
    /// and the angle moves towards it a little each frame, quickly at first and then slowing down.
    /// Plain C#: no Unity types, so it can be tested without running the game.
    /// </summary>
    public class CylinderTurn
    {
        private const float FullTurnDegrees = 360f;
        private const float SettledWithinDegrees = 0.05f;

        private readonly float degreesPerShot;
        private readonly float settleSpeed;
        private float targetAngle;

        /// <param name="chambers">How many chambers the cylinder has; each shot turns it by one of them.</param>
        /// <param name="settleSpeed">How fast the cylinder catches up with its target. Higher is quicker.</param>
        public CylinderTurn(int chambers, float settleSpeed)
        {
            if (chambers < 1) throw new ArgumentOutOfRangeException(nameof(chambers));
            if (settleSpeed <= 0f) throw new ArgumentOutOfRangeException(nameof(settleSpeed));

            // Negative is clockwise as the shooter sees it from behind the gun
            degreesPerShot = -FullTurnDegrees / chambers;
            this.settleSpeed = settleSpeed;
        }

        /// <summary>The angle to draw the cylinder at, in degrees around the barrel direction.</summary>
        public float Angle { get; private set; }

        public bool IsTurning => Angle != targetAngle;

        public void Shot()
        {
            targetAngle += degreesPerShot;
        }

        public void Advance(float deltaSeconds)
        {
            if (!IsTurning) return;

            float remaining = targetAngle - Angle;

            if (Math.Abs(remaining) < SettledWithinDegrees)
            {
                Angle = targetAngle;
                return;
            }

            // The share of the remaining turn that is done in this frame; it never reaches 1, so it cannot overshoot
            float share = 1f - (float)Math.Exp(-settleSpeed * deltaSeconds);
            Angle += remaining * share;
        }
    }
}
