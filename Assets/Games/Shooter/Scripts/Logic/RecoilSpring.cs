using System;

namespace TFM.Shooter
{
    /// <summary>
    /// A shake that follows a shot: it is pushed back at once, springs forward past where it started, and wobbles a few
    /// times with smaller and smaller swings until it is still. Like a weight on a spring that is hit.
    /// Plain C#: no Unity types, so it can be tested without running the game.
    /// </summary>
    public class RecoilSpring
    {
        private const float StillOffset = 0.0002f;
        private const float StillSpeed = 0.01f;

        private readonly float omega;       // how fast it would swing without damping, in radians per second
        private readonly float damping;     // 0 swings for ever, 1 does not swing at all
        private readonly float swingOmega;  // how fast it really swings
        private readonly float kickSpeed;

        private float offset;
        private float speed;

        /// <param name="frequencyHz">How many wobbles per second.</param>
        /// <param name="dampingRatio">How quickly the wobbles die out, from just above 0 (many wobbles) to just under 1 (hardly any).</param>
        /// <param name="peakOffset">How far back the first push goes, in the unit the caller uses (metres, for example).</param>
        public RecoilSpring(float frequencyHz, float dampingRatio, float peakOffset)
        {
            if (frequencyHz <= 0f) throw new ArgumentOutOfRangeException(nameof(frequencyHz));
            if (dampingRatio <= 0f || dampingRatio >= 1f) throw new ArgumentOutOfRangeException(nameof(dampingRatio));

            omega = 2f * (float)Math.PI * frequencyHz;
            damping = dampingRatio;
            swingOmega = omega * (float)Math.Sqrt(1f - dampingRatio * dampingRatio);

            // The first push reaches its top when the swing is at tan = swingOmega / (damping * omega).
            // A kick of speed v gives a top of v * (that factor); so the speed that gives the wanted top is peak / factor
            float timeOfPeak = (float)Math.Atan2(swingOmega, damping * omega) / swingOmega;
            float peakPerSpeed = (float)Math.Exp(-damping * omega * timeOfPeak) * (float)Math.Sqrt(1f - dampingRatio * dampingRatio) / swingOmega;
            kickSpeed = peakOffset / peakPerSpeed;
        }

        /// <summary>How far it is from rest. Positive is pushed back, negative is sprung forward.</summary>
        public float Offset => offset;

        public bool IsMoving => offset != 0f || speed != 0f;

        /// <summary>The push back. A shot while it is still shaking restarts the push from where it is, so shots do not pile up.</summary>
        public void Shot()
        {
            speed = kickSpeed;
        }

        public void Advance(float deltaSeconds)
        {
            if (!IsMoving || deltaSeconds <= 0f) return;

            // The exact solution of the spring for this step, so a long step gives the same result as many short ones
            float fade = (float)Math.Exp(-damping * omega * deltaSeconds);
            float cos = (float)Math.Cos(swingOmega * deltaSeconds);
            float sin = (float)Math.Sin(swingOmega * deltaSeconds);

            float newOffset = fade * (offset * cos + (speed + damping * omega * offset) / swingOmega * sin);
            float newSpeed = fade * (speed * cos - (omega * omega * offset + damping * omega * speed) / swingOmega * sin);

            if (Math.Abs(newOffset) < StillOffset && Math.Abs(newSpeed) < StillSpeed)
            {
                offset = 0f;
                speed = 0f;
                return;
            }

            offset = newOffset;
            speed = newSpeed;
        }
    }
}
