using System;

namespace TFM.Shooter
{
    /// <summary>
    /// The angle of the revolver hammer. It waits cocked (pulled back). A shot makes it fall forward to the
    /// position of the model, stay there a moment, and be pulled back again for the next shot.
    /// Plain C#: no Unity types, so it can be tested without running the game.
    /// </summary>
    public class HammerSwing
    {
        private enum Phase { Cocked, Falling, Holding, Cocking }

        private readonly float cockedDegrees;
        private readonly float fallSeconds;
        private readonly float holdSeconds;
        private readonly float cockSeconds;

        private Phase phase = Phase.Cocked;
        private float secondsInPhase;
        private float angleWhenFallingStarted;

        /// <param name="cockedDegrees">The angle when the hammer is pulled back. The angle of the model, with the hammer forward, is 0.</param>
        public HammerSwing(float cockedDegrees, float fallSeconds, float holdSeconds, float cockSeconds)
        {
            if (fallSeconds <= 0f) throw new ArgumentOutOfRangeException(nameof(fallSeconds));
            if (holdSeconds <= 0f) throw new ArgumentOutOfRangeException(nameof(holdSeconds));
            if (cockSeconds <= 0f) throw new ArgumentOutOfRangeException(nameof(cockSeconds));

            this.cockedDegrees = cockedDegrees;
            this.fallSeconds = fallSeconds;
            this.holdSeconds = holdSeconds;
            this.cockSeconds = cockSeconds;
            Angle = cockedDegrees;
        }

        /// <summary>The angle to draw the hammer at, in degrees around its hinge.</summary>
        public float Angle { get; private set; }

        public bool IsMoving => phase != Phase.Cocked;

        /// <summary>The hammer falls from wherever it is, also if it was still being pulled back.</summary>
        public void Shot()
        {
            angleWhenFallingStarted = Angle;
            StartPhase(Phase.Falling);
        }

        public void Advance(float deltaSeconds)
        {
            float secondsLeft = deltaSeconds;

            while (secondsLeft > 0f && IsMoving)
            {
                float duration = DurationOf(phase);
                float used = Math.Min(secondsLeft, duration - secondsInPhase);
                secondsInPhase += used;
                secondsLeft -= used;

                Angle = AngleAt(secondsInPhase / duration);

                if (secondsInPhase >= duration) StartPhase(NextPhase());
            }
        }

        private float DurationOf(Phase current)
        {
            switch (current)
            {
                case Phase.Falling: return fallSeconds;
                case Phase.Holding: return holdSeconds;
                default: return cockSeconds;
            }
        }

        private Phase NextPhase()
        {
            switch (phase)
            {
                case Phase.Falling: return Phase.Holding;
                case Phase.Holding: return Phase.Cocking;
                default: return Phase.Cocked;
            }
        }

        private void StartPhase(Phase next)
        {
            phase = next;
            secondsInPhase = 0f;
        }

        // How far along the current phase it is, from 0 to 1, gives the angle
        private float AngleAt(float progress)
        {
            switch (phase)
            {
                case Phase.Falling:
                    // Slow at the start and quick at the end, like something that falls
                    return angleWhenFallingStarted * (1f - progress * progress);
                case Phase.Holding:
                    return 0f;
                default:
                    // Quick at the start and slowing down, like a thumb that pulls it back
                    float slowing = 1f - (1f - progress) * (1f - progress);
                    return cockedDegrees * slowing;
            }
        }
    }
}
