namespace TFM.ObstacleCourse
{
    /// <summary>
    /// Recognises marching on the spot from the height of two foot trackers. It follows the rule of the
    /// original SteamVR version (FakeWalkingController), so walking behaves as it did there and results
    /// stay comparable.
    /// </summary>
    public class MarchDetector
    {
        private readonly float raisedHeight;
        private readonly float stepSeconds;

        private bool leftWasRaised;
        private bool rightWasRaised;
        private float stepStarted = float.MinValue;

        /// <param name="raisedHeight">A foot higher above the floor than this, in metres, is raised.</param>
        /// <param name="stepSeconds">How long a step takes. The feet are not looked at during one.</param>
        public MarchDetector(float raisedHeight = 0.2f, float stepSeconds = 0.3f)
        {
            this.raisedHeight = raisedHeight;
            this.stepSeconds = stepSeconds;
        }

        /// <summary>
        /// Call every frame with the time in seconds and the height of each tracker above the floor in
        /// metres. Returns true in the frame where a step starts.
        /// </summary>
        public bool Update(float time, float leftHeight, float rightHeight)
        {
            if (time - stepStarted < stepSeconds) return false;

            bool leftRaised = leftHeight > raisedHeight;
            bool rightRaised = rightHeight > raisedHeight;
            if (leftRaised) leftWasRaised = true;
            if (rightRaised) rightWasRaised = true;

            // One foot has been raised, and now the other one is up while that one is down
            bool isStep = leftWasRaised && rightRaised && !leftRaised
                       || rightWasRaised && leftRaised && !rightRaised;
            if (!isStep) return false;

            leftWasRaised = false;
            rightWasRaised = false;
            stepStarted = time;
            return true;
        }
    }
}
