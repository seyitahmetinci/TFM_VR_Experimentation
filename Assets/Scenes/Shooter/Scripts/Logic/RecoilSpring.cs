using System;

namespace TFM.Shooter
{
    /// <summary>
    /// The movement that follows a shot: it is pushed back at once and returns to where it started.
    /// Like a weight on a spring that is hit. With full damping (1) it goes back and returns without ever passing
    /// where it started; with less damping it also springs forward past it and wobbles with smaller and smaller swings.
    /// Plain C#: no Unity types, so it can be tested without running the game.
    /// </summary>
    public class RecoilSpring
    {
        private const float StillOffset = 0.0002f;
        private const float StillSpeed = 0.01f;
        private const float FullDamping = 1f;

        private readonly float omega;       // how fast it would swing without damping, in radians per second
        private readonly float damping;     // 1 does not swing at all, lower swings more
        private readonly float swingOmega;  // how fast it really swings (0 with full damping)
        private readonly float kickSpeed;

        private float offset;
        private float speed;

        /// <param name="frequencyHz">How quick it is. The push reaches its top after about 1 / (2 * pi * frequency) seconds with full damping.</param>
        /// <param name="dampingRatio">1 returns without swinging forward; just above 0 wobbles for a long time.</param>
        /// <param name="peakOffset">How far back the push goes, in the unit the caller uses (metres, for example).</param>
        public RecoilSpring(float frequencyHz, float dampingRatio, float peakOffset)
        {
            if (frequencyHz <= 0f) throw new ArgumentOutOfRangeException(nameof(frequencyHz));
            if (dampingRatio <= 0f || dampingRatio > FullDamping) throw new ArgumentOutOfRangeException(nameof(dampingRatio));

            omega = 2f * (float)Math.PI * frequencyHz;
            damping = dampingRatio;

            float peakPerSpeed;
            if (IsFullyDamped)
            {
                // The push is v * t * e^(-omega * t): its top is at t = 1 / omega and is v / (omega * e)
                peakPerSpeed = 1f / (omega * (float)Math.E);
            }
            else
            {
                swingOmega = omega * (float)Math.Sqrt(1f - dampingRatio * dampingRatio);

                // The first push reaches its top when the swing is at tan = swingOmega / (damping * omega).
                // A kick of speed v gives a top of v * (that factor); so the speed that gives the wanted top is peak / factor
                float timeOfPeak = (float)Math.Atan2(swingOmega, damping * omega) / swingOmega;
                peakPerSpeed = (float)Math.Exp(-damping * omega * timeOfPeak) * (float)Math.Sqrt(1f - dampingRatio * dampingRatio) / swingOmega;
            }

            kickSpeed = peakOffset / peakPerSpeed;
        }

        private bool IsFullyDamped => damping >= FullDamping;

        /// <summary>How far it is from rest. Positive is pushed back, negative is sprung forward.</summary>
        public float Offset => offset;

        public bool IsMoving => offset != 0f || speed != 0f;

        /// <summary>The push back. A shot while it is still moving restarts the push from where it is, so shots do not pile up.</summary>
        public void Shot()
        {
            speed = kickSpeed;
        }

        public void Advance(float deltaSeconds)
        {
            if (!IsMoving || deltaSeconds <= 0f) return;

            // The exact solution of the spring for this step, so a long step gives the same result as many short ones
            float newOffset, newSpeed;
            if (IsFullyDamped) StepFullyDamped(deltaSeconds, out newOffset, out newSpeed);
            else StepSwinging(deltaSeconds, out newOffset, out newSpeed);

            if (Math.Abs(newOffset) < StillOffset && Math.Abs(newSpeed) < StillSpeed)
            {
                offset = 0f;
                speed = 0f;
                return;
            }

            offset = newOffset;
            speed = newSpeed;
        }

        private void StepFullyDamped(float deltaSeconds, out float newOffset, out float newSpeed)
        {
            float fade = (float)Math.Exp(-omega * deltaSeconds);
            float pull = speed + omega * offset;

            newOffset = fade * (offset + pull * deltaSeconds);
            newSpeed = fade * (speed - omega * pull * deltaSeconds);
        }

        private void StepSwinging(float deltaSeconds, out float newOffset, out float newSpeed)
        {
            float fade = (float)Math.Exp(-damping * omega * deltaSeconds);
            float cos = (float)Math.Cos(swingOmega * deltaSeconds);
            float sin = (float)Math.Sin(swingOmega * deltaSeconds);

            newOffset = fade * (offset * cos + (speed + damping * omega * offset) / swingOmega * sin);
            newSpeed = fade * (speed * cos - (omega * omega * offset + damping * omega * speed) / swingOmega * sin);
        }
    }
}
