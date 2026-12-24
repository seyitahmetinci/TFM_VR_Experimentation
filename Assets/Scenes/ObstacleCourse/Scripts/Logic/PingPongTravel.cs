using System;

namespace TFM.ObstacleCourse
{
    /// <summary>
    /// The timing of something that slides to and fro between two places: it waits at the first place,
    /// slides to the second (slowly at the start and the end, so it does not jerk), waits there, and slides back.
    /// </summary>
    public class PingPongTravel
    {
        private const float Shortest = 0.01f;

        private readonly float travelSeconds;
        private readonly float pauseSeconds;

        /// <param name="travelSeconds">How long one slide takes.</param>
        /// <param name="pauseSeconds">How long it waits at each end.</param>
        public PingPongTravel(float travelSeconds, float pauseSeconds)
        {
            this.travelSeconds = Math.Max(travelSeconds, Shortest);
            this.pauseSeconds = Math.Max(pauseSeconds, 0f);
        }

        /// <summary>The time for one go and one return, in seconds.</summary>
        public float CycleSeconds => 2f * (travelSeconds + pauseSeconds);

        /// <summary>Where it is at this time: 0 at the first place, 1 at the second, smoothly in between.</summary>
        public float Fraction(float time)
        {
            float t = time % CycleSeconds;
            if (t < 0f) t += CycleSeconds;

            if (t < pauseSeconds) return 0f;
            t -= pauseSeconds;

            if (t < travelSeconds) return Smooth(t / travelSeconds);
            t -= travelSeconds;

            if (t < pauseSeconds) return 1f;
            t -= pauseSeconds;

            return 1f - Smooth(t / travelSeconds);
        }

        private static float Smooth(float x) => x * x * (3f - 2f * x);
    }
}
