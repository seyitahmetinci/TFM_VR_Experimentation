using System;

namespace TFM.Shooter
{
    /// <summary>
    /// The angle of a part of the gun that moves with every shot, like the hammer or the trigger.
    /// It waits in its rest pose. A shot moves it to the shot pose, it stays there a moment, and it goes back to rest.
    /// Plain C#: no Unity types, so it can be tested without running the game.
    /// </summary>
    public class ShotSwing
    {
        private enum Phase { Rest, ToShot, Holding, Back }

        private readonly float restDegrees;
        private readonly float shotDegrees;
        private readonly float toShotSeconds;
        private readonly float holdSeconds;
        private readonly float backSeconds;

        private Phase phase = Phase.Rest;
        private float secondsInPhase;
        private float angleWhenShotStarted;

        /// <param name="restDegrees">The angle while waiting for a shot.</param>
        /// <param name="shotDegrees">The angle at the moment of the shot.</param>
        public ShotSwing(float restDegrees, float shotDegrees, float toShotSeconds, float holdSeconds, float backSeconds)
        {
            if (toShotSeconds <= 0f) throw new ArgumentOutOfRangeException(nameof(toShotSeconds));
            if (holdSeconds <= 0f) throw new ArgumentOutOfRangeException(nameof(holdSeconds));
            if (backSeconds <= 0f) throw new ArgumentOutOfRangeException(nameof(backSeconds));

            this.restDegrees = restDegrees;
            this.shotDegrees = shotDegrees;
            this.toShotSeconds = toShotSeconds;
            this.holdSeconds = holdSeconds;
            this.backSeconds = backSeconds;
            Angle = restDegrees;
        }

        /// <summary>The angle to draw the part at, in degrees around its hinge.</summary>
        public float Angle { get; private set; }

        public bool IsMoving => phase != Phase.Rest;

        /// <summary>The part goes to the shot pose from wherever it is, also if it was still on its way back.</summary>
        public void Shot()
        {
            angleWhenShotStarted = Angle;
            StartPhase(Phase.ToShot);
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
                case Phase.ToShot: return toShotSeconds;
                case Phase.Holding: return holdSeconds;
                default: return backSeconds;
            }
        }

        private Phase NextPhase()
        {
            switch (phase)
            {
                case Phase.ToShot: return Phase.Holding;
                case Phase.Holding: return Phase.Back;
                default: return Phase.Rest;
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
                case Phase.ToShot:
                    // Slow at the start and quick at the end, like something that falls
                    return angleWhenShotStarted + (shotDegrees - angleWhenShotStarted) * (progress * progress);
                case Phase.Holding:
                    return shotDegrees;
                default:
                    // Quick at the start and slowing down, like a finger or a thumb that lets it go back
                    float slowing = 1f - (1f - progress) * (1f - progress);
                    return shotDegrees + (restDegrees - shotDegrees) * slowing;
            }
        }
    }
}
