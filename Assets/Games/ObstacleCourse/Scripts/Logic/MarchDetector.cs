using System.Collections.Generic;

namespace TFM.ObstacleCourse
{
    /// <summary>
    /// Recognises marching on the spot from the height of two feet. A step is counted when one foot is
    /// lifted after the other, so lifting a single foot or jumping with both does not move the player.
    /// </summary>
    public class MarchDetector
    {
        // How far back it looks for the height of a foot that is standing on the floor
        private const float RestMemorySeconds = 4f;

        private readonly float liftHeight;
        private readonly float setDownHeight;
        private readonly float longestPause;

        private readonly Foot left = new Foot();
        private readonly Foot right = new Foot();
        private Foot lastLifted;
        private float lastLiftTime;

        /// <param name="liftHeight">Metres a foot must rise to count as lifted.</param>
        /// <param name="setDownHeight">Metres above the floor below which it counts as down again.</param>
        /// <param name="longestPause">Seconds between two lifts after which the walk has stopped.</param>
        public MarchDetector(float liftHeight = 0.1f, float setDownHeight = 0.05f, float longestPause = 1.5f)
        {
            this.liftHeight = liftHeight;
            this.setDownHeight = setDownHeight;
            this.longestPause = longestPause;
        }

        /// <summary>
        /// Call every frame with the time in seconds and the height of each foot in metres. Where the
        /// height is measured from does not matter, so a tracker can sit on the foot or on the ankle.
        /// Returns true in the frame where a step is taken.
        /// </summary>
        public bool Update(float time, float leftHeight, float rightHeight)
        {
            bool leftLifted = left.Update(time, leftHeight, liftHeight, setDownHeight);
            bool rightLifted = right.Update(time, rightHeight, liftHeight, setDownHeight);

            // Both in the air at once is a jump, not a step
            if (leftLifted && right.Raised < liftHeight) return CountLift(left, time);
            if (rightLifted && left.Raised < liftHeight) return CountLift(right, time);
            return false;
        }

        // The first lift only starts the walk; each lift of the other foot after it is a step
        private bool CountLift(Foot foot, float time)
        {
            bool isStep = lastLifted != null && lastLifted != foot && time - lastLiftTime <= longestPause;
            lastLifted = foot;
            lastLiftTime = time;
            return isStep;
        }

        private class Foot
        {
            // Recent heights, lowest first: the first one is where the foot stands on the floor
            private readonly LinkedList<(float time, float height)> lows = new LinkedList<(float, float)>();
            private bool isUp;

            public float Raised { get; private set; }

            // True in the frame where the foot is lifted
            public bool Update(float time, float height, float liftHeight, float setDownHeight)
            {
                while (lows.Count > 0 && lows.Last.Value.height >= height) lows.RemoveLast();
                lows.AddLast((time, height));
                while (lows.First.Value.time < time - RestMemorySeconds) lows.RemoveFirst();

                Raised = height - lows.First.Value.height;

                if (!isUp && Raised >= liftHeight)
                {
                    isUp = true;
                    return true;
                }

                if (isUp && Raised <= setDownHeight) isUp = false;
                return false;
            }
        }
    }
}
