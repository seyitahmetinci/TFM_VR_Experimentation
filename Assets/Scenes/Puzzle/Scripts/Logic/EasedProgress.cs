using System;

namespace TFM.Puzzle
{
    // How far along a short movement is, from 0 to 1, with a smooth start and end (the hat flying to the hand,
    // the hat gliding onto a stand). A duration of 0 (or less) means "at once". A new one is done, so nothing moves
    // until it is started.
    public class EasedProgress
    {
        private float durationSeconds;
        private float progress = 1f;

        public bool IsDone => progress >= 1f;

        // The same smooth curve as Unity's Mathf.SmoothStep(0, 1, progress): slow at the start, fast in the middle, slow at the end
        public float Eased => progress * progress * (3f - 2f * progress);

        public void Restart(float durationSeconds)
        {
            this.durationSeconds = durationSeconds;
            progress = durationSeconds > 0f ? 0f : 1f;
        }

        public void Advance(float deltaSeconds)
        {
            if (IsDone) return;

            progress = Math.Min(1f, progress + deltaSeconds / durationSeconds);
        }
    }
}
