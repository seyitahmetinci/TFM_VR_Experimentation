using System;

namespace TFM.Shooter
{
    /// <summary>
    /// Counts a round down. Plain C#: the caller passes in the time that went by.
    /// </summary>
    public class RoundTimer
    {
        private const int NotAnnounced = -1;
        private float remaining;
        private int lastAnnounced = NotAnnounced;
        private bool isFinished;

        /// <summary>Raised when the whole number of seconds left changes.</summary>
        public event Action<int> SecondChanged;

        /// <summary>Raised once, when the time runs out.</summary>
        public event Action Finished;

        public RoundTimer(float durationSeconds)
        {
            remaining = durationSeconds;
        }

        public void Tick(float deltaSeconds)
        {
            if (isFinished) return;

            remaining = Math.Max(0f, remaining - deltaSeconds);

            int wholeSeconds = (int)Math.Floor(remaining);
            if (wholeSeconds != lastAnnounced)
            {
                lastAnnounced = wholeSeconds;
                SecondChanged?.Invoke(wholeSeconds);
            }

            if (remaining <= 0f)
            {
                isFinished = true;
                Finished?.Invoke();
            }
        }
    }
}
